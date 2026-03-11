using Core.Enums;
using Core.Models;

namespace Core.Helpers
{
    /// <summary>
    /// CENTRALIZED SIGNAL LOGIC
    /// This eliminates inconsistency between different parts of the application.
    /// 
    /// - Pullback-entry in bullish structure
    /// </summary>
    public static class SignalEngineHelper
    {
        // =======================================================================
        // SIGNAL THRESHOLDS (Centralized constants)
        // =======================================================================
        public const int FA_STRONG_THRESHOLD = 30;
        public const int FA_OK_THRESHOLD = 20;
        public const int FA_WEAK_THRESHOLD = 15;
        public const int FA_SIGNAL_THRESHOLD = 25;  // Minimum for buy signal

        // Conservative profile defaults
        public const int CONSERVATIVE_TA_STRONG_THRESHOLD = 65;
        public const decimal CONSERVATIVE_RR_BLOCK_THRESHOLD = 1.8m;
        public const decimal CONSERVATIVE_RR_RELEASE_THRESHOLD = 2.0m;
        public const decimal CONSERVATIVE_STRETCHED_DOWNGRADE_THRESHOLD = 10m;
        public const decimal CONSERVATIVE_STRETCHED_BLOCK_THRESHOLD = 16m;
        public const decimal CONSERVATIVE_STRETCHED_RELEASE_THRESHOLD = 14m;
        public const int CONSERVATIVE_REPORT_BLOCK_DAYS = 5;

        private const int CONSERVATIVE_RISK_LOW_ENTER = 38;
        private const int CONSERVATIVE_RISK_HIGH_ENTER = 63;
        public const int TA_OK_THRESHOLD = 45;
        public const int TA_WEAK_THRESHOLD = 30;

