using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Game.Domain.Economy;

namespace Game.Presentation.UI
{
    public class ShopButtonView : MonoBehaviour
    {
        [SerializeField] private Button _buyButton;
        [SerializeField] private TMP_Text _priceText;

        private Shop _shop;
        private Wallet _wallet;
        private System.Action _onBuyClicked;

        public void Bind(Shop shop, Wallet wallet, System.Action onBuyClicked)
        {
            _shop = shop;
            _wallet = wallet;
            _onBuyClicked = onBuyClicked;

            _shop.PriceChanged += OnPriceChanged;
            _wallet.BalanceChanged += OnBalanceChanged;
            _buyButton.onClick.AddListener(HandleClick);

            UpdateView();
        }

        private void HandleClick()
        {
            _onBuyClicked?.Invoke();
        }

        private void OnPriceChanged(int newPrice)
        {
            UpdateView();
        }

        private void OnBalanceChanged(int newBalance)
        {
            UpdateView();
        }

        private void UpdateView()
        {
            _priceText.text = _shop.CurrentPrice.ToString();
            _buyButton.interactable = _shop.CanAfford(_wallet.Balance);
        }

        private void OnDestroy()
        {
            if (_shop != null)
                _shop.PriceChanged -= OnPriceChanged;

            if (_wallet != null)
                _wallet.BalanceChanged -= OnBalanceChanged;

            _buyButton.onClick.RemoveListener(HandleClick);
        }
    }
}