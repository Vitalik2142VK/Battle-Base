using BattleBase.UI;
using BattleBase.UI.PopUps;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialProductionItemStep : TutorialStep
    {
        [SerializeField] private TutorialHoleTargetStep _tutorialHoleTargetStep;
        [SerializeField] private ProductionPanel _productionPanel;

        protected override void OnActivated() =>
            _productionPanel.Changed += OnChanged;

        protected override void OnDeactivated() =>
            _productionPanel.Changed -= OnChanged;

        private void OnChanged()
        {
            if (_productionPanel.TryGetItem(0, out IProductionItem item))
            {
                if (item is ActorSpawnProductionItem actorItem)
                {
                    _tutorialHoleTargetStep.SetTarget(actorItem.transform);
                    Complete();
                    Deactivate();
                }
            }
        }
    }
}