        // Momentum Override thresholds
        public const int MOMENTUM_OVERRIDE_TA_MIN = 85;
        public const decimal MOMENTUM_OVERRIDE_RSI_MIN = 70m;
        public const decimal MOMENTUM_OVERRIDE_RSI_MAX = 85m;
        public const decimal MOMENTUM_OVERRIDE_MOMENTUM_MIN = 0.03m;
        public const int MOMENTUM_OVERRIDE_FA_MIN = 15;
        public static SignalResultModel Calculate(FundamentalModel f, TechnicalIndicatorsModel t, DateTime? nextReportDate = null, bool rrGateWasBlocked = false, bool stretchedGateWasBlocked = false, MarketRegime? marketRegime = null)
        {
            var result = new SignalResultModel
            {
                FAScore = f.FAScore,
                TAScore = t.TAScore,
                RiskScore = t.RiskScore
            };

            // =======================================================================
            // STEP 1: CLASSIFY FA & TA
            // =======================================================================
            int taStrongThreshold = CONSERVATIVE_TA_STRONG_THRESHOLD;

            bool faStrong = f.FAScore >= FA_STRONG_THRESHOLD;
            bool faOk = f.FAScore >= FA_OK_THRESHOLD;
            bool faWeak = f.FAScore < FA_WEAK_THRESHOLD;
            bool faMeetsSignalThreshold = f.FAScore >= FA_SIGNAL_THRESHOLD;

            bool taStrong = t.TAScore >= taStrongThreshold && t.Momentum14 > 0m;
            bool taOk = t.TAScore >= TA_OK_THRESHOLD;
            bool taWeak = t.TAScore < TA_WEAK_THRESHOLD;
            bool taMeetsSignalThreshold = t.TAScore >= taStrongThreshold;

            bool lowRisk = t.RiskScore < CONSERVATIVE_RISK_LOW_ENTER;
            bool highRisk = t.RiskScore >= CONSERVATIVE_RISK_HIGH_ENTER;
            bool mediumRisk = !lowRisk && !highRisk;

            bool bullishStructure =
                t.PriceAboveMA200 &&
                t.MA40AboveMA200 &&
                t.MA40TrendingUp;
            result.IsBullishStructure = bullishStructure;

            // RSI zones
            bool rsiOverbought = t.Rsi14 > 70m;
            bool rsiOversold = t.Rsi14 < 35m;
            bool rsiPullbackZone = t.Rsi14 >= 35m && t.Rsi14 < 40m;

            // =======================================================================
            // STEP 3: SWING RULES (REQUIREMENTS)
            // =======================================================================
            bool priceAboveMA200Required = t.PriceAboveMA200;  // REQUIREMENT
            decimal stretchedDowngradeThreshold = CONSERVATIVE_STRETCHED_DOWNGRADE_THRESHOLD;
            decimal stretchedHardBlockThreshold = CONSERVATIVE_STRETCHED_BLOCK_THRESHOLD;

            bool stretchedAboveMA40 = t.DistanceToMA40Percent > stretchedDowngradeThreshold;
            bool veryStretchedAboveMA40 = t.DistanceToMA40Percent > stretchedHardBlockThreshold;
            bool stretchedHardBlockActive = stretchedGateWasBlocked
                ? t.DistanceToMA40Percent > CONSERVATIVE_STRETCHED_RELEASE_THRESHOLD
                : t.DistanceToMA40Percent > CONSERVATIVE_STRETCHED_BLOCK_THRESHOLD;

            result.IsMomentumOverride = 
                t.TAScore >= MOMENTUM_OVERRIDE_TA_MIN &&
                t.PriceAboveMA40 &&
                t.PriceAboveMA200 &&
                t.MA40AboveMA200 &&
                t.MA40TrendingUp &&
                t.Rsi14 >= MOMENTUM_OVERRIDE_RSI_MIN && 
                t.Rsi14 <= MOMENTUM_OVERRIDE_RSI_MAX &&
                t.Momentum14 > MOMENTUM_OVERRIDE_MOMENTUM_MIN &&
                f.FAScore >= MOMENTUM_OVERRIDE_FA_MIN;

            // =======================================================================
            // STEP 5: RSI ENTRY WARNING (after Momentum Override)
            // =======================================================================
            bool taHasEntryWarning =
                (rsiOverbought && !result.IsMomentumOverride) ||
                // Below MA200 = always warning (SWING REQUIREMENT)
                !t.PriceAboveMA200 ||
                !t.PriceAboveMA40 ||
                (rsiOversold && !bullishStructure);

            // =======================================================================
            // STEP 6: STANDARD SIGNAL
            // =======================================================================
            result.IsStandardSignal = faMeetsSignalThreshold && taMeetsSignalThreshold && priceAboveMA200Required;
            result.HasSignal = result.IsStandardSignal || result.IsMomentumOverride;

            // =======================================================================
            // STEP 7: UI SIGNAL (CORRECT ORDER)
            // =======================================================================
            
            if (result.IsMomentumOverride)
            {
                if (veryStretchedAboveMA40)
                {
                    result.Signal = SignalType.BuyOnDip;
                    result.SignalText = "KÖP PÅ REKYL";
                    result.Reasoning = $"Momentum Override men stretched ({t.DistanceToMA40Percent:0.0}% över MA40) – vänta på pullback";
                }
                else
                {
                    result.Signal = SignalType.MomentumBuy;
                    result.SignalText = "MOMENTUM KÖP";
                    result.Reasoning = "Momentum Override aktiv – stark trend trots hög RSI";
                }
            }
            else if (faStrong && taStrong && lowRisk && !taHasEntryWarning && priceAboveMA200Required)
            {
                if (stretchedAboveMA40)
                {
                    result.Signal = SignalType.BuyOnDip;
                    result.SignalText = "KÖP PÅ REKYL";
                    result.Reasoning = $"Stark kvalitet men {t.DistanceToMA40Percent:0.0}% över MA40 – bättre entry vid pullback";
                }
                else
                {
                    result.Signal = SignalType.StrongBuy;
                    result.SignalText = "STARK KÖP";
                    result.Reasoning = "Utmärkt fundamental kvalitet + stark teknisk trend + låg risk";
                }
            }
            // 7c. PULLBACK-ENTRY i bullish struktur
            else if (faOk && taStrong && lowRisk && bullishStructure && rsiPullbackZone && priceAboveMA200Required)
            {
                result.Signal = SignalType.BuyOnDip;
                result.SignalText = "KÖP PÅ REKYL";
                result.Reasoning = "Bullish struktur + RSI i rekylzon (35-40) — pullback-entry";
            }
            else if (faOk && taStrong && lowRisk && taHasEntryWarning && priceAboveMA200Required)
            {
                result.Signal = SignalType.BuyOnDip;
                result.SignalText = "KÖP PÅ REKYL";
                result.Reasoning = "Stark trend men entry-varning (t.ex. överköpt) – bättre entry vid rekyl";
            }
            // 7e. BEVAKA - Negativ momentum (INVARIANT: HasSignal = false)
            else if (mediumRisk && t.Momentum14 < 0m && t.TAScore >= taStrongThreshold)
            {
                result.Signal = SignalType.Watch;
                result.SignalText = "BEVAKA";
                result.HasSignal = false;  // INVARIANT: Watch = ingen trade
                result.Reasoning = "Trendstruktur finns men momentum är negativt – invänta styrka";
            }
            else if (((faStrong && taOk) || (faOk && taStrong)) && !taHasEntryWarning && priceAboveMA200Required)
            {
                // Downgrade if stretched
                if (stretchedAboveMA40)
                {
                    result.Signal = SignalType.BuyOnDip;
                    result.SignalText = "KÖP PÅ REKYL";
                    result.Reasoning = $"Bra kvalitet men {t.DistanceToMA40Percent:0.0}% över MA40 – vänta på pullback";
                }
                else if (highRisk)
                {
                    result.Signal = SignalType.BuyWithRisk;
                    result.SignalText = "KÖP (med risk)";
                    result.Reasoning = "Bra grund men förhöjd risk – överväg mindre position";
                }
                else
                {
                    result.Signal = SignalType.Buy;
                    result.SignalText = "KÖP";
                    result.Reasoning = "Stark på minst en dimension med acceptabel risk";
                }
            }
            // 7g. BEVAKA - Potential finns (INVARIANT: HasSignal = false)
            else if ((faOk && taOk) && priceAboveMA200Required)
            {
                result.Signal = SignalType.Watch;
                result.SignalText = "BEVAKA";
                result.HasSignal = false;  // INVARIANT: Watch = ingen trade
                result.Reasoning = "Potential finns – vänta på bättre entry eller bekräftelse";
            }
            else if (faWeak && taWeak)
            {
                result.Signal = SignalType.Avoid;
                result.SignalText = "UNDVIK";
                result.Reasoning = "Svag på både fundamental och teknisk analys";
            }
            // 7i. AVVAKTA - FA svag (TA kan inte kompensera ensam)
            else if (faWeak)
            {
                result.Signal = SignalType.Hold;
                result.SignalText = "AVVAKTA";
                result.Reasoning = "Svag fundamental kvalitet – investera ej";
            }
            // 7j. AVVAKTA - TA svag eller under MA200 (SWING-KRAV)
            else if (taWeak || taHasEntryWarning || !priceAboveMA200Required)
            {
                result.Signal = SignalType.Hold;
                result.SignalText = "AVVAKTA";
                result.Reasoning = !priceAboveMA200Required 
                    ? "Pris under MA200 – KRAV för köp ej uppfyllt"
                    : "Svag teknisk bild – vänta på trendvändning";
            }
            // 7k. NEUTRAL - Fallback
            else
            {
                result.Signal = SignalType.Neutral;
                result.SignalText = "NEUTRAL";
                result.Reasoning = "Otillräckligt underlag för tydlig signal";
            }

            CalculateRiskReward(result, t);
            
            // =======================================================================
            //
            // Conservative:
            // =======================================================================
            if (stretchedHardBlockActive && result.HasSignal && IsBuySignal(result.Signal))
            {
                string originalSignal = result.SignalText;

                result.Signal = SignalType.Watch;
                result.SignalText = "BEVAKA";
                result.HasSignal = false;
                result.IsStandardSignal = false;
                result.Reasoning = $"⛔ Stretched hard-block ({t.DistanceToMA40Percent:0.0}% över MA40) — blockerade {originalSignal}.";
            }

            decimal rrBlockThreshold = CONSERVATIVE_RR_BLOCK_THRESHOLD;
            decimal rrReleaseThreshold = CONSERVATIVE_RR_RELEASE_THRESHOLD;

            if (result.RiskRewardRatio.HasValue &&
                result.HasSignal &&
                IsBuySignal(result.Signal))
            {
                decimal rr = result.RiskRewardRatio.Value;
                bool rrGateActive = rrGateWasBlocked ? rr < rrReleaseThreshold : rr < rrBlockThreshold;

                if (rrGateActive)
                {
                    string originalSignal = result.SignalText;
                    result.Signal = SignalType.Watch;
                    result.SignalText = "BEVAKA";
                    result.HasSignal = false;
                    result.IsStandardSignal = false;
                    result.Reasoning = $"⛔ R/R {rr:F1}:1 under gate ({rrBlockThreshold:0.0}/{rrReleaseThreshold:0.0}) — blockerade {originalSignal}.";
                }
            }

            // =======================================================================
            // STEP 8C: EVENT RISK GATE (Conservative)
            // =======================================================================
            if (nextReportDate.HasValue)
            {
                var reportWarning = ReportWarningHelper.AnalyzeReportRisk(nextReportDate);
                if (reportWarning.DaysUntilReport.HasValue &&
                    reportWarning.DaysUntilReport.Value >= 0 &&
                    reportWarning.DaysUntilReport.Value <= CONSERVATIVE_REPORT_BLOCK_DAYS &&
                    result.HasSignal &&
                    IsBuySignal(result.Signal))
                {
                    string originalSignal = result.SignalText;
                    result.Signal = SignalType.Watch;
                    result.SignalText = "BEVAKA";
                    result.HasSignal = false;
                    result.IsStandardSignal = false;
                    result.Reasoning = $"⛔ Rapport inom {CONSERVATIVE_REPORT_BLOCK_DAYS} dagar ({reportWarning.DaysUntilReport} dagar kvar) — blockerade {originalSignal}.";
                }
            }

            // =======================================================================
            // STEP 8D: MARKET REGIME GATE
            // Bear market downgrades buy signals, neutral downgrades StrongBuy
            // =======================================================================
            if (marketRegime.HasValue && result.HasSignal && IsBuySignal(result.Signal))
            {
                if (marketRegime == MarketRegime.Bear)
                {
                    // Bear market: all buy signals downgraded to Watch
                    string originalSignal = result.SignalText;
                    result.Signal = SignalType.Watch;
                    result.SignalText = "BEVAKA";
                    result.HasSignal = false;
                    result.IsStandardSignal = false;
                    result.Reasoning = $"\u26d4 Bear-marknad (index < MA200) \u2014 blockerade {originalSignal}. Avvakta trendv\u00e4ndning.";
                }
                else if (marketRegime == MarketRegime.Neutral && result.Signal == SignalType.StrongBuy)
                {
                    // Neutral market: downgrade StrongBuy to Buy
                    result.Signal = SignalType.Buy;
                    result.SignalText = "KÖP";
                    result.Reasoning += " (nedgraderad: neutral marknadsregim)";
                }
            }

            // =======================================================================
            // STEP 9: VOLUME MODIFICATION
            // =======================================================================
            ApplyVolumeModifiers(result, t);

            result.SignalTypeText = result.IsMomentumOverride ? "Momentum Override" 
                                  : result.IsStandardSignal ? "Standard" 
                                  : "Ingen";

            return result;
        }
        private static void ApplyVolumeModifiers(SignalResultModel result, TechnicalIndicatorsModel t)
        {
            if (!t.VolumeDataAvailable) return;

            if (t.BreakoutVolume && (result.Signal == SignalType.Buy || result.Signal == SignalType.BuyWithRisk))
            {
                result.Signal = SignalType.StrongBuy;
                result.SignalText = "STARK KÖP";
                result.Reasoning += $" + Breakout-volym ({t.VolumeRatio:F1}x) bekräftar!";
            }

            // Distribution/Divergence = ADD WARNING (inte blocka)
            if (t.DistributionVolume)
            {
                result.Reasoning += " ⚠️ Distribution-volym upptäckt.";
            }

            if (t.OBVDivergence)
            {
                result.Reasoning += " ⚠️ OBV-divergence: volym visar säljtryck.";
            }

            if (t.LowVolumeWarning && result.HasSignal)
            {
                result.Reasoning += $" ⚠️ Låg volym ({t.VolumeRatio:F2}x).";
            }
        }

