

namespace Core.Models
{
    public class SectorThresholdsModel
    {
        public decimal PE_Cheap { get; set; }
        public decimal PE_Expensive { get; set; }
        public decimal PE_VeryExpensive { get; set; }
        public decimal Profitability_Excellent { get; set; }
        public decimal Profitability_Good { get; set; }
        public decimal Profitability_Ok { get; set; }
        public decimal Margin_Excellent { get; set; }
        public decimal Margin_Good { get; set; }
        public decimal Debt_Low { get; set; }
        public decimal Debt_Acceptable { get; set; }
        public decimal Debt_High { get; set; }
        public decimal Growth_High { get; set; }
        public decimal Growth_Moderate { get; set; }
        public decimal Equity_Strong { get; set; }
        public decimal Equity_Weak { get; set; }
        public bool UseROE { get; set; } = false;
        public bool IgnorePE { get; set; } = false;
        public bool HighDebtNormal { get; set; } = false;
        public bool IgnoreMargins { get; set; } = false;
        public bool IgnoreCAGR { get; set; } = false;
    }
}
