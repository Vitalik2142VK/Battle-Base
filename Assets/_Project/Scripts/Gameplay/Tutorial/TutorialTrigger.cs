using System;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public abstract class TutorialTrigger : MonoBehaviour
    {
        public abstract event Action Activated;

        public abstract bool IsActive { get; }
    }
}
