using System;
using BattleBase.Gameplay.Actors.Colored;
using UnityEngine;
using VContainer;

namespace BattleBase.Gameplay.Actors.Spawn
{
    public class CutsceneActorSpawner : MonoBehaviour
    {
        [SerializeField] private CutsceneSpawnGroup[] _groups;

        private IActorSpawnService _spawnService;
        private IActorColorService _colorService;

        [Inject]
        public void Construct(IActorSpawnService spawnService, IActorColorService colorService)
        {
            _spawnService = spawnService ?? throw new ArgumentNullException(nameof(spawnService));
            _colorService = colorService ?? throw new ArgumentNullException(nameof(colorService));
        }

        [ContextMenu(nameof(Spawn))]
        public void Spawn()
        {
            if (_spawnService == null)
                throw new InvalidOperationException($"{name} is not injected");

            foreach (var group in _groups)
            {
                if (group.Config == null)
                    throw new InvalidOperationException($"{name} has a group without config");

                foreach (var point in group.Points)
                    SpawnActor(group.Config.Data.Id, group.Team, point);
            }
        }

        private void SpawnActor(string id, TeamType team, ISpawnPoint point)
        {
            Actor actor = _spawnService.Spawn(id, team, point);
            actor.Enable();

            _colorService.EstabilshColor(actor, actor.View);
        }
    }
}
