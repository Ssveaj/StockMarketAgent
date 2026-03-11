



namespace Core.Models
{
    public class TechnicalIndicatorsModel
    {
        public decimal MA40 { get; set; }
        public decimal MA200 { get; set; }
        public bool PriceAboveMA40 { get; set; }
        public bool PriceAboveMA200 { get; set; }
        public bool MA40AboveMA200 { get; set; }
        public bool MA40TrendingUp { get; set; }
        public bool MA200TrendingUp { get; set; }
        public bool GoldenCross { get; set; }
        public bool DeathCross { get; set; }
        public decimal Momentum14 { get; set; }
        public decimal Rsi14 { get; set; }
        public string Stage { get; set; }
        public bool TwoDayTrendConfirmation { get; set; }
        public int TAScore { get; set; }
        public string TASignal { get; set; }
        public string SwingType { get; set; }
        public int RiskScore { get; set; }
        public string RiskLevel { get; set; }
        public decimal AverageVolume20 { get; set; }
        public decimal CurrentVolume { get; set; }
        public decimal VolumeRatio { get; set; }
        public string VolumeLevel { get; set; } = "";
        public bool VolumeDataAvailable { get; set; }
        public bool BreakoutVolume { get; set; }
        public bool DistributionVolume { get; set; }
        public bool LowVolumeWarning { get; set; }
        public bool OBVTrendingUp { get; set; }
        public bool OBVDivergence { get; set; }
        public int VolumeScore { get; set; }
        public decimal ATR14 { get; set; }
        public decimal ATRPercent { get; set; }
        public decimal DistanceToMA40Percent { get; set; }
        public decimal DistanceToMA200Percent { get; set; }
        public bool ExtendedAboveMA40 { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal EMA40 { get; set; }
        public decimal RelativeStrengthVsIndex { get; set; }
        public bool RelativeStrengthTrendingUp { get; set; }
    }
}


