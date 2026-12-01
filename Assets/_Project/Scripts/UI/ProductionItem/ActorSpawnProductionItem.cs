using System;
using BattleBase.Commands;
using BattleBase.DI;
using BattleBase.Gameplay.Actors;
using BattleBase.Gameplay.Actors.Production;
using BattleBase.Gameplay.Actors.Production.Spawn;
using BattleBase.UI.Buttons;
using BattleBase.UI.PopUps;
using BattleBase.Utils.Constants;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace BattleBase.UI
{
    public class ActorSpawnProductionItem : ProductionItemBase, IProductionItem, IInjectable
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Image _fill;
        [SerializeField] private ButtonClickHandler _itemButton;
        [SerializeField] private ButtonClickHandler _moreInfoButton;
        [SerializeField] private ButtonClickHandler _decrementButton;
        [SerializeField] private ButtonRepeatHandler _buttonRepeat;
        [SerializeField] private ButtonRepeatHandler _decrementButtonRepeat;
        [SerializeField] private PowerPanelInfo _powerPanel;
        [SerializeField] private TMP_Text _price;
        [SerializeField] private TMP_Text _quantity;

        private ISpawnProductionOptionPresenter _presenter;
        private ISpawnProductionData _spawnData;
        private IProductionData _info;
        private ItemInfoPopUp _popUp;

        [Inject]
        public void Construct(
            ItemInfoPopUp popUp, 
            [Key(VContainerKeys.CommandShowItemInfoPopUp)] CommandBase commandShowItemInfoPopUp)
        {
            _popUp = popUp != null ? popUp : throw new ArgumentNullException(nameof(popUp));
            _moreInfoButton.AddCommand(commandShowItemInfoPopUp);
        }

        private void OnEnable()
        {
            _itemButton.Clicked += OnItemButton;
            _moreInfoButton.Clicked += OnMoreInfoClicked;
            _decrementButton.Clicked += OnDecrementClicked;
            _buttonRepeat.Repeated += OnItemButton;
            _decrementButtonRepeat.Repeated += OnDecrementClicked;

            if (_spawnData != null)
            {
                _spawnData.DataChanged += OnUpdateData;
                OnUpdateData();
            }
        }

        private void OnDisable()
        {
            _itemButton.Clicked -= OnItemButton;
            _moreInfoButton.Clicked -= OnMoreInfoClicked;
            _decrementButton.Clicked -= OnDecrementClicked;
            _buttonRepeat.Repeated -= OnItemButton;
            _decrementButtonRepeat.Repeated -= OnDecrementClicked;

            if (_spawnData != null)
                _spawnData.DataChanged -= OnUpdateData;
        }

        public void SetParent(Transform parent) =>
            transform.SetParent(parent, false);

        public void ResetParent() =>
            transform.SetParent(null, false);

        public void Init(
            ISpawnProductionOptionPresenter presenter, 
            ISpawnProductionData spawnData, 
            IProductionData productionData)
        {
            _presenter = presenter ?? throw new ArgumentNullException(nameof(presenter));
            _spawnData = spawnData ?? throw new ArgumentNullException(nameof(spawnData));
            _info = productionData ?? throw new ArgumentNullException(nameof(productionData));

            _icon.sprite = _info.Icon;
            _price.text = _info.Price.ToString();

            if (productionData is IActorData actorData)
            {
                if (actorData.Power > 0)
                    _powerPanel.Init(actorData.Power);
            }

            if (gameObject.activeSelf)
            {
                _spawnData.DataChanged += OnUpdateData;
                OnUpdateData();
            }
        }

        public void SimulateClick() =>
            OnItemButton();

        private void SetProgress01() => 
            _fill.fillAmount = _spawnData.ConstructionProgress;

        private void SetQuantity()
        {
            if (_spawnData.Count == 0)
                _quantity.text = "";
            else
                _quantity.text = _spawnData.Count.ToString();
        }

        private void SetCancelButton()
        {
            if (_spawnData.IsInProcessSpawn || _spawnData.Count != 0)
                _decrementButton.Show();
            else
                _decrementButton.Hide();
        }

        private void UpdatePowerPanel()
        {
            if (_powerPanel.IsInitialized)
                _powerPanel.Show();
            else
                _powerPanel.Hide();
        }

        private void OnUpdateData() //todo check for double subscriptions
        {
            SetProgress01();
            SetQuantity();
            SetCancelButton();
            UpdatePowerPanel();
        }

        private void OnItemButton() => 
            _presenter.HandleSelectButton();

        private void OnDecrementClicked() => 
            _presenter.HandleDecrementButton();

        private void OnMoreInfoClicked()
        {
            IProductionData info = _info;
            ItemPopUpInfo adaptInfo = new(info.Icon, info.Name, _info.Description);
            _popUp.SetInfo(adaptInfo);
        }
    }
}