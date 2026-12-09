using System;
using BattleBase.SaveService;

namespace BattleBase.ShopSystem
{
    public class CreditsModel : ISaveable
    {
        private readonly IShopSaver _saver;

        public CreditsModel(IShopSaver saver)
        {
            _saver = saver ?? throw new ArgumentNullException(nameof(saver));

            Load();
        }

        public event Action Changed;

        public long Value { get; private set; }

        public bool CanSpend(long value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be positive");

            return value <= Value;
        }

        public bool TrySpend(long value)
        {
            if (CanSpend(value))
            {
                Value -= value;

                Changed?.Invoke();

                return true;
            }

            return false;
        }

        public void Increase(long value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be positive");

            Value += value;

            Changed?.Invoke();
        }

        public void Load()
        {
            Value = _saver.ShopData.Credits;

            Changed?.Invoke();
        }

        public void Save()
        {
            ShopData data = new(_saver.ShopData);
            data.SetCredits(Value);
            _saver.SetShopData(data);
        }
    }
}