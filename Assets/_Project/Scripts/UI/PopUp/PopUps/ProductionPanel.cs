using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BattleBase.UI.PopUps
{
    public class ProductionPanel : PopUp
    {
        [SerializeField] private DynamicScrollRect _dynamicScrollRect;
        [SerializeField] private Transform _content;

        private IEnumerable<IProductionItem> _items;

        public event Action Changed;

        public void ClearContext()
        {
            foreach (Transform child in _content)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        public void AddRangeItem(IEnumerable<IProductionItem> items)
        {
            _items = items;

            foreach (var item in items)
                item.SetParent(_content);

            _dynamicScrollRect.Refresh();

            Changed?.Invoke();
        }

        public bool TryGetItem(int index, out IProductionItem item)
        {
            List<IProductionItem> itemList = _items.ToList();

            if (index < 0 || index >= itemList.Count())
            {
                item = null;

                return false;
            }

            item = itemList[index];

            return true;
        }
    }
}