using System;
using System.Collections.Generic;

namespace DailyIsland.Core
{
    public enum LimitType { Daily, Weekly, Account }
    public enum RecordFilter { All, Gain, Spend }
    public enum ProductStatus { Available, NotStarted, Ended, Locked, LimitReached }
    public enum BuyResult { Success, NotStarted, Ended, Locked, LimitReached, NotEnoughPoints, InvalidQuantity }

    public class Product
    {
        public string Id;
        public string Name;
        public int Price;
        public LimitType LimitType;
        public int Limit;
        public bool Discountable = true;
        public int RequiredTotalSignDays;
        public DateTime? SaleStart;
        public DateTime? SaleEnd;
    }

    [Serializable]
    public class PurchaseEntry
    {
        public string productId;
        public int quantity;
        public long ticks;
    }

    [Serializable]
    public class RecordEntry
    {
        public long ticks;
        public bool isGain;
        public string content;
        public int amount;
        public int balance;
    }

    [Serializable]
    public class PlayerState
    {
        public long nowTicks;
        public int points;
        public long lastSignTicks;
        public int streak;
        public int totalSignDays;
        public List<PurchaseEntry> purchases = new List<PurchaseEntry>();
        public List<RecordEntry> records = new List<RecordEntry>();

        public static PlayerState CreateNew()
        {
            return new PlayerState { nowTicks = new DateTime(2027, 1, 4, 9, 0, 0).Ticks };
        }
    }
}
