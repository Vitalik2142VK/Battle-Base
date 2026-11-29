using BattleBase.Gameplay.Levels;
using BattleBase.Gameplay.Map;
using System;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class EnvironmentLoader : MonoBehaviour
{
    [SerializeField] private Transform _container;
    [SerializeField] private Light _directionalLight;

    private IObjectResolver _resolver;
    private IEnvironmentConfig _config;

    [Inject]
    public void Construct(IObjectResolver resolver, ISelectedTerritory selectedTerritory)
    {
        if (selectedTerritory == null)
            throw new ArgumentNullException(nameof(selectedTerritory));

        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        _config = selectedTerritory.SelectedTerritoryInfo.EnvironmentConfig;
    }

    private void OnValidate()
    {
        if (_container == null)
            _container = transform;
    }

    private void Start()
    {
        GameObject envirement = _resolver.Instantiate(_config.Prefab);
        envirement.transform.SetParent(_container);

        _directionalLight.color = _config.ColorLight;
        _directionalLight.intensity = _config.IntensityLight;
    }
}
