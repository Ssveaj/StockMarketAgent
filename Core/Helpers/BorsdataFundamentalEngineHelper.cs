using Core.Models;
using Core.Models.ResponseModel;

namespace Core.Helpers
{
    /// <summary>
    /// Fundamental analysis engine.
    /// - KPI (quick data)
    /// - Margins, ROIC, CAGR, trends, risk-company detection
    ///
    ///
    /// UNIT CONVENTION:
    /// - Conversion to percent happens ONLY at display
    /// </summary>
    public static class BorsdataFundamentalEngineHelper
    {
        // =======================================================================
        // KPI NORMALIZATION: Converts to RATIO (0.15 = 15%)
        // 
        // RETURNS: (value, isUnitAmbiguous, isOutOfRange)
        // 
        // KPI-SPECIFIC HANDLING (Audit v2.1):
        // 
        // EquityRatio (39), DividendPayout (20):
        //   - Naturally 0-1 as ratio (0-100%)
        //   - OUT OF RANGE: <0 or >1.5 (as ratio) = flag
        // 
        // ROIC (37), ROE (33), ROA (34):
        //   - Typically 5-30%, but can be negative or >100%
        //   - UNIT AMBIGUITY ZONE: 1.0 < x <= 2.0 (150% or 1.5%?)
        // 
        // DividendYield (1):
        //   - >=0.15 treated as percent
        // 
        //   EquityRatio 0.45 → 0.45, ambig=false, oor=false ✓
        //   EquityRatio 0.85 → 0.85, ambig=false, oor=false ✓
        //   EquityRatio 1.10 → 1.10, ambig=false, oor=false ✓ (>100% OK)
        //   EquityRatio 45.0 → 0.45, ambig=false, oor=false ✓
        //   ROIC 0.25 → 0.25, ambig=false, oor=false ✓
        //   ROIC 1.5 → null, ambig=TRUE, oor=false ✓
        //   ROIC 25.0 → 0.25, ambig=false, oor=false ✓
        //   ROIC 350.0 → 3.50, ambig=false, oor=TRUE ✓ (350% suspect)
        // =======================================================================
        private static (decimal? value, bool isUnitAmbiguous, bool isOutOfRange) NormalizeToRatioWithFlags(int kpiId, decimal? value)
        {
            if (!value.HasValue) 
            {
                return (null, false, false);
            } 
            decimal rawValue = value.Value;
            
            return kpiId switch
            {
                // ---------------------------------------------------------------
                // EquityRatio (39): Naturally 0-1, NO unit ambiguity
                // 0..1.5 = ratio, >1.5 = percent (convert)
                // Out of range: negative or >1.5 as ratio
                // ---------------------------------------------------------------
                39 => rawValue switch
                {
                    < 0 => (rawValue, false, true),               // Negative = out of range
                    <= 1.5m => (rawValue, false, false),          // Normal ratio (0-150%)
                    <= 150m => (rawValue / 100m, false, false),   // Percent (2-150 → 0.02-1.5)
                    _ => (rawValue / 100m, false, true)           // >150% = out of range
                },
                
                // ---------------------------------------------------------------
                // DividendPayout (20): Naturally 0-1, NO unit ambiguity
                // ---------------------------------------------------------------
                20 => rawValue switch
                {
                    < 0 => (rawValue, false, true),               // Negative = out of range
                    <= 1.5m => (rawValue, false, false),          // Normal ratio
                    <= 150m => (rawValue / 100m, false, false),   // Percent
                    _ => (rawValue / 100m, false, true)           // >150% = out of range
                },
                
                // ---------------------------------------------------------------
                // ROIC (37), ROE (33), ROA (34): 
                // UNIT AMBIGUITY ZONE: 1.0 < x <= 2.0
                // <=1.0 = ratio, >2.0 = procent
                // Out of range: |ratio| > 2.0 (>200%)
                // ---------------------------------------------------------------
                37 or 33 or 34 => rawValue switch
                {
                    > 200m => (rawValue / 100m, false, true),       // >200% = out of range (even after conversion)
                    > 2.0m => (rawValue / 100m, false, rawValue > 200m),   // Percent, check OOR
                    > 1.0m and <= 2.0m => (null, true, false), // UNIT AMBIGUOUS
                    < -1.0m => (rawValue, false, true),             // <-100% = out of range
                    _ => (rawValue, false, false)                    // Normal ratio
                },

                // ---------------------------------------------------------------
                // DividendYield (1): Typically 0-10%
                // <0.15 = ratio (0-15%)
                // >=0.15 = percent (convert: 3.5 → 0.035)
                // Out of range: >20% yield
                // ---------------------------------------------------------------

                1 => rawValue switch
                {
                    < 0m => (rawValue, false, true),              // Negative = out of range
                    <= 0.20m => (rawValue, false, false),         // Ratio up to 20% OK
                    <= 20m => (rawValue / 100m, false, false),    // Percent 0.21–20 → ratio
                    _ => (rawValue / 100m, false, true)           // >20% yield = out of range
                },


                _ => (rawValue, false, false)
            };
        }
        
