using BattleBase.UI;
using BattleBase.UI.PopUps;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialProductionItemStep : TutorialStep
    {
        [SerializeField] private TutorialHoleTargetStep _tutorialHoleTargetStep;
        [SerializeField] private ProductionPanel _productionPanel;
        [SerializeField][Min(0)] private int _indexProductionItem = 0;

        protected override void OnActivated() =>
            _productionPanel.Changed += OnChanged;

        protected override void OnDeactivated() =>
            _productionPanel.Changed -= OnChanged;

        private void OnChanged()
        {
            if (_productionPanel.TryGetItem(_indexProductionItem, out IProductionItem item))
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