using BattleBase.Localization;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TestTutorialItem : TutorialItem
    {
        [SerializeField] private Transform _target;
        [SerializeField] private LocalizedText _text;

        protected override void OnActivated()
        {
            _text.SetTexts(Config.Texts);
            Show();
            Circle.Show(Config.CircleSizeMultiplier, _target.position);
            Debug.Log("Activated");
        }

        protected override void OnDeactivated()
        {
            Hide();
            Circle.Hide();
            Deactivate();
            Debug.Log("Deactivated");
        }
    }
}