        // =======================================================================
        //  MAIN BUILD METHOD
        // =======================================================================
        public static FundamentalModel Build(BorsdataReportResponse reports, BorsdataKpiResponse kpis, string ticker)
        {
            var model = new FundamentalModel
            {
                Name = ticker
            };
 
            var kpiValues = kpis.Kpis.SelectMany(x => x.Values).Where(v => v.Y.HasValue).ToList();
            int? latestYear = kpiValues.Count > 0 ? kpiValues.Max(v => v.Y!.Value) : null;

            if (latestYear.HasValue)
            {
                bool anyUnitAmbiguous = false;
                bool anyOutOfRange = false;
                
                foreach (var k in kpis.Kpis)
                {
                    foreach (var v in k.Values)
                    {
                        if (!v.Y.HasValue || !v.V.HasValue || v.Y.Value != latestYear.Value)
                        {
                            continue;
                        }

                        switch (k.KpiId)
                        {
                            case 2: model.PE = v.V.Value; break;
                            case 3: model.PS = v.V.Value; break;
                            case 4: model.PB = v.V.Value; break;
                            case 10: model.EVTEBIT = v.V.Value; break;
                            case 11: model.EVTEBITDA = v.V.Value; break;
                            case 19: model.PEG = v.V.Value; break;
                            
                            // Percent KPIs - normalized with full flag handling
                            case 1:
                                var (divYield, divYieldAmb, divYieldOor) = NormalizeToRatioWithFlags(1, v.V.Value);
                                model.DividendYield = divYield;
                                anyUnitAmbiguous |= divYieldAmb;
                                anyOutOfRange |= divYieldOor;
                                break;
                            case 20:
                                var (divPayout, divPayoutAmb, divPayoutOor) = NormalizeToRatioWithFlags(20, v.V.Value);
                                model.DividendPayout = divPayout;
                                anyUnitAmbiguous |= divPayoutAmb;
                                anyOutOfRange |= divPayoutOor;
                                break;
                            case 33:
                                var (roe, roeAmb, roeOor) = NormalizeToRatioWithFlags(33, v.V.Value);
                                model.ROE = roe;
                                anyUnitAmbiguous |= roeAmb;
                                anyOutOfRange |= roeOor;
                                break;
                            case 34:
                                var (roa, roaAmb, roaOor) = NormalizeToRatioWithFlags(34, v.V.Value);
                                model.ROA = roa;
                                anyUnitAmbiguous |= roaAmb;
                                anyOutOfRange |= roaOor;
                                break;
                            case 37:
                                var (roicKpi, roicKpiAmb, roicKpiOor) = NormalizeToRatioWithFlags(37, v.V.Value);
                                model.ROICFromKpi = roicKpi;
                                anyUnitAmbiguous |= roicKpiAmb;
                                anyOutOfRange |= roicKpiOor;
                                break;
                            case 39:
                                var (eqRatio, eqRatioAmb, eqRatioOor) = NormalizeToRatioWithFlags(39, v.V.Value);
                                model.EquityRatio = eqRatio;
                                anyUnitAmbiguous |= eqRatioAmb;
                                anyOutOfRange |= eqRatioOor;
                                break;
                            
                            // Financial strength (ratio/multiples, no normalization)
                            case 40: model.DebtToEquity = v.V.Value; break;
                            case 42: model.NetDebtEBITDA = v.V.Value; break;
                            case 44: model.CurrentRatio = v.V.Value; break;
                        }
                    }
                }
                
                model.KpiUnitAmbiguous = anyUnitAmbiguous;
                model.KpiOutOfRange = anyOutOfRange;
            } // end if (latestYear.HasValue)

            var yearReports = reports.ReportsYear.Where(r => r.Year.HasValue).OrderBy(r => r.Year).ToList();
            var r12 = reports.ReportsR12.OrderByDescending(r => r.Year).FirstOrDefault();

            if (r12 is not null)
            {
                model.RevenueTTM = r12.Revenues;
                model.EBITTTM = r12.Operating_Income;
                model.FCF = r12.Free_Cash_Flow;

                // Margins (stored as decimal, e.g. 0.15 = 15%)
                if (r12.Operating_Income is decimal op && r12.Revenues is decimal rev && rev > 0)
                {
                    model.OperatingMargin = op / rev;
                }

                if (r12.Profit_To_Equity_Holders is decimal net && r12.Revenues is decimal r2 && r2 > 0)
                {
                    model.NetMargin = net / r2;
                }

                // ROIC
                if (!IsInvestmentCompany(reports))
                {
                    var investedCap = CalculateInvestedCapital(r12);

                    if (investedCap.HasValue && investedCap.Value > 0 && r12.Operating_Income.HasValue)
                    {
                        var (taxRate, usedFallback, fallbackReason) = EstimateTaxRateWithFlag(r12);
                        model.TaxEstimationUsedFallback = usedFallback;
                        model.TaxFallbackReason = fallbackReason;
                        
                        var nopat = r12.Operating_Income.Value * (1m - taxRate);
                        var roic = nopat / investedCap.Value;
                        
                        if (roic >= -1m && roic <= 2m)
                        {
                            model.ROIC = roic;
                        }
                    }
                }
                else
                {
                    model.ROIC = null;
                }
            }

            model.RevenueCagrQuality = CalcCagrWithQuality(yearReports, r => r.Revenues);
            model.RevenueCAGR = model.RevenueCagrQuality?.Value;
            
            model.EpsCagrQuality = CalcCagrWithQuality(yearReports, r => r.Earnings_Per_Share);
            model.EPSCAGR = model.EpsCagrQuality?.Value;
            
            model.FcfCagrQuality = CalcCagrWithQuality(yearReports, r => r.Free_Cash_Flow);
            model.FcfCAGR = model.FcfCagrQuality?.Value;
            
            model.NegativeFcfTransition = DetectNegativeTransition(yearReports, r => r.Free_Cash_Flow);

            var quarterReports = reports.ReportsQuarter.Where(r => r.Year.HasValue && r.Revenues.HasValue).OrderBy(r => r.Year).ThenBy(r => r.Period).ToList();
            if (quarterReports.Count >= 4)
            {
                var (isLumpy, volatility) = DetectLumpyRevenue(quarterReports);
                model.LumpyRevenue = isLumpy;
                model.RevenueVolatility = volatility;
            }
            else if (yearReports.Count >= 3)
            {
                var (isLumpy, volatility) = DetectLumpyRevenueFromYearly(yearReports);
                model.LumpyRevenue = isLumpy;
                model.RevenueVolatility = volatility;
            }

            if (model.EBITTTM.HasValue && model.FCF.HasValue && model.EBITTTM > 0)
            {
                decimal fcfToEbitRatio = model.FCF.Value / model.EBITTTM.Value;
                model.EarningsQualityWarning = fcfToEbitRatio < 0.5m;
            }

            model.Trend.RevenueGrowing = IsGrowing(yearReports, r => r.Revenues);
            model.Trend.EBITGrowing = IsGrowing(yearReports, r => r.Operating_Income);
            model.Trend.FCFGrowing = IsGrowing(yearReports, r => r.Free_Cash_Flow);
            model.Trend.MarginImproving = IsGrowing(yearReports, r =>
            {
                if (!r.Operating_Income.HasValue || !r.Revenues.HasValue || r.Revenues.Value == 0)
                {
                    return null;
                }

                return r.Operating_Income.Value / r.Revenues.Value;
            });

            model.FAScore = CalculateFAScore(model);
            model.FASignal = GetFASignal(model.FAScore);

            return model;
        }

