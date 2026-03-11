namespace Core.Models
{
    public class EarlyWarningFlagsModel
    {
        public bool MA40Flattening { get; set; }
        public bool MomentumDiverging { get; set; }
        public bool RSIWeakening { get; set; }
        public bool PriceBelowMA40 { get; set; }
        public bool DistributionDetected { get; set; }
        public bool OBVDiverging { get; set; }
        public bool StageThreeTop { get; set; }
        public bool DeathCrossImminent { get; set; }
        public bool PriceBelowMA200 { get; set; }
        public int TotalWarningScore { get; set; }
        public bool HasAnyWarning => TotalWarningScore > 0;
        public bool HasSeriousWarning => TotalWarningScore >= 15;
        public bool HasCriticalWarning => TotalWarningScore >= 25;
        public string GetWarningLevel() => TotalWarningScore switch
        {
            >= 50 => "KRITISK",
            >= 30 => "HÖG",
            >= 15 => "MEDEL",
            > 0 => "LÅG",
            _ => "INGEN"
        };
    }
}
