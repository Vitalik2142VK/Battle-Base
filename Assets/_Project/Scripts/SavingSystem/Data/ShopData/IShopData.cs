using System.Collections.Generic;

namespace BattleBase.SaveService
{
    public interface IShopData : IChangeTrackable<IShopData>
    {
        public long Credits { get; }

        public IReadOnlyList<IUnitUpgradeData> UnitsUpgrades { get; }
    }
}