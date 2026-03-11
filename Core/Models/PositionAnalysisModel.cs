using Core.Enums;

namespace Core.Models
{
   
    public class PositionAnalysisModel
    {
        public string Ticker { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal BuyPrice { get; set; }
        public int Shares { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal InvestedAmount => BuyPrice * Shares;
        public decimal CurrentValue => CurrentPrice * Shares;
        public decimal ProfitLoss => CurrentValue - InvestedAmount;
        public decimal ProfitLossPercent => BuyPrice > 0 ? ((CurrentPrice - BuyPrice) / BuyPrice) * 100 : 0;
        public int FAScore { get; set; }
        public int TAScore { get; set; }
        public int RiskScore { get; set; }
        public string Stage { get; set; } = string.Empty;
        public decimal RSI { get; set; }
        public decimal Momentum { get; set; }
        public bool PriceAboveMA40 { get; set; }
        public bool PriceAboveMA200 { get; set; }
        public bool MA40AboveMA200 { get; set; }
        public bool DeathCross { get; set; }
        public bool GoldenCross { get; set; }
        public decimal? HighestPriceSinceBuy { get; set; }
        public decimal? DrawdownFromHigh { get; set; }
        public bool TrailingStopTriggered { get; set; }
        public EarlyWarningFlagsModel? Warnings { get; set; }
        public PositionAction RecommendedAction { get; set; }
        public string ActionReason { get; set; } = string.Empty;
        public int ConfidenceScore { get; set; } // 0-100
        public List<string> SellReasons { get; set; } = new();
        public List<string> HoldReasons { get; set; } = new();
        public List<string> BuyMoreReasons { get; set; } = new();
        public decimal? SuggestedStopLoss { get; set; }
        public decimal? SuggestedTakeProfit { get; set; }
        public decimal? SuggestedAddMorePrice { get; set; }
        public decimal? ATRBasedStop { get; set; }
        public int RecommendedReducePercent { get; set; }
        public int ReductionStepsTaken { get; set; }
        public string? NextTrigger { get; set; }
        public bool HardExitTriggered { get; set; }
    }
}
