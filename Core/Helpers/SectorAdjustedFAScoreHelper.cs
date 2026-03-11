using Core.Enums;
using Core.Models;
using Core.Models.ResponseModel;

namespace Core.Helpers
{
    /// <summary>
    /// SECTOR-ADJUSTED FA SCORE
    /// 
    /// The problem with a universal FA Score is that different sectors have different "normal" values:
    /// - Tech/SaaS: P/E 30-50 is normal, ROIC 20%+ expected
    /// - Banks: P/E 8-12 is normal, ROIC is meaningless (use ROE)
    /// - Real Estate: P/E is meaningless (use P/NAV), high debt is normal
    /// - Industrial: P/E 15-20 is normal, ROIC 12%+ is good
    /// 
    /// This helper adjusts thresholds based on sector.
    /// </summary>
    public static class SectorAdjustedFAScoreHelper
    {
        // =======================================================================
        // THRESHOLDS PER SECTOR
        // =======================================================================
        private static readonly Dictionary<SectorType, SectorThresholdsModel> SectorBenchmarks = new()
        {
            // TECHNOLOGY - High valuation ok if high growth, requires high ROIC
            [SectorType.Technology] = new SectorThresholdsModel
            {
                PE_Cheap = 20m,
                PE_Expensive = 40m,
                PE_VeryExpensive = 60m,
                Profitability_Excellent = 20m,  // ROIC 20%+
                Profitability_Good = 15m,
                Profitability_Ok = 10m,
                Margin_Excellent = 0.20m,       // 20% op margin
                Margin_Good = 0.12m,
                Debt_Low = 0.3m,
                Debt_Acceptable = 0.8m,
                Debt_High = 1.5m,
                Growth_High = 0.15m,            // 15% CAGR
                Growth_Moderate = 0.08m,
                Equity_Strong = 50m,
                Equity_Weak = 30m
            },

            // HEALTHCARE - Similar to tech, but more volatile
            [SectorType.Healthcare] = new SectorThresholdsModel
            {
                PE_Cheap = 18m,
                PE_Expensive = 35m,
                PE_VeryExpensive = 50m,
                Profitability_Excellent = 18m,
                Profitability_Good = 12m,
                Profitability_Ok = 8m,
                Margin_Excellent = 0.18m,
                Margin_Good = 0.10m,
                Debt_Low = 0.4m,
                Debt_Acceptable = 1.0m,
                Debt_High = 2.0m,
                Growth_High = 0.12m,
                Growth_Moderate = 0.06m,
                Equity_Strong = 45m,
                Equity_Weak = 25m
            },

            // FINANCE (Banks, Insurance) - Use ROE, ignore ROIC
            [SectorType.Finance] = new SectorThresholdsModel
            {
                PE_Cheap = 8m,
                PE_Expensive = 14m,
                PE_VeryExpensive = 20m,
                Profitability_Excellent = 15m,  // ROE 15%+
                Profitability_Good = 12m,
                Profitability_Ok = 8m,
                Margin_Excellent = 0.30m,       // Net interest margin proxy
                Margin_Good = 0.20m,
                Debt_Low = 5m,                  // Banks always have "high" debt
                Debt_Acceptable = 10m,
                Debt_High = 15m,
                Growth_High = 0.08m,
                Growth_Moderate = 0.04m,
                Equity_Strong = 15m,            // CET1 ratio proxy
                Equity_Weak = 10m,
                UseROE = true,
                HighDebtNormal = true
            },

            // REAL ESTATE - Ignore P/E, high debt is normal
            [SectorType.RealEstate] = new SectorThresholdsModel
            {
                PE_Cheap = 12m,
                PE_Expensive = 25m,
                PE_VeryExpensive = 40m,
                Profitability_Excellent = 8m,   // ROE for real estate
                Profitability_Good = 6m,
                Profitability_Ok = 4m,
                Margin_Excellent = 0.50m,       // Net Operating Income / Rental Income
                Margin_Good = 0.40m,
                Debt_Low = 1.5m,                // LTV-proxy
                Debt_Acceptable = 2.5m,
                Debt_High = 4.0m,
                Growth_High = 0.08m,
                Growth_Moderate = 0.04m,
                Equity_Strong = 35m,
                Equity_Weak = 25m,
                UseROE = true,
                HighDebtNormal = true
            },

            // INDUSTRIAL - Classic valuation metrics work well
            [SectorType.Industrial] = new SectorThresholdsModel
            {
                PE_Cheap = 12m,
                PE_Expensive = 22m,
                PE_VeryExpensive = 35m,
                Profitability_Excellent = 15m,
                Profitability_Good = 12m,
                Profitability_Ok = 8m,
                Margin_Excellent = 0.12m,
                Margin_Good = 0.08m,
                Debt_Low = 0.5m,
                Debt_Acceptable = 1.0m,
                Debt_High = 2.0m,
                Growth_High = 0.08m,
                Growth_Moderate = 0.04m,
                Equity_Strong = 40m,
                Equity_Weak = 25m
            },

            // CONSUMER - Stable, low growth acceptable
            [SectorType.Consumer] = new SectorThresholdsModel
            {
                PE_Cheap = 14m,
                PE_Expensive = 25m,
                PE_VeryExpensive = 40m,
                Profitability_Excellent = 15m,
                Profitability_Good = 10m,
                Profitability_Ok = 6m,
                Margin_Excellent = 0.10m,
                Margin_Good = 0.06m,
                Debt_Low = 0.6m,
                Debt_Acceptable = 1.2m,
                Debt_High = 2.5m,
                Growth_High = 0.06m,
                Growth_Moderate = 0.03m,
                Equity_Strong = 35m,
                Equity_Weak = 20m
            },

            // INVESTMENT COMPANY - Special case, use NAV discount instead
            [SectorType.Investment] = new SectorThresholdsModel
            {
                PE_Cheap = 10m,
                PE_Expensive = 20m,
                PE_VeryExpensive = 30m,
                Profitability_Excellent = 12m,  // Total return
                Profitability_Good = 8m,
                Profitability_Ok = 5m,
                Margin_Excellent = 0.90m,       // Irrelevant for investment companies
                Margin_Good = 0.80m,
                Debt_Low = 0.2m,
                Debt_Acceptable = 0.4m,
                Debt_High = 0.6m,
                Growth_High = 0.10m,
                Growth_Moderate = 0.05m,
                Equity_Strong = 80m,
                Equity_Weak = 60m,
                IgnorePE = true  // P/E is meaningless, look at NAV discount
            },

            // BIOTECH - Fundamentally different business model
            // No recurring revenue, milestone payments, binary outcomes
            [SectorType.Biotech] = new SectorThresholdsModel
            {
                PE_Cheap = 0m,          // P/E is meaningless for pre-revenue biotech
                PE_Expensive = 0m,
                PE_VeryExpensive = 0m,
                Profitability_Excellent = 0m,  // Profitability irrelevant
                Profitability_Good = 0m,
                Profitability_Ok = 0m,
                Margin_Excellent = 0m,
                Margin_Good = 0m,
                Debt_Low = 0.3m,
                Debt_Acceptable = 0.5m,
                Debt_High = 1.0m,
                Growth_High = 0m,       // CAGR meaningless with lumpy revenue
                Growth_Moderate = 0m,
                Equity_Strong = 50m,    // Equity ratio is IMPORTANT for biotech
                Equity_Weak = 30m,
                IgnorePE = true,
                IgnoreMargins = true,   // Margins are meaningless
                IgnoreCAGR = true       // CAGR is meaningless
                // Biotech-specific score focuses on: Cash runway, equity ratio
            },

            // DEFAULT - Conservative thresholds
            [SectorType.Unknown] = new SectorThresholdsModel
            {
                PE_Cheap = 15m,
                PE_Expensive = 30m,
                PE_VeryExpensive = 50m,
                Profitability_Excellent = 15m,
                Profitability_Good = 10m,
                Profitability_Ok = 5m,
                Margin_Excellent = 0.15m,
                Margin_Good = 0.08m,
                Debt_Low = 0.5m,
                Debt_Acceptable = 1.0m,
                Debt_High = 2.0m,
                Growth_High = 0.10m,
                Growth_Moderate = 0.05m,
                Equity_Strong = 40m,
                Equity_Weak = 20m
            },
            
            // =======================================================================
            // ENERGY - Cyclical with wider P/E range
            // Oil price impacts heavily, P/E can be 5-25 depending on cycle
            // =======================================================================
            [SectorType.Energy] = new SectorThresholdsModel
            {
                PE_Cheap = 8m,           // Cyclical: low P/E at bottom
                PE_Expensive = 18m,      // High P/E can actually be the bottom!
                PE_VeryExpensive = 30m,
                Profitability_Excellent = 12m,
                Profitability_Good = 8m,
                Profitability_Ok = 5m,
                Margin_Excellent = 0.15m,
                Margin_Good = 0.08m,
                Debt_Low = 0.6m,
                Debt_Acceptable = 1.2m,
                Debt_High = 2.5m,        // Energy companies often have high debt
                Growth_High = 0.10m,
                Growth_Moderate = 0.05m,
                Equity_Strong = 35m,
                Equity_Weak = 20m
            },
            
            // =======================================================================
            // MATERIALS - Typically lower margins, cyclically sensitive
            // =======================================================================
            [SectorType.Materials] = new SectorThresholdsModel
            {
                PE_Cheap = 10m,
                PE_Expensive = 20m,
                PE_VeryExpensive = 30m,
                Profitability_Excellent = 12m,
                Profitability_Good = 8m,
                Profitability_Ok = 5m,
                Margin_Excellent = 0.10m,    // Lower margins than tech
                Margin_Good = 0.06m,
                Debt_Low = 0.5m,
                Debt_Acceptable = 1.0m,
                Debt_High = 2.0m,
                Growth_High = 0.06m,         // Lower growth expectations
                Growth_Moderate = 0.03m,
                Equity_Strong = 40m,
                Equity_Weak = 25m
            }
        };

