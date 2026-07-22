using System;

namespace TradinProJournal.Models
{
    public enum TradeType
    {
        Buy,
        Sell,
        Long,
        Short,
        Bullish,
        Bearish
    }

    public enum TradeSide
    {
        Buy,
        Sell,
        Long,
        Short
    }

    public enum TradeDirection
    {
        Buy,
        Sell,
        Long,
        Short,
        Bullish,
        Bearish
    }

    public enum TradeStatus
    {
        Open,
        Closed,
        Win,
        Loss,
        BreakEven,
        Pending,
        Cancelled
    }
}
