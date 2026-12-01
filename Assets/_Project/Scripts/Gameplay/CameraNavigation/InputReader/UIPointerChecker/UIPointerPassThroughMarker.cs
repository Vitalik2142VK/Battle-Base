using BattleBase.Gameplay.TutorialSpace;
using UnityEngine;

namespace BattleBase.Gameplay.CameraNavigation.InputReader
{
    public class UIPointerPassThroughMarker : MonoBehaviour
    {
        [SerializeField] private TutorialHole _circle;

        public bool AllowsPointer(Vector2 screenPosition) =>
            _circle != null && _circle.IsPointerInsideHole(screenPosition);
    }
}