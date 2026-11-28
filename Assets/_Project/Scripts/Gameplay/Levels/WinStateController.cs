using BattleBase.Gameplay.Actors;
using BattleBase.Gameplay.Actors.Types;
using System;
using System.Collections.Generic;

namespace BattleBase.Gameplay.Levels
{
    public class WinStateController : IWinStateController, IDisposable
    {
        private readonly List<Actor> _bases;

        private bool _isWin = false;

        public event Action StateSetted;

        public WinStateController()
        {
            _bases = new List<Actor>();
            _isWin = false;
        }

        public bool IsWinned => _isWin;

        public void AddBase(Actor actor)
        {
            if (actor == null)
                throw new ArgumentNullException(nameof(actor));

            if (actor.View is Base == false)
                throw new InvalidOperationException($"{actor} must contain {nameof(Base)}");

            _bases.Add(actor);
            actor.Deactivated += OnDestroyBase;
        }

        public void Dispose()
        {
            foreach (var actor in _bases)
                actor.Deactivated -= OnDestroyBase;
        }

        private void OnDestroyBase(Actor destroyedBase)
        {
            _isWin = destroyedBase.TeamType != TeamType.Player;
            destroyedBase.Disable();

            Dispose();

            StateSetted?.Invoke();
        }
    }
}