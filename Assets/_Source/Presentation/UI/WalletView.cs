using Game.Domain.Economy;
using TMPro;
using UnityEngine;

namespace Game.Presentation.UI
{
    public class WalletView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _balanceText;

        private Wallet _wallet;

        public void Bind(Wallet wallet)
        {
            _wallet = wallet;
            _wallet.BalanceChanged += OnBalanceChanged;
            UpdateText(_wallet.Balance);
        }

        private void OnBalanceChanged(int newBalance)
        {
            UpdateText(newBalance);
        }

        private void UpdateText(int balance)
        {
            _balanceText.text = balance.ToString();
        }

        private void OnDestroy()
        {
            if (_wallet != null)
                _wallet.BalanceChanged -= OnBalanceChanged;
        }
    }
}