using BattleBase.UI;
using BattleBase.UI.PopUps;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialProductionItemClickStep : TutorialStep
    {
        [SerializeField] private TutorialHole _tutorialHole;
        [SerializeField] private ProductionPanel _productionPanel;

        private ActorSpawnProductionItem _actorItem;

        protected override void OnActivated()
        {
            _tutorialHole.HoleClicked += OnChanged;

            if (_productionPanel.TryGetItem(0, out IProductionItem item))
            {
                if (item is ActorSpawnProductionItem actorItem)
                    _actorItem = actorItem;
            }
        }

        protected override void OnDeactivated() =>
            _tutorialHole.HoleClicked -= OnChanged;

        private void OnChanged()
        {
            if (_productionPanel.TryGetItem(0, out IProductionItem item))
            {
                if (_actorItem != null)
                {
                    _actorItem.SimulateClick();
                    Complete();
                    Deactivate();
                }
            }
        }
    }
}