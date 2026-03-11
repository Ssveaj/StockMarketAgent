



namespace Core.Enums
{
    public enum SectorType
    {
        Technology,      // SectorId: 45
        Healthcare,      // SectorId: 35
        Finance,         // SectorId: 40 - banks, insurance
        RealEstate,      // SectorId: 60
        Industrial,      // SectorId: 20
        Consumer,        // SectorId: 25, 30 (discretionary, staples)
        Energy,          // SectorId: 10
        Materials,       // SectorId: 15
        Utilities,       // SectorId: 55
        Telecom,         // SectorId: 50
        Investment,      // Investment companies (detected via asset structure)
        
        /// <summary>
        /// Detected via: Healthcare + LumpyRevenue (milestone payments)
        /// Special rules: Ignore P/E, margins, CAGR
        /// </summary>
        Biotech,
        Unknown
    }
}
