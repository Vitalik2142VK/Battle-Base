using UnityEngine;

namespace BattleBase.Gameplay.Levels
{
    public interface IEnvironmentConfig
    {
        public GameObject Prefab { get; }

        public Color ColorLight { get; }

        public float IntensityLight { get; }
    }
}