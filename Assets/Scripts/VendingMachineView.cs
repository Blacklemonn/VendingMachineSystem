using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VendingMachine
{
    public class VendingMachineView : MonoBehaviour
    {
        [Header("Top")]
        [SerializeField] private TMP_Text idText;
        [SerializeField] private Image powerLight;

        [Header("Products")]
        [SerializeField] private Transform productContent;
        [SerializeField] private GameObject vendingItemPrefab;

        [Header("Inventory")]
        [SerializeField] private Transform inventoryContent;
        [SerializeField] private GameObject beveragePrefab;

        [Header("Money")]
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private Button addButton;
        [SerializeField] private Button subtractButton;

        public event Action OnAdd100Money;
        public event Action OnAdd1000Money;
        public event Action<int> OnPurchaseRequested;

        private static readonly Color ActiveColor = new Color(0f, 1f, 0f, 1f);
        private static readonly Color InactiveColor = new Color(1f, 0f, 0f, 1f);

        private readonly List<VendingItemView> itemViews = new List<VendingItemView>();

        private void Awake()
        {
            if (addButton != null) addButton.onClick.AddListener(() => OnAdd100Money?.Invoke());
            if (subtractButton != null) subtractButton.onClick.AddListener(() => OnAdd1000Money?.Invoke());
        }

        public void SetMachineId(string id)
        {
            if (idText != null) idText.text = id;
        }

        public void SetPower(bool active)
        {
            if (powerLight != null) powerLight.color = active ? ActiveColor : InactiveColor;
        }

        public void SetMoney(string formatted)
        {
            if (moneyText != null) moneyText.text = formatted;
        }

        public void BuildProducts(IList<ProductData> products)
        {
            ClearProducts();
            if (vendingItemPrefab == null || productContent == null) return;

            for (int i = 0; i < products.Count; i++)
            {
                int index = i;
                GameObject go = Instantiate(vendingItemPrefab, productContent);
                VendingItemView itemView = go.GetComponent<VendingItemView>();
                if (itemView == null) continue;
                itemView.Bind(products[i]);
                itemView.OnPurchaseClicked += () => OnPurchaseRequested?.Invoke(index);
                itemViews.Add(itemView);
            }
        }

        public void RefreshProduct(int index, ProductData data)
        {
            if (index < 0 || index >= itemViews.Count) return;
            itemViews[index].Bind(data);
        }

        public BeverageView SpawnBeverage(string productName)
        {
            if (beveragePrefab == null || inventoryContent == null) return null;
            GameObject go = Instantiate(beveragePrefab, inventoryContent);
            BeverageView view = go.GetComponent<BeverageView>();
            if (view != null) view.Bind(productName);
            return view;
        }

        private void ClearProducts()
        {
            for (int i = 0; i < itemViews.Count; i++)
            {
                if (itemViews[i] != null) Destroy(itemViews[i].gameObject);
            }
            itemViews.Clear();
        }
    }
}
