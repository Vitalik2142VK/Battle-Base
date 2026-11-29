using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialPanelClickHandler : MonoBehaviour, IPointerClickHandler
    {
        public event Action Clicked;

        public void OnPointerClick(PointerEventData eventData) =>
            Clicked?.Invoke();

        public void SetActive(bool isActive) =>
            gameObject.SetActive(isActive);
    }
}