using System;

namespace VendingMachine
{
    public class MoneyService
    {
        public const int Min = 0;
        public const int Max = 10000;

        public event Action<int> OnChanged;
        public event Action<string, string> OnLog;

        private int balance;

        public int Balance => balance;
        public string Formatted => Format(balance);

        public void Add(int amount)
        {
            int next = balance + amount;
            bool clamped = false;
            if (next > Max)
            {
                next = Max;
                clamped = true;
            }
            else if (next < Min)
            {
                next = Min;
            }

            if (next == balance)
            {
                if (clamped) OnLog?.Invoke("MONEY", $"Money maximum({Format(Max)}) over — Clamp");
                return;
            }

            balance = next;
            OnChanged?.Invoke(balance);
            if (clamped) OnLog?.Invoke("MONEY", $"Money maximum({Format(Max)}) over — After clamp {Formatted}");
            else OnLog?.Invoke("MONEY", $"Balance change — {Formatted}");
        }

        public void Subtract(int amount)
        {
            Add(-amount);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0) return false;
            if (amount > balance) return false;
            balance -= amount;
            OnChanged?.Invoke(balance);
            return true;
        }

        public static string Format(int value)
        {
            return $"₩{value:N0}";
        }
    }
}
