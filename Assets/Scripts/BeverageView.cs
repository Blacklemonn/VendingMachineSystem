using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VendingMachine
{
    public class BeverageView : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Button drinkButton;

        public event Action<string> OnConsumed;

        private string productName;

        private void Awake()
        {
            if (drinkButton != null) drinkButton.onClick.AddListener(Consume);
        }

        public void Bind(string productName)
        {
            this.productName = productName;
            if (nameText != null) nameText.text = productName;
        }

        private void Consume()
        {
            OnConsumed?.Invoke(productName);
            gameObject.SetActive(false);
        }
    }
}
