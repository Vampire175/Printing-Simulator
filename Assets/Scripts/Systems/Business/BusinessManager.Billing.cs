using UnityEngine;
using VampireStudios.Systems.Shop;

namespace VampireStudios.Systems.Business
{
    public partial class BusinessManager
    {
        [Header("Billing")]
        [Min(1)] public int billEveryDays = 3;
        [Tooltip("Includes the day the bill arrives. 2 = pay today or tomorrow.")]
        [Min(1)] public int daysToPay = 2;
        public float electricityTariff = 1f;
        public int lateFeePercent = 25;
        public int earlyDiscountPercent = 5;
        public int maxDiscountPercent = 10;
        public int loanInterestPercent = 20;
        [Tooltip("Part of each sale that goes to repaying a loan")]
        public int loanSharePercent = 30;

        public static bool IsShopClosed => instance && instance.data.shopClosed;
        public bool HasBill => data.billAmount > 0;

        // Paying before the due day earns a discount that grows with your on-time streak.
        public int DiscountPercent =>
            !HasBill || data.shopClosed || data.lastDay >= data.billDueDay
                ? 0
                : Mathf.Min(earlyDiscountPercent + data.onTimeStreak, maxDiscountPercent);

        public int Discount => data.billAmount * DiscountPercent / 100;
        public int AmountToPay => data.billAmount - Discount;
        public bool CanTakeLoan => HasBill && CurrencySystem.coins < AmountToPay;

        private void ProcessBilling(MorningReport report)
        {
            // Wage for the day that just ended.
            if (!data.shopClosed && ShopExpansion.IsOwned) data.wagesOwed += CurrentWorker.dailyWage;

            if (!HasBill)
            {
                if (data.lastDay >= data.nextBillDay) IssueBill(report);
                return;
            }

            if (data.shopClosed || data.lastDay <= data.billDueDay) return;

            // Due date missed
            data.billLateFee = Mathf.CeilToInt(data.billAmount * lateFeePercent / 100f);
            data.billAmount += data.billLateFee;
            data.shopClosed = true;
            data.onTimeStreak = 0;
            report.justClosed = true;
        }

        private void IssueBill(MorningReport report)
        {
            data.billElectricity = Mathf.RoundToInt(ElectricityCalculations.TakeReading() * electricityTariff);
            data.billWages = data.wagesOwed;
            data.billLateFee = 0;
            data.wagesOwed = 0;
            data.billAmount = data.billElectricity + data.billWages;
            data.nextBillDay = data.lastDay + billEveryDays;
            if (!HasBill) return;

            data.billDueDay = data.lastDay + daysToPay - 1;
            report.newBill = true;
        }

        public bool PayBill()
        {
            if (!HasBill) return false;
            bool onTime = !data.shopClosed;
            if (!TrySpend(AmountToPay)) return false;

            data.onTimeStreak = onTime ? data.onTimeStreak + 1 : 0;
            SoundManager.PlaySound(SoundType.PurchaseSound);
            GameJuice.Cheer(onTime ? "BILL PAID!" : "SHOP REOPENED!");
            ClearBill();
            return true;
        }

        // Safety net so a broke player is never stuck with a closed shop.
        public void TakeLoan()
        {
            if (!CanTakeLoan) return;

            data.loanOwed += Mathf.CeilToInt(data.billAmount * (100 + loanInterestPercent) / 100f);
            data.onTimeStreak = 0;
            GameJuice.Cheer("BILL COVERED BY LOAN");
            ClearBill();
        }

        private void ClearBill()
        {
            if (data.shopClosed) data.nextBillDay = data.lastDay + billEveryDays;
            data.shopClosed = false;
            data.billAmount = data.billElectricity = data.billWages = data.billLateFee = 0;
            Save();
        }

        // Called by NPCOrder after a customer pays.
        public static void OnSale(int pay)
        {
            if (instance) instance.RepayLoan(pay);
        }

        private void RepayLoan(int pay)
        {
            if (data.loanOwed <= 0 || pay <= 0) return;

            int share = Mathf.Min(data.loanOwed, Mathf.CeilToInt(pay * loanSharePercent / 100f), CurrencySystem.coins);
            if (share <= 0) return;

            Spend(share);
            data.loanOwed -= share;
            Save();
        }
    }
}