        /// <summary>
        /// </summary>
        private static void CalculateRiskReward(SignalResultModel result, TechnicalIndicatorsModel t)
        {
            if (t.MA40 <= 0 || t.CurrentPrice <= 0) return;

            decimal currentPrice = t.CurrentPrice;
            decimal maBasedStop = t.MA40 * 0.97m;  // 3% under MA40
            decimal atrBasedStop = t.ATR14 > 0 
                ? currentPrice - (t.ATR14 * 2.0m)   // 2× ATR under price
                : 0;
            
            result.SuggestedStop = Math.Max(maBasedStop, atrBasedStop);
            
            decimal atrTarget = 0m;
            if (t.ATR14 > 0)
            {
                atrTarget = currentPrice + (t.ATR14 * 3.0m);
            }
            
            // Fallback: percent-based target (only if ATR is missing)
            decimal percentTarget = currentPrice * 1.20m;  // +20%
            
            decimal targetPercent = 0m;
            if (atrTarget > 0)
            {
                result.SuggestedTarget = atrTarget;
                targetPercent = (atrTarget - currentPrice) / currentPrice;
                
                result.TargetOutsideNormalRange = targetPercent < 0.10m || targetPercent > 0.30m;
            }
            else
            {
                result.SuggestedTarget = percentTarget;
                result.TargetOutsideNormalRange = false;
            }

            decimal risk = currentPrice - result.SuggestedStop.Value;
            decimal reward = result.SuggestedTarget.Value - currentPrice;
            
            if (risk > 0)
            {
                result.RiskRewardRatio = reward / risk;
                
                if (result.RiskRewardRatio < 1.5m && result.HasSignal)
                {
                    result.Reasoning += $" ⚠️ Svag R/R ({result.RiskRewardRatio:F1}:1)";
                }
                
                if (result.TargetOutsideNormalRange && result.HasSignal)
                {
                    result.Reasoning += $" ⚠️ Target {targetPercent * 100:F0}% (ovanligt)";
                }
            }
        }

        /// <summary>
        /// </summary>
        public static int CalculateCombinedScore(int faScore, int taScore, int riskScore = 0)
        {
            // FA bidrar 40% (40/50 max)
            // TA bidrar 40% (40/100 max)
            // Risk (inverterad) bidrar 20%
            int baseScore = (int)((faScore / 50.0 * 40) + (taScore / 100.0 * 40));
            int riskPenalty = (int)(riskScore / 100.0 * 20);
            return Math.Clamp(baseScore + (20 - riskPenalty), 0, 100);
        }

        private static bool IsBuySignal(SignalType signal)
        {
            return signal == SignalType.StrongBuy
                || signal == SignalType.MomentumBuy
                || signal == SignalType.Buy
                || signal == SignalType.BuyWithRisk
                || signal == SignalType.BuyOnDip;
        }
    }
}