        private static (bool isLumpy, decimal? volatility) DetectLumpyRevenue(List<Report> quarterReports)
        {
            var revenues = quarterReports.Where(r => r.Revenues.HasValue && r.Revenues.Value != 0).Select(r => r.Revenues!.Value).ToList();
            if (revenues.Count < 4) 
            {
                return (false, null);
            } 
            
            decimal avg = revenues.Average();
            if (avg <= 0) 
            {
                return (false, null);
            } 
            
            // Coefficient of variation = StdDev / Mean
            decimal stdDev = (decimal)Math.Sqrt((double)revenues
                .Average(v => (v - avg) * (v - avg)));
            
            decimal cv = stdDev / Math.Abs(avg);
            
            // CV > 1.5 (150% variation) = lumpy revenue
            bool isLumpy = cv > 1.5m;
            
            return (isLumpy, cv);
        }
        private static (bool isLumpy, decimal? volatility) DetectLumpyRevenueFromYearly(List<Report> yearReports)
        {
            var revenues = yearReports.Where(r => r.Revenues.HasValue && r.Revenues.Value > 0).Select(r => r.Revenues!.Value).ToList();

            if (revenues.Count < 3) 
            {
                return (false, null);
            } 
            
            decimal avg = revenues.Average();
            if (avg <= 0) 
            {
                return (false, null);
            }
           
            
            decimal stdDev = (decimal)Math.Sqrt((double)revenues
                .Average(v => (v - avg) * (v - avg)));
            
            decimal cv = stdDev / Math.Abs(avg);
            
            bool isLumpy = cv > 1.0m;
            
            return (isLumpy, cv);
        }  
        private static bool DetectNegativeTransition(List<Report> reports, Func<Report, decimal?> selector)
        {
            var values = reports.Where(r => r.Year.HasValue && selector(r).HasValue).OrderBy(r => r.Year).Select(r => selector(r)!.Value).ToList();
            if (values.Count < 2) 
            {
                return false;
            }
            
            return values.First() > 0 && values.Last() < 0;
        }
        private static bool IsGrowing(List<Report> reports, Func<Report, decimal?> selector)
        {
            var values = reports.Select(selector).Where(v => v.HasValue && v.Value != 0).Select(v => v.Value).ToList();

            if (values.Count < 2)
            {
                return false;
            }
                

            int improvingYears = values.Zip(values.Skip(1), (prev, next) => next > prev).Count(x => x);
            return improvingYears >= Math.Floor(values.Count * 0.6);
        }