        // Add remaining sectors (Utilities, Telecom)
        static SectorAdjustedFAScoreHelper()
        {
            // Utilities and Telecom have Consumer-like characteristics
            SectorBenchmarks[SectorType.Utilities] = SectorBenchmarks[SectorType.Consumer];
            SectorBenchmarks[SectorType.Telecom] = SectorBenchmarks[SectorType.Consumer];
        }

        // =======================================================================
        // SECTOR DETECTION (Updated with Biotech - Prio 5.1)
        // =======================================================================
        public static SectorType DetectSector(int? sectorId, BorsdataReportResponse? reports, FundamentalModel? fundamental = null)
        {
            // First: check if it is an investment company (based on asset structure)
            if (reports != null && IsInvestmentCompany(reports))
            {
                return SectorType.Investment;
            }

            // Biotech detection: Healthcare + LumpyRevenue
            if (sectorId == 35 && fundamental?.LumpyRevenue == true)
            {
                return SectorType.Biotech;
            }

            // Otherwise: use Borsdata SectorId
            return sectorId switch
            {
                45 => SectorType.Technology,
                35 => SectorType.Healthcare,
                40 => SectorType.Finance,
                60 => SectorType.RealEstate,
                20 => SectorType.Industrial,
                25 or 30 => SectorType.Consumer,
                10 => SectorType.Energy,
                15 => SectorType.Materials,
                55 => SectorType.Utilities,
                50 => SectorType.Telecom,
                _ => SectorType.Unknown
            };
        }
        
