using BattleBase.SaveService;

namespace YG
{
    [System.Serializable]
    public partial class SavesYG
    {
        public JsonSavesData SavesData = new();
        public int idSave;
    }
}