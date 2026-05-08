using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VendingMachine
{
    [RequireComponent(typeof(Button))]
    public class VendingItemView : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text stockText;
        [SerializeField] private Image productImage;

        public event Action OnPurchaseClicked;

        private void Awake()
        {
            Button button = GetComponent<Button>();
            if (button != null) button.onClick.AddListener(() => OnPurchaseClicked?.Invoke());
        }

        public void Bind(ProductData data)
        {
            if (data == null) return;
            if (nameText != null) nameText.text = data.name;
            if (priceText != null) priceText.text = data.price;
            if (stockText != null) stockText.text = data.quantity;
        }
    }
}
