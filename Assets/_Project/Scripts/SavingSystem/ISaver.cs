using System;
using YG;

namespace BattleBase.SaveService
{
    public interface ISaver : IAudioVolumeSaver, IColorSaver, ITerritorySaver, IShopSaver, IPurchasesSaver, ITutorialSaver
    {
        public event Action ProgressReseted;
        public event Action SdkDataEnabled;

        public bool IsSdkDataEnabled => YG2.isSDKEnabled;

        public void SaveProgress();

        public void ResetProgress();
    }
}