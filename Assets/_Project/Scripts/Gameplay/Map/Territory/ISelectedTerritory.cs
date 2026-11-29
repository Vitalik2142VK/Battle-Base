namespace BattleBase.Gameplay.Map
{
    public interface ISelectedTerritory
    {
        public int SelectedTerritoryIndex { get; }

        public ITerritoryInfo SelectedTerritoryInfo { get; }
    }
}