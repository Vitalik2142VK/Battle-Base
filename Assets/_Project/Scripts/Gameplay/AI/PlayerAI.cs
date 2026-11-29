using BattleBase.Core;
using BattleBase.Gameplay.Levels;
using BattleBase.Utils;
using System.Collections;
using UnityEngine;
using VContainer;

namespace BattleBase.Gameplay.AI
{
    public class PlayerAI : MonoBehaviour
    {
        [SerializeField][Range(1f, 30f)] private float _defaultTimeTick = 2f;
        [SerializeField][Range(2f, 20f)] private float _timeBeforeStart = 2f;

        private IBrain _brain;
        private IWinStateController _winStateController;
        private WaitForSeconds _sleepTime;
        private float _timeTick;
        private bool _isEnabledAi;

        [Inject]
        public void Construct(IBrain brain, IWinStateController winState)
        {
            _brain = brain ?? throw new System.ArgumentNullException(nameof(brain));
            _winStateController = winState ?? throw new System.ArgumentNullException(nameof(winState));
        }

        private void Awake()
        {
            _timeTick = _defaultTimeTick;
            _sleepTime = new WaitForSeconds(_defaultTimeTick);
            _isEnabledAi = true;
        }

        private void OnEnable()
        {
            if (_winStateController != null)
                _winStateController.StateSetted += OnDisableAi;
        }

        private void Start()
        {
            StartCoroutine(ActionAi());
        }

        private void OnDisable()
        {
            if (_winStateController != null)
                _winStateController.StateSetted -= OnDisableAi;
        }

        private IEnumerator ActionAi()
        {
            yield return new WaitForSeconds(_timeBeforeStart);

            _brain.Init();

            while (gameObject.activeSelf && _isEnabledAi)
            {
#if UNITY_EDITOR
                if (DebugSettingGameScene.IsAiDisbale) //todo remove on release
                {
                    yield return _sleepTime;

                    continue;
                }
#endif
                float timeElapsed = 0;

                while (_brain.ThinkCompleted == false)
                {
                    _brain.ThinkDuringTick();

                    yield return null;

                    timeElapsed += Time.deltaTime;
                }

                if (_timeTick != _defaultTimeTick - timeElapsed)
                {
                    _timeTick = _defaultTimeTick - timeElapsed;

                    if (_timeTick <= 0)
                        _timeTick = _defaultTimeTick;

                    _sleepTime = new WaitForSeconds(_timeTick);
                }

                if (_brain.TryGetCommand(out ICommand command))
                    command.Execute();

                yield return _sleepTime;
            }
        }

        private void OnDisableAi() => 
            _isEnabledAi = false;
    }
}