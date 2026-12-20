using System;
using System.Collections.Generic;
using BattleBase.Commands;
using BattleBase.DI;
using BattleBase.Gameplay.Map;
using BattleBase.Leaderboard;
using BattleBase.ShopSystem;
using BattleBase.UI.PopUps;
using UnityEngine;
using VContainer;

namespace BattleBase.Gameplay.Levels
{
    public class LevelFinisher : MonoBehaviour, IInjectable
    {
        private const float SecondsPerMinute = 60f;

        [SerializeField] private List<CommandBase> _finishCommands;
        [SerializeField] private WinPopUp _winPopUp;
        [SerializeField] private RewardPopUp _losePopUp;
        [SerializeField][Min(0f)] private float _fullRewardTimeThresholdInMinutes = 0f;
        [SerializeField][Min(0f)] private float _minimumRewardTimeThresholdInMinutes = 60f;
        [SerializeField][Range(0f, 1f)] private float _minimumRewardCoefficient = 0.1f;
        [SerializeField][Range(0f, 1f)] private float _loseRewardCoefficient = 0.3f;

        private ILeaderboardScoreService _leaderboardScoreService;
        private IWinStateController _winStateController;
        private IScoreCalculator _scoreCalculator;
        private TerritoriesModel _territoriesModel;
        private CreditsModel _creditsModel;
        private float _levelStartTime;

        [Inject]
        public void Construct(
            ILeaderboardScoreService leaderboardScoreService,
            IWinStateController winStateController,
            IScoreCalculator scoreCalculator,
            TerritoriesModel territoriesModel,
            CreditsModel creditsModel)
        {
            _leaderboardScoreService = leaderboardScoreService ?? throw new ArgumentNullException(nameof(leaderboardScoreService));
            _winStateController = winStateController ?? throw new ArgumentNullException(nameof(winStateController));
            _scoreCalculator = scoreCalculator ?? throw new ArgumentNullException(nameof(scoreCalculator));
            _territoriesModel = territoriesModel ?? throw new ArgumentNullException(nameof(territoriesModel));
            _creditsModel = creditsModel ?? throw new ArgumentNullException(nameof(creditsModel));
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_minimumRewardTimeThresholdInMinutes <= _fullRewardTimeThresholdInMinutes)
            {
                Debug.LogWarning(
                    $"{nameof(_minimumRewardTimeThresholdInMinutes)} должен быть больше {nameof(_fullRewardTimeThresholdInMinutes)} — " +
                    $"иначе временная шкала вырождается и {nameof(_minimumRewardCoefficient)} в нём НЕ применяется.",
                    this);
            }
        }
#endif

        private void Start() =>
            _levelStartTime = Time.time;

        private void OnEnable()
        {
            _winStateController.StateSetted += OnFinishLevel;
            _winPopUp.RewardIncreased += OnRewardIncreased;
        }

        private void OnDisable()
        {
            _winStateController.StateSetted -= OnFinishLevel;
            _winPopUp.RewardIncreased -= OnRewardIncreased;
        }

        private void OnFinishLevel()
        {
            foreach (CommandBase command in _finishCommands)
                command.Execute();

            if (_winStateController.IsWinned)
            {
                int territoryIndex = _territoriesModel.SelectedTerritoryIndex;
                bool isFirstWin = _territoriesModel.TryMarkTerritoryConquered(territoryIndex);
                long creditsForFirstVictory = _territoriesModel.GetCreditsForFirstVictory(territoryIndex);
                long baseCredits = isFirstWin ? creditsForFirstVictory : 0;
                float elapsedMinutes = CalculateElapsedMinutes();
                long additionalCredits = CalculateTimeBasedAdditionalCreditsForVictory(creditsForFirstVictory, elapsedMinutes);
                int leaderboardScore = _scoreCalculator.Calculate();
                _leaderboardScoreService.AddScore(leaderboardScore);

                _creditsModel.Increase(baseCredits + additionalCredits);
                _winPopUp.Show();
                _winPopUp.ShowCredits(baseCredits, additionalCredits);
            }
            else
            {
                ShowLoseReward();
            }
        }

        private void ShowLoseReward()
        {
            int territoryIndex = _territoriesModel.SelectedTerritoryIndex;
            bool isTerritoryConquered = _territoriesModel.IsTerritoryConquered(territoryIndex);
            long creditsForFirstVictory = _territoriesModel.GetCreditsForFirstVictory(territoryIndex);
            long victoryBaseCredits = isTerritoryConquered ? 0 : creditsForFirstVictory;
            float elapsedMinutes = CalculateElapsedMinutes();
            long victoryAdditionalCredits = CalculateTimeBasedAdditionalCreditsForDefeat(creditsForFirstVictory, elapsedMinutes);
            long baseCredits = ScaleCredits(victoryBaseCredits, _loseRewardCoefficient);
            long additionalCredits = ScaleCredits(victoryAdditionalCredits, _loseRewardCoefficient);

            _creditsModel.Increase(baseCredits + additionalCredits);
            _losePopUp.Show();
            _losePopUp.ShowCredits(baseCredits, additionalCredits);
        }

        private void OnRewardIncreased(long creditsToAdd) =>
            _creditsModel.Increase(creditsToAdd);

        private float CalculateElapsedMinutes() =>
            (Time.time - _levelStartTime) / SecondsPerMinute;

        private long CalculateTimeBasedAdditionalCreditsForVictory(long maximumAdditionalCredits, float elapsedMinutes)
        {
            if (_minimumRewardTimeThresholdInMinutes <= _fullRewardTimeThresholdInMinutes)
                return elapsedMinutes <= _fullRewardTimeThresholdInMinutes ? maximumAdditionalCredits : 0;

            if (elapsedMinutes <= _fullRewardTimeThresholdInMinutes)
                return maximumAdditionalCredits;

            if (elapsedMinutes >= _minimumRewardTimeThresholdInMinutes)
                return ScaleCredits(maximumAdditionalCredits, _minimumRewardCoefficient);

            float normalizedTime = (elapsedMinutes - _fullRewardTimeThresholdInMinutes) /
                                   (_minimumRewardTimeThresholdInMinutes - _fullRewardTimeThresholdInMinutes);

            float currentRewardCoefficient = Mathf.Lerp(1f, _minimumRewardCoefficient, normalizedTime);

            return ScaleCredits(maximumAdditionalCredits, currentRewardCoefficient);
        }

        private long CalculateTimeBasedAdditionalCreditsForDefeat(long maximumAdditionalCredits, float elapsedMinutes)
        {
            if (_minimumRewardTimeThresholdInMinutes <= _fullRewardTimeThresholdInMinutes)
                return elapsedMinutes <= _fullRewardTimeThresholdInMinutes ? 0 : maximumAdditionalCredits;

            if (elapsedMinutes <= _fullRewardTimeThresholdInMinutes)
                return ScaleCredits(maximumAdditionalCredits, _minimumRewardCoefficient);

            if (elapsedMinutes >= _minimumRewardTimeThresholdInMinutes)
                return maximumAdditionalCredits;

            float normalizedTime = (elapsedMinutes - _fullRewardTimeThresholdInMinutes) /
                                   (_minimumRewardTimeThresholdInMinutes - _fullRewardTimeThresholdInMinutes);

            float currentRewardCoefficient = Mathf.Lerp(_minimumRewardCoefficient, 1f, normalizedTime);

            return ScaleCredits(maximumAdditionalCredits, currentRewardCoefficient);
        }

        private static long ScaleCredits(long credits, float coefficient) =>
            (long)Math.Round((double)credits * coefficient);
    }
}