        // =======================================================================
        // CAGR (stabil & microcap-safe)
        // =======================================================================
        private static decimal? CalcCagr(List<(int year, decimal value)> yearValuePairs)
        {
            var clean = yearValuePairs.Where(p => p.value > 0).OrderBy(p => p.year).ToList();
            if (clean.Count < 2)
            {
                return null;
            }
                
            int firstYear = clean.First().year;
            int lastYear = clean.Last().year;
            decimal firstValue = clean.First().value;
            decimal lastValue = clean.Last().value;

            int years = lastYear - firstYear;

            if (years <= 0 || firstValue <= 0 || lastValue <= 0)
            {
                return null;
            }

            double ratio = (double)(lastValue / firstValue);
            if (ratio <= 0 || double.IsNaN(ratio)) 
            {
                return null;
            } 

            double pow = Math.Pow(ratio, 1.0 / years);
            if (double.IsNaN(pow)) 
            {
                return null;
            } 

            double result = pow - 1.0;
            if (result > 5.0) 
            {
                result = 5.0;
            }
            if (result < -0.99) 
            {
                result = -0.99;
            }

            return (decimal)result;
        }

        private static CagrQuality CalcCagrWithQuality(List<Report> reports, Func<Report, decimal?> selector)
        {
            var yearValuePairs = reports.Where(r => r.Year.HasValue && selector(r).HasValue).Select(r => (year: r.Year!.Value, value: selector(r)!.Value)).Where(p => p.value > 0).OrderBy(p => p.year).ToList();
            if (yearValuePairs.Count < 2)
            {
                return new CagrQuality { Value = null, DataPoints = yearValuePairs.Count, YearSpan = 0 };
            }
               
            int firstYear = yearValuePairs.First().year;
            int lastYear = yearValuePairs.Last().year;
            int yearSpan = lastYear - firstYear;
            decimal? cagr = CalcCagr(yearValuePairs);

            return new CagrQuality
            {
                Value = cagr,
                DataPoints = yearValuePairs.Count,
                YearSpan = yearSpan
            };
        }
        private static (decimal taxRate, bool usedFallback, string? reason) EstimateTaxRateWithFlag(Report report)
        {
            const decimal SWEDISH_CORPORATE_TAX = 0.22m;
            const decimal MIN_REASONABLE_TAX = 0.05m;  // 5%
            const decimal MAX_REASONABLE_TAX = 0.50m;  // 50%
            
            // Fallback 1: Data missing
            if (!report.Profit_Before_Tax.HasValue || !report.Profit_To_Equity_Holders.HasValue)
            {
                return (SWEDISH_CORPORATE_TAX, true, "Data missing");
            }
            
            if (report.Profit_Before_Tax.Value <= 0)
            {
                return (SWEDISH_CORPORATE_TAX, true, "Loss-making company");
            }
            
            decimal pbt = report.Profit_Before_Tax.Value;
            decimal netIncome = report.Profit_To_Equity_Holders.Value;
            decimal implicitTax = (pbt - netIncome) / pbt;
            
            if (implicitTax < MIN_REASONABLE_TAX || implicitTax > MAX_REASONABLE_TAX)
            {
                return (SWEDISH_CORPORATE_TAX, true, 
                    $"Implicit tax {implicitTax:P0} outside reasonable range");
            }
            
            return (implicitTax, false, null);
        }
        
