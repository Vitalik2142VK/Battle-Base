using BattleBase.UI.Buttons;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialSkipButton : ButtonClickHandler
    {
        [SerializeField] private Tutorial _tutorial;

        protected override void OnClick()
        {
            base.OnClick();
            _tutorial.Complete();
        }
    }
}