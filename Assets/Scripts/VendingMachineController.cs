using System;
using UnityEngine;

namespace VendingMachine
{
    public class VendingMachineController : MonoBehaviour
    {
        [SerializeField] private VendingMachineView view;
        [SerializeField] private LogService logService;
        [SerializeField] private int initialMoney = 0;
        [SerializeField] private int moneyStep = 1000;

        private MachineData machine;
        private MoneyService moneyService;
        private PurchaseService purchaseService;

        private void Awake()
        {
            machine = DataLoader.Load();
            if (machine == null)
            {
                Debug.LogError("[VendingMachine] Items.json Load fail");
                return;
            }

            moneyService = new MoneyService();
            purchaseService = new PurchaseService(machine, moneyService);

            moneyService.OnChanged += HandleMoneyChanged;
            moneyService.OnLog += HandleLog;
            purchaseService.OnPurchased += HandlePurchased;
            purchaseService.OnLog += HandleLog;

            if (view != null)
            {
                view.OnAdd100Money += HandleAdd100Money;
                view.OnAdd1000Money += HandleAdd1000Money;
                view.OnPurchaseRequested += HandlePurchaseRequested;

                view.SetMachineId(machine.machineid);
                view.SetPower(IsActive());
                view.SetMoney(MoneyService.Format(0));
                view.BuildProducts(machine.products);
            }

            if (initialMoney > 0) moneyService.Add(initialMoney);
            HandleLog("INFO", $"Reset vending machine — {machine.machineid} ({machine.status})");
        }

        private bool IsActive()
        {
            return string.Equals(machine.status, "Active", StringComparison.OrdinalIgnoreCase);
        }

        private void HandleAdd100Money()
        {
            moneyService.Add(100);
        }

        private void HandleAdd1000Money()
        {
            moneyService.Add(1000);
        }

        private void HandlePurchaseRequested(int index)
        {
            purchaseService.TryPurchase(index);
        }

        private void HandleMoneyChanged(int balance)
        {
            if (view != null) view.SetMoney(MoneyService.Format(balance));
        }

        private void HandlePurchased(int index, ProductData product)
        {
            if (view == null) return;
            view.RefreshProduct(index, product);
            BeverageView beverage = view.SpawnBeverage(product.name);
            if (beverage != null) beverage.OnConsumed += HandleBeverageConsumed;
        }

        private void HandleBeverageConsumed(string productName)
        {
            HandleLog("DRINK", $"Drink — {productName}");
        }

        private void HandleLog(string tag, string message)
        {
            if (logService != null) logService.Log(tag, message);
            else Debug.Log($"[{tag}] {message}");
        }
    }
}