        // =======================================================================
        // INVESTMENT COMPANY DETECTION
        // =======================================================================
        private static bool IsInvestmentCompany(BorsdataReportResponse reports)
        {
            return reports.ReportsYear.Any(r =>
                r.Financial_Assets.HasValue &&
                r.Total_Assets.HasValue &&
                r.Financial_Assets.Value > r.Total_Assets.Value * 0.5m &&
                r.Revenues.HasValue &&
                r.Revenues.Value < r.Total_Assets.Value * 0.02m
            );
        }
        private static decimal? CalculateInvestedCapital(Report report)
        {
            if (report.Total_Equity.HasValue && report.Net_Debt.HasValue)
            {
                return report.Total_Equity.Value + report.Net_Debt.Value;
            }

            // Alternative method: TotalAssets - Cash - Non-interest-bearing liabilities
            if (report.Total_Assets.HasValue && report.Cash_And_Equivalents.HasValue && report.Current_Liabilities.HasValue)
            {
                var investedCap = report.Total_Assets.Value - report.Cash_And_Equivalents.Value - report.Current_Liabilities.Value;
                return investedCap > 0 ? investedCap : null;
            }

            if (report.Total_Assets.HasValue && report.Cash_And_Equivalents.HasValue)
            {
                return report.Total_Assets.Value - report.Cash_And_Equivalents.Value;
            }

            return null;
        }


