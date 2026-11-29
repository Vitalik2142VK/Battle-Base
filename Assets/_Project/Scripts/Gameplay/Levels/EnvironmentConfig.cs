using BattleBase.Utils.Constants;
using UnityEngine;

namespace BattleBase.Gameplay.Levels
{
    [CreateAssetMenu(
        fileName = nameof(EnvironmentConfig),
        menuName = AssetMenuPaths.ScriptableObjects + nameof(EnvironmentConfig))]
    public class EnvironmentConfig : ScriptableObject, IEnvironmentConfig
    {
        [SerializeField] private GameObject _envirementPrefab;
        [SerializeField] private Color _colorLight = Color.white;
        [SerializeField] private float _intensityLight = 1f;

        public GameObject Prefab => _envirementPrefab;

        public Color ColorLight => _colorLight;

        public float IntensityLight => _intensityLight;
    }
}