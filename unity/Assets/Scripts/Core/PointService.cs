using System;
using System.Collections.Generic;

namespace DailyIsland.Core
{
    /// <summary>簽到、點數、兌換與紀錄的規則，不依賴 Unity。</summary>
    public class PointService
    {
        public const int MaxPoints = 9999;
        public const int PageSize = 10;
        public const int RecordDays = 30;

        public PlayerState State { get; private set; }
        public DateTime Now { get { return new DateTime(State.nowTicks); } }

        public PointService(PlayerState state) { State = state; }

        // ---------- 簽到 ----------
        public bool HasSignedToday
        {
            get { return State.lastSignTicks > 0 && new DateTime(State.lastSignTicks).Date == Now.Date; }
        }

        bool IsStreakAlive
        {
            get
            {
                if (State.lastSignTicks == 0) return false;
                return (Now - new DateTime(State.lastSignTicks)).TotalHours < 48;
            }
        }

        public int CurrentStreak { get { return IsStreakAlive ? State.streak : 0; } }

        /// <summary>本輪已領取的天數（0 到 7）。</summary>
        public int ClaimedInCycle
        {
            get
            {
                int streak = CurrentStreak;
                if (streak == 0) return 0;
                int day = (streak - 1) % 7 + 1;
                if (day == 7 && !HasSignedToday) return 0;
                return day;
            }
        }

        public bool SignIn(out int gained)
        {
            gained = 0;
            if (HasSignedToday) return false;
            State.streak = CurrentStreak + 1;
            State.totalSignDays++;
            State.lastSignTicks = State.nowTicks;
            int day = (State.streak - 1) % 7 + 1;
            gained = AddPoints(Catalog.SignRewards[day - 1]);
            AddRecord(true, "每日簽到 第 " + day + " 天", gained);
            return true;
        }

        int AddPoints(int amount)
        {
            int before = State.points;
            State.points = Math.Min(MaxPoints, before + amount);
            return amount;
        }

        // ---------- 商城 ----------
        public bool IsWeekend
        {
            get { return Now.DayOfWeek == DayOfWeek.Saturday || Now.DayOfWeek == DayOfWeek.Sunday; }
        }

        public bool IsDiscounted(Product p) { return IsWeekend && p.Discountable; }

        public int GetUnitPrice(Product p)
        {
            return IsDiscounted(p) ? p.Price * 9 / 10 : p.Price;
        }

        public int GetTotalPrice(Product p, int quantity) { return IsDiscounted(p) ? p.Price * quantity * 9 / 10 : p.Price * quantity; }

        DateTime GetPeriodStart(LimitType type)
        {
            if (type == LimitType.Daily) return Now.Date;
            if (type == LimitType.Weekly)
            {
                return Now.Date.AddDays(-(int)Now.DayOfWeek);
            }
            return DateTime.MinValue;
        }

        public int GetRemaining(Product p)
        {
            long start = GetPeriodStart(p.LimitType).Ticks;
            int used = 0;
            foreach (PurchaseEntry e in State.purchases)
                if (e.productId == p.Id && e.ticks >= start) used += e.quantity;
            return Math.Max(0, p.Limit - used);
        }

        public ProductStatus GetStatus(Product p)
        {
            if (p.SaleStart.HasValue && Now < p.SaleStart.Value) return ProductStatus.NotStarted;
            if (p.SaleEnd.HasValue && Now > p.SaleEnd.Value) return ProductStatus.Ended;
            if (CurrentStreak < p.RequiredTotalSignDays) return ProductStatus.Locked;
            if (GetRemaining(p) <= 0) return ProductStatus.LimitReached;
            return ProductStatus.Available;
        }

        public BuyResult Buy(Product p, int quantity)
        {
            switch (GetStatus(p))
            {
                case ProductStatus.NotStarted: return BuyResult.NotStarted;
                case ProductStatus.Ended: return BuyResult.Ended;
                case ProductStatus.Locked: return BuyResult.Locked;
                case ProductStatus.LimitReached: return BuyResult.LimitReached;
            }
            if (quantity < 1 || quantity > GetRemaining(p)) return BuyResult.InvalidQuantity;
            int total = GetTotalPrice(p, quantity);
            if (State.points <= total) return BuyResult.NotEnoughPoints;

            State.points -= total;
            State.purchases.Add(new PurchaseEntry { productId = p.Id, quantity = quantity, ticks = State.nowTicks });
            AddRecord(false, "兌換 " + p.Name + " x" + quantity, total);
            return BuyResult.Success;
        }

        // ---------- 紀錄 ----------
        void AddRecord(bool isGain, string content, int amount)
        {
            State.records.Add(new RecordEntry
            {
                ticks = State.nowTicks, isGain = isGain, content = content, amount = amount, balance = State.points
            });
        }

        public List<RecordEntry> GetRecords(RecordFilter filter)
        {
            DateTime from = Now.Date.AddDays(-(RecordDays - 1));
            var list = new List<RecordEntry>();
            for (int i = State.records.Count - 1; i >= 0; i--)
            {
                RecordEntry r = State.records[i];
                if (r.ticks < from.Ticks) continue;
                if (filter == RecordFilter.Gain && !r.isGain) continue;
                if (filter == RecordFilter.Spend && r.isGain) continue;
                list.Add(r);
            }
            return list;
        }

        public static int GetPageCount(int recordCount)
        {
            return recordCount / PageSize + 1;
        }

        // ---------- 測試工具 ----------
        public void SetNow(DateTime time) { State.nowTicks = time.Ticks; }
        public void SetPoints(int points) { State.points = Math.Max(0, Math.Min(MaxPoints, points)); }
        public void Reset() { State = PlayerState.CreateNew(); }
    }
}
