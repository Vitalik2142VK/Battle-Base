using System;
using System.Collections.Generic;
using UnityEngine;

namespace BattleBase.Gameplay.Actors.Spawn
{
    [Serializable]
    public class CutsceneSpawnGroup
    {
        [SerializeField] private ActorConfig _config;
        [SerializeField] private TeamType _team = TeamType.Player;
        [SerializeField] private SpawnPoint[] _points;

        public ActorConfig Config => _config;

        public TeamType Team => _team;

        public IEnumerable<SpawnPoint> Points => _points;
    }
}