        public static int CalculateFAScore(FundamentalModel fundamentalModel)
        {
            int score = 0;
            int marginPoints = 0; // Track separately for lumpy revenue adjustment

            // ------------------------------
            // ------------------------------
            var roicRatio = fundamentalModel.ROICFromKpi ?? fundamentalModel.ROIC;
            if (roicRatio.HasValue && roicRatio.Value >= -1m && roicRatio.Value <= 2m)
            {
                if (roicRatio > 0.15m) marginPoints += 12;      // >15%
                else if (roicRatio > 0.10m) marginPoints += 8;  // >10%
                else if (roicRatio > 0.05m) marginPoints += 4;  // >5%
            }

            if (fundamentalModel.OperatingMargin.HasValue)
            {
                if (fundamentalModel.OperatingMargin > 0.15m) marginPoints += 4;      // >15%
                else if (fundamentalModel.OperatingMargin > 0.08m) marginPoints += 2; // >8%
            }

            if (fundamentalModel.NetMargin.HasValue)
            {
                if (fundamentalModel.NetMargin > 0.10m) marginPoints += 4;      // >10%
                else if (fundamentalModel.NetMargin > 0.05m) marginPoints += 2; // >5%
            }

            if (fundamentalModel.LumpyRevenue)
            {
                marginPoints = (int)(marginPoints * 0.5m);
            }
            
            score += marginPoints;

            if (fundamentalModel.RevenueCagrQuality?.Value.HasValue == true)
            {
                int revPoints = fundamentalModel.RevenueCagrQuality.Value > 0.10m ? 4 : (fundamentalModel.RevenueCagrQuality.Value > 0.05m ? 2 : 0);
                if (!fundamentalModel.RevenueCagrQuality.IsReliable) revPoints /= 2;
                score += revPoints;
            }

            if (fundamentalModel.EpsCagrQuality?.Value.HasValue == true)
            {
                int epsPoints = fundamentalModel.EpsCagrQuality.Value > 0.10m ? 4 : (fundamentalModel.EpsCagrQuality.Value > 0.05m ? 2 : 0);
                if (!fundamentalModel.EpsCagrQuality.IsReliable) epsPoints /= 2;
                score += epsPoints;
            }

            if (fundamentalModel.FcfCagrQuality?.Value.HasValue == true && fundamentalModel.FcfCagrQuality.Value > 0)
            {
                int fcfPoints = 2;
                if (!fundamentalModel.FcfCagrQuality.IsReliable) fcfPoints /= 2;
                score += fcfPoints;
            }

            bool skipPEBonus = fundamentalModel.LumpyRevenue;

            if (fundamentalModel.Trend.RevenueGrowing) score += 3;
            if (fundamentalModel.Trend.EBITGrowing) score += 3;
            if (fundamentalModel.Trend.FCFGrowing) score += 2;
            if (fundamentalModel.Trend.MarginImproving) score += 2;

            if (fundamentalModel.DebtToEquity.HasValue)
            {
                if (fundamentalModel.DebtToEquity < 0.5m) score += 4;       // Low debt
                else if (fundamentalModel.DebtToEquity < 1.0m) score += 2;  // Reasonable debt
                else if (fundamentalModel.DebtToEquity > 2.0m) score -= 4;  // High debt = deduction
            }

            // EquityRatio is now stored as ratio (0.40 = 40%)
            if (fundamentalModel.EquityRatio.HasValue)
            {
                if (fundamentalModel.EquityRatio > 0.40m) score += 2;          // Strong equity ratio (>40%)
                else if (fundamentalModel.EquityRatio > 0.20m) { }              // Neutral (20-40%)
                else if (fundamentalModel.EquityRatio > 0.10m) score -= 2;     // Weak equity ratio (10-20%)
                else score -= 4;                                  // CRITICALLY weak (<10%) - NEW
            }
            
            if (fundamentalModel.NetDebtEBITDA.HasValue)
            {
                if (fundamentalModel.NetDebtEBITDA < 1) score += 2;      // Very low debt
                else if (fundamentalModel.NetDebtEBITDA > 4) score -= 3; // Dangerously high debt
            }

            if (fundamentalModel.PE.HasValue && fundamentalModel.PE > 0)
            {
                if (fundamentalModel.PE > 50) score -= 4;      // Overvalued
                else if (fundamentalModel.PE > 30) score -= 2; // Expensive
                else if (fundamentalModel.PE < 15 && !skipPEBonus) score += 2; // Attractive (not for lumpy)
            }

            if (fundamentalModel.PB.HasValue && fundamentalModel.PB > 10)
                score -= 2; // High P/B = warning
            
            if (fundamentalModel.EVTEBIT.HasValue && fundamentalModel.EVTEBIT > 0)
            {
                if (fundamentalModel.EVTEBIT < 10 && !skipPEBonus) score += 2;     // Cheap (not for lumpy)
                else if (fundamentalModel.EVTEBIT > 25) score -= 2;                 // Expensive
            }

            // PEG adjustment: growth-adjusted P/E
            // PEG < 1 = undervalued relative to growth
            // PEG > 3 = overvalued even accounting for growth
            if (fundamentalModel.PEG.HasValue && fundamentalModel.PEG > 0 && !skipPEBonus)
            {
                if (fundamentalModel.PEG < 1.0m) score += 2;       // Undervalued vs growth
                else if (fundamentalModel.PEG > 3.0m) score -= 1;  // Overvalued despite growth
            }

            if (fundamentalModel.DividendYield.HasValue && fundamentalModel.DividendYield > 0.02m && fundamentalModel.DividendYield < 0.08m)
                score += 2; // Reasonable dividend yield (2-8%)

            if (fundamentalModel.EarningsQualityWarning)
                score -= 3;

            return Math.Max(0, Math.Min(50, score)); // Clamp 0-50
        }

