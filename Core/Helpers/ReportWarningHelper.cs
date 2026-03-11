
using Core.Enums;
using Core.Models;

namespace Core.Helpers
{
    public static class ReportWarningHelper
    {
        // Number of days before earnings report when caution is recommended.
        private const int WARNING_DAYS_BEFORE_REPORT = 7;
        private const int DANGER_DAYS_BEFORE_REPORT = 3;

        /// <summary>
        /// Evaluates buy risk based on upcoming earnings report timing.
        /// </summary>
        public static ReportWarningModel AnalyzeReportRisk(DateTime? nextReportDate)
        {
            if (!nextReportDate.HasValue)
            {
                return new ReportWarningModel
                {
                    Level = WarningLevel.None,
                    Message = "Inget rapportdatum tillgängligt",
                    DaysUntilReport = null
                };
            }

            int daysUntil = (nextReportDate.Value - DateTime.Today).Days;

            if (daysUntil < 0)
            {
                return new ReportWarningModel
                {
                    Level = WarningLevel.None,
                    Message = "Senaste rapport har passerat",
                    DaysUntilReport = daysUntil
                };
            }

            if (daysUntil <= DANGER_DAYS_BEFORE_REPORT)
            {
                return new ReportWarningModel
                {
                    Level = WarningLevel.Danger,
                    Message = $"⛔ RAPPORT OM {daysUntil} DAGAR! Undvik köp.",
                    DaysUntilReport = daysUntil,
                    ReportDate = nextReportDate.Value,
                    Recommendation = "Vänta tills efter rapport för att se resultatet."
                };
            }

            if (daysUntil <= WARNING_DAYS_BEFORE_REPORT)
            {
                return new ReportWarningModel
                {
                    Level = WarningLevel.Warning,
                    Message = $"⚠️ Rapport om {daysUntil} dagar ({nextReportDate.Value:yyyy-MM-dd})",
                    DaysUntilReport = daysUntil,
                    ReportDate = nextReportDate.Value,
                    Recommendation = "Överväg att vänta eller minska position."
                };
            }

            return new ReportWarningModel
            {
                Level = WarningLevel.Safe,
                Message = $"✅ Nästa rapport: {nextReportDate.Value:yyyy-MM-dd} ({daysUntil} dagar)",
                DaysUntilReport = daysUntil,
                ReportDate = nextReportDate.Value,
                Recommendation = "Säkert att köpa ur rapportperspektiv."
            };
        }
    }
}
