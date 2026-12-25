using System;
using UnityEngine;

namespace BattleBase.SaveService
{
    [Serializable]
    public class JsonSavesData : IJsonSavesData
    {
        [SerializeField] private VolumeData _volumeData = new();
        [SerializeField] private ColorData _colorData = new();
        [SerializeField] private TerritoriesData _territoryData = new();
        [SerializeField] private ShopData _shopData = new();
        [SerializeField] private TutorialData _tutorialData = new();

        public IVolumeData VolumeData => _volumeData;

        public IColorData ColorData => _colorData;

        public ITerritoriesData TerritoryData => _territoryData;

        public IShopData ShopData => _shopData;

        public ITutorialData TutorialData => _tutorialData;

        public void SetVolumeData(IVolumeData data) =>
            _volumeData.SetData(data);

        public void SetColorData(IColorData data) =>
            _colorData.SetData(data);

        public void SetTerritoryData(ITerritoriesData data) =>
            _territoryData.SetData(data);

        public void SetShopData(IShopData data) =>
            _shopData.SetData(data);

        public void SetTutorialData(ITutorialData data) =>
            _tutorialData.SetData(data);
    }
}
