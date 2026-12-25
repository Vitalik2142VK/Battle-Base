using System;
using BattleBase.Utils.Constants;
using YG;

namespace BattleBase.SaveService
{
    public class YandexGameSaveSystemAdapter : ISaver, IDisposable
    {
        private const int NoAdsEnabledState = 1;
        private const int NoAdsDisabledState = 0;

        private bool _isDirty;

        public YandexGameSaveSystemAdapter()
        {
            YG2.onGetSDKData += OnGetSDKData;

            if (IsSdkDataEnabled)
                OnGetSDKData();
        }

        public event Action ProgressReseted;
        public event Action<bool> NoAdsStateChanged;
        public event Action SdkDataEnabled;

        public bool IsSdkDataEnabled => YG2.isSDKEnabled;

        public IVolumeData VolumeData => JsonData.VolumeData;

        public IColorData ColorData => JsonData.ColorData;

        public ITerritoriesData TerritoryData => JsonData.TerritoryData;

        public IShopData ShopData => JsonData.ShopData;

        public ITutorialData TutorialData => JsonData.TutorialData;

        public bool IsNoAds => YG2.isSDKEnabled && YG2.GetState(PurchasesKeys.NoAdsKey) == NoAdsEnabledState;

        private JsonSavesData JsonData => YG2.saves.SavesData;

        public void Dispose() =>
            YG2.onGetSDKData -= OnGetSDKData;

        public void SaveProgress()
        {
            if (_isDirty)
            {
                YG2.SaveProgress();
                _isDirty = false;
            }
        }

        public void ResetProgress()
        {
            YG2.SetDefaultSaves();
            _isDirty = true;
            SaveProgress();

            ProgressReseted?.Invoke();
        }

        public void SetVolumeData(IVolumeData data)
        {
            if (JsonData.VolumeData.IsDiffersFrom(data))
            {
                JsonData.SetVolumeData(data);
                _isDirty = true;
            }
        }

        public void SetColorData(IColorData data)
        {
            if (JsonData.ColorData.IsDiffersFrom(data))
            {
                JsonData.SetColorData(data);
                _isDirty = true;
            }
        }

        public void SetTerritoryData(ITerritoriesData data)
        {
            if (JsonData.TerritoryData.IsDiffersFrom(data))
            {
                JsonData.SetTerritoryData(data);
                _isDirty = true;
            }
        }

        public void SetShopData(IShopData data)
        {
            if (JsonData.ShopData.IsDiffersFrom(data))
            {
                JsonData.SetShopData(data);
                _isDirty = true;
            }
        }

        public void SetTutorialData(ITutorialData data)
        {
            if (JsonData.TutorialData.IsDiffersFrom(data))
            {
                JsonData.SetTutorialData(data);
                _isDirty = true;
            }
        }

        public void SetNoAdsState(bool isOn)
        {
            YG2.SetState(PurchasesKeys.NoAdsKey, isOn ? NoAdsEnabledState : NoAdsDisabledState);

            NoAdsStateChanged?.Invoke(isOn);
        }

        private void OnGetSDKData() =>
            SdkDataEnabled?.Invoke();
    }
}
