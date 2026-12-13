using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class RaycastSettingStep : TutorialStep
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField][Range(0, 1f)] private float _alpha = 1f; 
        [SerializeField] private bool _isBlock = true;

        private float _oldAlpha;
        private bool _oldBocksRaycasts;

        protected override void OnActivated()
        {
            _oldAlpha = _canvasGroup.alpha;
            _oldBocksRaycasts = _canvasGroup.blocksRaycasts;
            _canvasGroup.alpha = _alpha;
            _canvasGroup.blocksRaycasts = _isBlock;

            Complete();
        }

        protected override void OnDeactivated()
        {
            _canvasGroup.alpha = _oldAlpha;
            _canvasGroup.blocksRaycasts = _oldBocksRaycasts;
        }
    }
}