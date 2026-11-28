using BattleBase.Gameplay.Actors;
using System;

namespace BattleBase.Gameplay.Levels
{
    public interface IWinStateController
    {
        public event Action StateSetted;

        public bool IsWinned { get; }

        public void AddBase(Actor actor);
    }
}