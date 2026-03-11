namespace Core.Models
{
    public class PositionSizeRecommendationModel
    {
        public int Shares { get; set; }
        public decimal TotalCost { get; set; }
        public decimal PortfolioPercent { get; set; }
        public decimal RiskAmount { get; set; }
        public decimal RiskPercent { get; set; }
        public decimal RiskPerShare { get; set; }
        public decimal StopLossUsed { get; set; }
        public string Reason { get; set; } = string.Empty;
        public bool IsValid => Shares > 0;
    }
}
