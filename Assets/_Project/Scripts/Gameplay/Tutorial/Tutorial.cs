using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class Tutorial : MonoBehaviour
    {
        [SerializeField] private TutorialCircle _circle;
        [SerializeField] private List<TutorialItem> _items;

        private void Awake()
        {
            foreach (TutorialItem item in _items)
                item.Hide();

            _circle.Initialize();
            ActivateNextItem();
        }

        public void Show() =>
            gameObject.SetActive(true);

        public void Hide() =>
            gameObject.SetActive(false);

        public void Complete()
        {
            List<TutorialItem> items = new (_items);

            foreach (TutorialItem item in items)
                item.Deactivate();

            _items.Clear();
            Destroy(gameObject);
        }

        private void ActivateNextItem()
        {
            if (_items.Count == 0)
            {
                Complete();

                return;
            }

            TutorialItem item = _items.First();
            item.Activate();
            item.Deactivated += OnItemDeactivated;
        }

        private void OnItemDeactivated(TutorialItem item)
        {
            item.Deactivated -= OnItemDeactivated;
            _items.Remove(item);
            Destroy(item.gameObject);
            ActivateNextItem();
        }
    }
}