using System;
using BattleBase.Gameplay.Map;
using BattleBase.Gameplay.MiniMap;
using BattleBase.Gameplay.TutorialSpace;
using UnityEngine;
using VContainer;

namespace BattleBase.EntryPoints
{
    public class GameEntryPoint : EntryPointBase
    {
        [SerializeField] private Transform _environment;

        private IEntityTrackerFactory _trackerFactory;
        private ISelectedTerritory _selectedTerritory;
        private Tutorial _tutorial;

        [Inject]
        public void Construct(
            IEntityTrackerFactory trackerFactory,
            ISelectedTerritory selectedTerritory,
            Tutorial tutorial)
        {
            _trackerFactory = trackerFactory ?? throw new ArgumentNullException(nameof(trackerFactory));
            _selectedTerritory = selectedTerritory ?? throw new ArgumentNullException(nameof(selectedTerritory));
            _tutorial = tutorial != null ? tutorial : throw new ArgumentNullException(nameof(tutorial));
        }

        protected override void Start()
        {
            base.Start();

            foreach (Trackable trackable in _environment.GetComponentsInChildren<Trackable>(false))
                _trackerFactory.CreateTracker(trackable, PositionTrackingType.Static);

            if (_selectedTerritory.SelectedTerritoryIndex == 0)
                _tutorial.Show();
            else
                _tutorial.Hide();
        }
    }
}