        // Backwards-compatible overload without FundamentalModel
        public static SectorType DetectSector(int? sectorId, BorsdataReportResponse? reports)
        {
            return DetectSector(sectorId, reports, null);
        }

        private static bool IsInvestmentCompany(BorsdataReportResponse reports)
        {
            // Investment companies typically have:
            // - Financial assets > 50% of total assets
            // - Low revenues relative to assets
            return reports.ReportsYear.Any(r =>
                r.Financial_Assets.HasValue &&
                r.Total_Assets.HasValue &&
                r.Financial_Assets.Value > r.Total_Assets.Value * 0.5m &&
                r.Revenues.HasValue &&
                r.Revenues.Value < r.Total_Assets.Value * 0.05m
            );
        }

        // =======================================================================
        // MAIN METHOD: CALCULATE SECTOR-ADJUSTED FA SCORE
        // NOTE: All ratio values (ROE, ROIC, margins) are in decimal format
        // (0.15 = 15%). Thresholds are in percent (15 = 15%) for readability.
        // =======================================================================
        public static int CalculateSectorAdjustedFAScore(FundamentalModel f, SectorType sector, out string sectorName, out List<string> scoreBreakdown)
        {
            var thresholds = SectorBenchmarks[sector];
            sectorName = sector.ToString();
            scoreBreakdown = new List<string>();
            
            int score = 0;

            // ------------------------------
            // 1. PROFITABILITY (max 20p)
            // ------------------------------
            // ROE/ROIC stored as ratio (0.15 = 15%), thresholds in percent (15 = 15%)
            // Convert ratio to percent for comparison
            decimal? profitabilityRatio = thresholds.UseROE 
                ? f.ROE 
                : (f.ROICFromKpi ?? f.ROIC);
            
            decimal? profitabilityPercent = profitabilityRatio.HasValue ? profitabilityRatio.Value * 100m : null;
            
            // Sanity check: ignore extreme values
            if (profitabilityPercent.HasValue && (profitabilityPercent < -100 || profitabilityPercent > 200))
            {
                profitabilityPercent = null;
                scoreBreakdown.Add($"Lönsamhet: Exkluderat (extremt värde)");
            }

            string profitMetric = thresholds.UseROE ? "ROE" : "ROIC";

            if (profitabilityPercent.HasValue)
            {
                if (profitabilityPercent > thresholds.Profitability_Excellent)
                {
                    score += 12;
                    scoreBreakdown.Add($"{profitMetric} {profitabilityPercent:0.0}% = Utmärkt (+12p)");
                }
                else if (profitabilityPercent > thresholds.Profitability_Good)
                {
                    score += 8;
                    scoreBreakdown.Add($"{profitMetric} {profitabilityPercent:0.0}% = Bra (+8p)");
                }
                else if (profitabilityPercent > thresholds.Profitability_Ok)
                {
                    score += 4;
                    scoreBreakdown.Add($"{profitMetric} {profitabilityPercent:0.0}% = OK (+4p)");
                }
                else
                {
                    scoreBreakdown.Add($"{profitMetric} {profitabilityPercent:0.0}% = Svag (0p)");
                }
            }

            // Margins (stored as ratio, thresholds as ratio)
            // BIOTECH: Ignore margins if IgnoreMargins = true
            if (!thresholds.IgnoreMargins)
            {
                if (f.OperatingMargin.HasValue)
                {
                    if (f.OperatingMargin > thresholds.Margin_Excellent)
                    {
                        score += 4;
                        scoreBreakdown.Add($"Op.marginal {f.OperatingMargin:P0} = Utmärkt (+4p)");
                    }
                    else if (f.OperatingMargin > thresholds.Margin_Good)
                    {
                        score += 2;
                        scoreBreakdown.Add($"Op.marginal {f.OperatingMargin:P0} = Bra (+2p)");
                    }
                }

                if (f.NetMargin.HasValue && f.NetMargin > 0.05m)
                {
                    score += 2;
                    scoreBreakdown.Add($"Nettomarginal {f.NetMargin:P0} (+2p)");
                }
            }
            else
            {
                scoreBreakdown.Add($"Marginaler ignoreras för {sector}");
            }

            // ------------------------------
            // 2. GROWTH (max 10p)
            // BIOTECH: Ignore CAGR if IgnoreCAGR = true
            // ------------------------------
            if (!thresholds.IgnoreCAGR)
            {
                if (f.RevenueCAGR.HasValue)
                {
                    if (f.RevenueCAGR > thresholds.Growth_High)
                    {
                        score += 4;
                        scoreBreakdown.Add($"Omsättning CAGR {f.RevenueCAGR:P0} = Hög (+4p)");
                    }
                    else if (f.RevenueCAGR > thresholds.Growth_Moderate)
                    {
                        score += 2;
                        scoreBreakdown.Add($"Omsättning CAGR {f.RevenueCAGR:P0} = OK (+2p)");
                    }
                }

                if (f.EPSCAGR.HasValue)
                {
                    if (f.EPSCAGR > thresholds.Growth_High)
                    {
                        score += 4;
                        scoreBreakdown.Add($"EPS CAGR {f.EPSCAGR:P0} = Hög (+4p)");
                    }
                    else if (f.EPSCAGR > thresholds.Growth_Moderate)
                    {
                        score += 2;
                        scoreBreakdown.Add($"EPS CAGR {f.EPSCAGR:P0} = OK (+2p)");
                    }
                }

                if (f.FcfCAGR.HasValue && f.FcfCAGR > 0)
                {
                    score += 2;
                    scoreBreakdown.Add($"FCF CAGR positiv (+2p)");
                }
            }
            else
            {
                scoreBreakdown.Add($"CAGR ignoreras för {sector} (lumpy revenue)");
            }

            // ------------------------------
            // 3. TRENDS (max 10p)
            // ------------------------------
            if (f.Trend.RevenueGrowing) { score += 3; scoreBreakdown.Add("Omsättning växer (+3p)"); }
            if (f.Trend.EBITGrowing) { score += 3; scoreBreakdown.Add("EBIT växer (+3p)"); }
            if (f.Trend.FCFGrowing) { score += 2; scoreBreakdown.Add("FCF växer (+2p)"); }
            if (f.Trend.MarginImproving) { score += 2; scoreBreakdown.Add("Marginaler förbättras (+2p)"); }

            // ------------------------------
            // 4. DEBT (max 8p)
            // ------------------------------
            if (!thresholds.HighDebtNormal && f.DebtToEquity.HasValue)
            {
                if (f.DebtToEquity < thresholds.Debt_Low)
                {
                    score += 4;
                    scoreBreakdown.Add($"Skuldsättning {f.DebtToEquity:0.0}x = Låg (+4p)");
                }
                else if (f.DebtToEquity < thresholds.Debt_Acceptable)
                {
                    score += 2;
                    scoreBreakdown.Add($"Skuldsättning {f.DebtToEquity:0.0}x = OK (+2p)");
                }
                else if (f.DebtToEquity > thresholds.Debt_High)
                {
                    score -= 4;
                    scoreBreakdown.Add($"Skuldsättning {f.DebtToEquity:0.0}x = HÖG (-4p)");
                }
            }

            // EquityRatio stored as ratio (0.45 = 45%), thresholds in percent (45 = 45%)
            // Convert ratio to percent for comparison
            if (f.EquityRatio.HasValue)
            {
                decimal equityPercent = f.EquityRatio.Value * 100m;
                if (equityPercent > thresholds.Equity_Strong)
                {
                    score += 2;
                    scoreBreakdown.Add($"Soliditet {equityPercent:0}% = Stark (+2p)");
                }
                else if (equityPercent < thresholds.Equity_Weak)
                {
                    score -= 2;
                    scoreBreakdown.Add($"Soliditet {equityPercent:0}% = Svag (-2p)");
                }
            }


            if (f.NetDebtEBITDA.HasValue)
            {
                if (f.NetDebtEBITDA < 1)
                {
                    score += 2;
                    scoreBreakdown.Add($"Nettoskuld/EBITDA {f.NetDebtEBITDA:0.0}x = Låg (+2p)");
                }
                else if (f.NetDebtEBITDA > 4)
                {
                    score -= 3;
                    scoreBreakdown.Add($"Nettoskuld/EBITDA {f.NetDebtEBITDA:0.0}x = HÖG (-3p)");
                }
            }

            // ------------------------------
            // 5. VALUATION (sector-adjusted!)
            // ------------------------------
            if (!thresholds.IgnorePE && f.PE.HasValue && f.PE > 0)
            {
                if (f.PE > thresholds.PE_VeryExpensive)
                {
                    score -= 4;
                    scoreBreakdown.Add($"P/E {f.PE:0} > {thresholds.PE_VeryExpensive} = Mycket dyr (-4p)");
                }
                else if (f.PE > thresholds.PE_Expensive)
                {
                    score -= 2;
                    scoreBreakdown.Add($"P/E {f.PE:0} > {thresholds.PE_Expensive} = Dyr (-2p)");
                }
                else if (f.PE < thresholds.PE_Cheap)
                {
                    score += 2;
                    scoreBreakdown.Add($"P/E {f.PE:0} < {thresholds.PE_Cheap} = Billig (+2p)");
                }
            }
            else if (thresholds.IgnorePE)
            {
                scoreBreakdown.Add($"P/E ignoreras för {sector}");
            }

            // EV/EBIT (universally applicable)
            if (f.EVTEBIT.HasValue && f.EVTEBIT > 0)
            {
                if (f.EVTEBIT < 10)
                {
                    score += 2;
                    scoreBreakdown.Add($"EV/EBIT {f.EVTEBIT:0} = Billig (+2p)");
                }
                else if (f.EVTEBIT > 25)
                {
                    score -= 2;
                    scoreBreakdown.Add($"EV/EBIT {f.EVTEBIT:0} = Dyr (-2p)");
                }
            }

            // ------------------------------
            // 6. DIVIDEND (bonus max 2p)
            // DividendYield stored as ratio (0.035 = 3.5%)
            // ------------------------------
            if (f.DividendYield.HasValue && f.DividendYield >= 0.02m && f.DividendYield <= 0.08m)
            {
                score += 2;
                scoreBreakdown.Add($"Direktavkastning {f.DividendYield.Value * 100:0.0}% (+2p)");
            }
            else if (f.DividendYield.HasValue && f.DividendYield > 0.20m)
            {
                // Outlier: >20% yield is extreme and likely data error
                scoreBreakdown.Add($"Direktavkastning {f.DividendYield.Value * 100:0.0}% = EXTREM (ignoreras)");
            }

            // Final result
            int finalScore = Math.Max(0, Math.Min(50, score));
            scoreBreakdown.Add($"--- TOTALT: {finalScore}/50 (Sektor: {sector}) ---");

            return finalScore;
        }

        // =======================================================================
        // CONVENIENCE METHOD: Calculate with automatic sector detection
        // =======================================================================
        public static int CalculateWithAutoSector(FundamentalModel f, int? sectorId, BorsdataReportResponse? reports, out SectorType detectedSector, out List<string> breakdown)
        {
            // Pass FundamentalModel for biotech detection
            detectedSector = DetectSector(sectorId, reports, f);
            return CalculateSectorAdjustedFAScore(f, detectedSector, out _, out breakdown);
        }
    }
}
