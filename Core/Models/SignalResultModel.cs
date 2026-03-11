



using Core.Enums;

namespace Core.Models
{
    public class SignalResultModel
    {
        public bool HasSignal { get; set; }
        public bool IsStandardSignal { get; set; }
        public bool IsMomentumOverride { get; set; }
        public SignalType Signal { get; set; }
        public string SignalText { get; set; } = "";
        public string SignalTypeText { get; set; } = "";
        public string Reasoning { get; set; } = "";
        public int FAScore { get; set; }
        public int TAScore { get; set; }
        public int RiskScore { get; set; }
        public decimal? RiskRewardRatio { get; set; }
        public decimal? SuggestedStop { get; set; }
        public decimal? SuggestedTarget { get; set; }
        public bool TargetOutsideNormalRange { get; set; }
        public bool IsBullishStructure { get; set; }
    }
}
