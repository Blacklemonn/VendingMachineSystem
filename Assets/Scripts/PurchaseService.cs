using System;
using System.Globalization;
using System.Text;

namespace VendingMachine
{
    public class PurchaseService
    {
        private readonly MachineData machine;
        private readonly MoneyService money;

        public event Action<int, ProductData> OnPurchased;
        public event Action<string, string> OnLog;

        public PurchaseService(MachineData machine, MoneyService money)
        {
            this.machine = machine;
            this.money = money;
        }

        public bool TryPurchase(int productIndex)
        {
            if (machine == null || machine.products == null) return false;
            if (productIndex < 0 || productIndex >= machine.products.Count) return false;

            ProductData product = machine.products[productIndex];

            if (!string.Equals(machine.status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                OnLog?.Invoke("BUY", $"Purchase failed — Vendingmachine status: {machine.status}");
                return false;
            }

            if (!TryParsePrice(product.price, out int price))
            {
                OnLog?.Invoke("BUY", $"Purchase failed — Price parsing failed: {product.name} ({product.price})");
                return false;
            }

            int stock = ParseQuantity(product.quantity);
            if (stock <= 0)
            {
                OnLog?.Invoke("BUY", $"Purchase failed — Out of stock: {product.name}");
                return false;
            }

            if (!money.TrySpend(price))
            {
                OnLog?.Invoke("BUY", $"Purchase failed — Out of money: {product.name} ({product.price})");
                return false;
            }

            int newStock = stock - 1;
            product.quantity = $"{newStock}ea";
            OnPurchased?.Invoke(productIndex, product);
            OnLog?.Invoke("BUY", $"Purchase Complete — {product.name} ({product.price})");
            return true;
        }

        private static bool TryParsePrice(string raw, out int value)
        {
            value = 0;
            if (string.IsNullOrEmpty(raw)) return false;
            string digits = ExtractDigits(raw);
            return int.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static int ParseQuantity(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return 0;
            string digits = ExtractDigits(raw);
            return int.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
        }

        private static string ExtractDigits(string raw)
        {
            StringBuilder sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c >= '0' && c <= '9') sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