        public static string GetFASignal(int score)
        {
            if (score >= 35) return "KÖP – Stark kvalitet";
            if (score >= 22) return "NEUTRAL – Okej kvalitet";
            if (score >= 10) return "SVAG – Avvakta";
            return "UNDVIK – Hög risk";
        }
        
        // =======================================================================
        // ROIC DISPLAY HELPER
        // =======================================================================
        public static (string display, bool isExtreme, string? warning) FormatRoicForDisplay(FundamentalModel fundamentalModel)
        {
            var roicRatio = fundamentalModel.ROICFromKpi ?? fundamentalModel.ROIC;
            
            if (!roicRatio.HasValue)
                return ("-", false, null);
            
            var roicPercent = roicRatio.Value * 100m;
            
            if (roicRatio.Value < -1m || roicRatio.Value > 2m)
            {
                return ($"{roicPercent:0.0}% ⚠", true, 
                    $"Flaggat som extremt ({roicPercent:0.0}%).\n" +
                    "Möjliga orsaker:\n" +
                    "• Invested capital nära 0 (biotech/early stage)\n" +
                    "• Negativ kapitalbas\n" +
                    "• Datafel i API\n\n" +
                    "Exkluderas från FA Score.");
            }
            
            return ($"{roicPercent:0.0} %", false, null);
        }
    }
}
