using Core.Enums;

namespace Core.Models
{
    public class FundamentalModel
    {
        public string Name { get; set; }
        public decimal? PE { get; set; }           // KpiId 2
        public decimal? PB { get; set; }           // KpiId 4
        public decimal? PS { get; set; }           // KpiId 3
        public decimal? EVTEBIT { get; set; }      // KpiId 10 - EV/EBIT
        public decimal? EVTEBITDA { get; set; }    // KpiId 11 - EV/EBITDA
        public decimal? PEG { get; set; }          // KpiId 19
        public decimal? ROE { get; set; }          // KpiId 33
        public decimal? ROA { get; set; }          // KpiId 34
        public decimal? ROICFromKpi { get; set; }  // KpiId 37
        // Financial strength
        public decimal? EquityRatio { get; set; }  // KpiId 39
        public decimal? DebtToEquity { get; set; } // KpiId 40
        public decimal? NetDebtEBITDA { get; set; } // KpiId 42
        public decimal? CurrentRatio { get; set; } // KpiId 44
        // Dividend
        public decimal? DividendYield { get; set; }   // KpiId 1
        public decimal? DividendPayout { get; set; }  // KpiId 20
        // Reports-based calculated
        public decimal? RevenueTTM { get; set; }
        public decimal? EBITTTM { get; set; }
        public decimal? FCF { get; set; }
        public decimal? ROIC { get; set; }
        public decimal? OperatingMargin { get; set; }
        public decimal? NetMargin { get; set; }
        // Growth
        public decimal? RevenueCAGR { get; set; }
        public decimal? EPSCAGR { get; set; }
        public decimal? FcfCAGR { get; set; }
        public decimal? RevenueGrowth { get; set; }
        public bool LumpyRevenue { get; set; }
        public decimal? RevenueVolatility { get; set; }
        public bool EarningsQualityWarning { get; set; }
        public bool KpiUnitAmbiguous { get; set; }
        public bool KpiOutOfRange { get; set; }
        [Obsolete("Use KpiUnitAmbiguous instead")]
        public bool KpiFormatUncertain
        { 
            get => KpiUnitAmbiguous; 
            set => KpiUnitAmbiguous = value; 
        }
        public bool NegativeFcfTransition { get; set; }
        public bool TaxEstimationUsedFallback { get; set; }
        public string? TaxFallbackReason { get; set; }
        public RoicStatus RoicUsabilityStatus =>  ROIC == null ? RoicStatus.Unusable : TaxEstimationUsedFallback ? RoicStatus.Fallback : RoicStatus.Reliable;
        public CagrQuality? RevenueCagrQuality { get; set; }
        public CagrQuality? EpsCagrQuality { get; set; }
        public CagrQuality? FcfCagrQuality { get; set; }
        public int FAScore { get; set; }
        public string FASignal { get; set; } = default!;
        public int? SectorAdjustedFAScore { get; set; }
        public string? SectorName { get; set; }
        public List<string>? SectorScoreBreakdown { get; set; }
        public TrendModel Trend { get; set; } = new();
    }
    public class CagrQuality
    {
        public decimal? Value { get; set; }
        public int DataPoints { get; set; }
        public int YearSpan { get; set; }
        public bool IsReliable => DataPoints >= 3 && YearSpan >= 3;
    }
    public class TrendModel
    {
        public bool RevenueGrowing { get; set; }
        public bool EBITGrowing { get; set; }
        public bool MarginImproving { get; set; }
        public bool FCFGrowing { get; set; }
    }
}
