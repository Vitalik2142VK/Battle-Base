using BattleBase.Gameplay.Actors;
using BattleBase.Gameplay.Actors.Building;
using BattleBase.Gameplay.Actors.Types;
using System;
using System.Collections;
using UnityEngine;
using VContainer;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class SpawnTrigger : TutorialTrigger
    {
        [SerializeField] private BuildingSite _buildingSite;
        [SerializeField] private ActorConfig _spawnedActor;
        [SerializeField][Range(0.5f, 2f)] private float _delayTime = 1f;

        private IRegisteredBuildingSite _registeredBuildingSite;
        private IBuildingSitesStorage _sitesStorage;
        private string _actorId;
        private bool _isActive;

        public override event Action Activated;

        public override bool IsActive => _isActive;

        [Inject]
        public void Construct(IBuildingSitesStorage sitesStorage)
        {
            _sitesStorage = sitesStorage ?? throw new ArgumentNullException(nameof(sitesStorage));
        }

        private void Awake()
        {
            _actorId = _spawnedActor.Data.Id;
            _isActive = false;
        }

        private void Start()
        {
            StartCoroutine(LateStart());
        }

        private void OnDisable()
        {
            if (_registeredBuildingSite != null)
                _registeredBuildingSite.StateChanged -= OnCheckSpawnId;
        }

        private IEnumerator LateStart()
        {
            yield return new WaitForSeconds(_delayTime);

            _registeredBuildingSite = _sitesStorage.GetSiteById(_buildingSite.Id);
            _registeredBuildingSite.StateChanged += OnCheckSpawnId;
        }

        private void OnCheckSpawnId()
        {
            if (_registeredBuildingSite.CurrentActorId == _actorId && _isActive == false)
            {
                _isActive = true;

                Activated?.Invoke();
            }
        }
    }
}
