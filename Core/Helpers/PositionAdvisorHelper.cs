using Core.Enums;
using Core.Models;

namespace Core.Helpers
{
    public static class PositionAdvisorHelper
    {
        private const decimal TRAILING_STOP_TIGHT = 0.08m;
        private const decimal TRAILING_STOP_NORMAL = 0.12m;
        private const decimal TRAILING_STOP_LOOSE = 0.15m;

        private const decimal PROFIT_TRIGGER_HIGH = 35m;
        private const decimal PROFIT_TRIGGER_MED = 20m;
        private const int WARNING_TRIGGER_HIGH = 50;
        private const int WARNING_TRIGGER_MED = 40;
        private const int WARNING_TRIGGER_LOW = 20;
        private const int BUY_MORE_MAX_WARNING_SCORE_HARD = 30;
        private const int BUY_MORE_MAX_WARNING_SCORE_SOFT = 20;
        private const int REPORT_BLOCK_DAYS_FOR_BUY_MORE = 5;

        public static PositionAnalysisModel Analyze(decimal buyPrice, int shares, decimal currentPrice, FundamentalModel fundamental, TechnicalIndicatorsModel technical, DateTime buyDate, IReadOnlyList<(DateTime Date, decimal Close, decimal High, decimal Low)> priceBars, int reductionStepsTaken = 0, int addOnStepsTaken = 0, DateTime? nextReportDate = null)
        {
            if (currentPrice <= 0)
                throw new ArgumentException("CurrentPrice måste vara > 0", nameof(currentPrice));
            if (buyPrice <= 0)
                throw new ArgumentException("BuyPrice måste vara > 0", nameof(buyPrice));
            if (priceBars == null || priceBars.Count == 0)
                throw new ArgumentException("priceBars saknas", nameof(priceBars));

            var bars = priceBars.OrderBy(b => b.Date).ToList();

            bool hasEnoughForMA200 = bars.Count >= 205;
            bool hasEnoughForMA40 = bars.Count >= 45;
            bool hasATR = technical.ATR14 > 0;
            bool hasVolumeSignals = technical.VolumeDataAvailable;
            
            bool ma200Uncertain = !hasEnoughForMA200;
            bool ma40Uncertain = !hasEnoughForMA40;
            bool isFullyUncertain = ma200Uncertain && ma40Uncertain && !hasATR;

            var computedMA200 = TryComputeMA(bars, 200);
            var computedMA40 = TryComputeMA(bars, 40);
            decimal lastClose = bars.Last().Close;
            
            bool priceAboveMA200FromBars = computedMA200.HasValue && lastClose > computedMA200.Value;
            bool priceAboveMA40FromBars = computedMA40.HasValue && lastClose > computedMA40.Value;
            
            bool? trendIntact = (computedMA40.HasValue && computedMA200.HasValue) 
                ? computedMA40.Value > computedMA200.Value 
                : null;

            var analysis = new PositionAnalysisModel
            {
                BuyPrice = buyPrice,
                Shares = shares,
                CurrentPrice = currentPrice,
                ReductionStepsTaken = reductionStepsTaken,

                FAScore = fundamental.FAScore,
                TAScore = technical.TAScore,
                RiskScore = technical.RiskScore,
                Stage = technical.Stage ?? "-",
                RSI = technical.Rsi14,
                Momentum = technical.Momentum14,
                
                PriceAboveMA40 = hasEnoughForMA40 ? priceAboveMA40FromBars : technical.PriceAboveMA40,
                PriceAboveMA200 = hasEnoughForMA200 ? priceAboveMA200FromBars : technical.PriceAboveMA200,
                MA40AboveMA200 = trendIntact ?? technical.MA40AboveMA200,
                DeathCross = technical.DeathCross,
                GoldenCross = technical.GoldenCross
            };

            var barsSinceBuy = bars.Where(b => b.Date >= buyDate).ToList();
            var highestSinceBuy = ComputeHighestPriceSinceBuy(bars, buyDate);
            int barCountSinceBuy = barsSinceBuy.Count;
            CalculateTrailingStop(analysis, highestSinceBuy, technical.RiskScore, barCountSinceBuy);

            // Collect warnings
            var warnings = CollectEarlyWarnings(analysis, technical);
            analysis.Warnings = warnings;

            bool ma200BreakConfirmed = false;
            if (hasEnoughForMA200)
            {
                int requiredCloses = (isFullyUncertain || warnings.TotalWarningScore >= 30) ? 3 : 2;
                ma200BreakConfirmed = IsMA200BreakConfirmed(bars, requiredCloses);
            }

            // Hard exit gate
            if (TryHardExitGate(analysis, warnings, ma200BreakConfirmed, ma200Uncertain))
            {
                CalculateSuggestedLevels(analysis, technical, computedMA40, computedMA200);
                ApplyUncertaintyClamp(analysis, isFullyUncertain);
                return analysis;
            }

            // Scale-out policy
            if (TryScaleOutPolicy(analysis, warnings, reductionStepsTaken, isFullyUncertain, trendIntact))
            {
                CollectSellReasons(analysis, technical, warnings);
                CalculateSuggestedLevels(analysis, technical, computedMA40, computedMA200);
                ApplyUncertaintyClamp(analysis, isFullyUncertain);
                return analysis;
            }

            // Standard analysis
            CollectSellReasons(analysis, technical, warnings);
            CollectHoldReasons(analysis, fundamental, technical);
            CollectBuyMoreReasons(analysis, fundamental, technical);
            DetermineStandardRecommendation(analysis, fundamental, technical, warnings, isFullyUncertain, addOnStepsTaken, nextReportDate);
            CalculateSuggestedLevels(analysis, technical, computedMA40, computedMA200);
            ApplyUncertaintyClamp(analysis, isFullyUncertain);

            return analysis;
        }

        private static decimal? TryComputeMA(List<(DateTime Date, decimal Close, decimal High, decimal Low)> bars, int period)
        {
            if (bars.Count < period) return null;
            var window = bars.TakeLast(period).Select(x => x.Close).Where(x => x > 0).ToList();
            if (window.Count < period) return null;
            return window.Average();
        }

        private static decimal? ComputeHighestPriceSinceBuy(List<(DateTime Date, decimal Close, decimal High, decimal Low)> bars, DateTime buyDate)
        {
            var slice = bars.Where(b => b.Date >= buyDate).ToList();
            if (slice.Count == 0) return null;

            decimal hiClose = slice.Max(b => b.Close);
            return hiClose > 0 ? hiClose : null;
        }

        private static bool IsMA200BreakConfirmed(List<(DateTime Date, decimal Close, decimal High, decimal Low)> bars, int requiredConsecutiveClosesBelow)
        {
            if (bars.Count < 200 + requiredConsecutiveClosesBelow) return false;

            for (int i = 0; i < requiredConsecutiveClosesBelow; i++)
            {
                int idx = bars.Count - 1 - i;
                int start = idx - 199;
                if (start < 0) return false;

                var window = bars.Skip(start).Take(200).Select(x => x.Close).ToList();
                decimal ma200 = window.Average();
                decimal close = bars[idx].Close;

                if (close <= 0 || ma200 <= 0) return false;
                if (close >= ma200) return false;
            }
            return true;
        }

        private static bool TryHardExitGate(PositionAnalysisModel a, EarlyWarningFlagsModel w, bool ma200BreakConfirmed, bool ma200Uncertain)
        {
            decimal pl = a.ProfitLossPercent;

            if (a.TrailingStopTriggered)
            {
                a.RecommendedAction = PositionAction.StrongSell;
                a.ActionReason = $"TRAILING STOP: {a.DrawdownFromHigh:F1}% från topp. P/L: {pl:+0.0;-0.0}%";
                a.ConfidenceScore = 95;
                a.HardExitTriggered = true;
                a.NextTrigger = null;
                a.SellReasons.Add($"?? Trailing stop triggad ({a.DrawdownFromHigh:F1}% drawdown)");
                return true;
            }

            if (a.DeathCross)
            {
                a.RecommendedAction = PositionAction.StrongSell;
                a.ActionReason = $"DEATH CROSS: MA40 < MA200. P/L: {pl:+0.0;-0.0}%";
                a.ConfidenceScore = 92;
                a.HardExitTriggered = true;
                a.NextTrigger = null;
                a.SellReasons.Add("?? Death Cross - MA40 under MA200");
                return true;
            }

            if (a.Stage?.Contains("Stage 4") == true)
            {
                a.RecommendedAction = PositionAction.StrongSell;
                a.ActionReason = $"STAGE 4 BEAR: Trend nedåt. P/L: {pl:+0.0;-0.0}%";
                a.ConfidenceScore = 90;
                a.HardExitTriggered = true;
                a.NextTrigger = null;
                a.SellReasons.Add("?? Stage 4 Bear Market");
                return true;
            }

            if (!a.PriceAboveMA200)
            {
                if (ma200Uncertain)
                {
                    a.SellReasons.Add("?? Under MA200 men data otillräcklig (< 200 bars) - kan ej bekräfta");
                    a.NextTrigger = "Invänta mer data eller Death Cross för säker exit.";
                    return false;
                }

                if (!ma200BreakConfirmed)
                {
                    a.SellReasons.Add("?? Under MA200 men ej bekräftat (avvakta 2-3 stängningar)");
                    a.NextTrigger = "Bekräftat brott under MA200 triggar exit.";
                    return false;
                }

                a.RecommendedAction = PositionAction.Sell;
                a.ActionReason = $"BEKRÄFTAT UNDER MA200: Långsiktig nedåttrend. P/L: {pl:+0.0;-0.0}%";
                a.ConfidenceScore = 88;
                a.HardExitTriggered = true;
                a.NextTrigger = null;
                a.SellReasons.Add("?? Bekräftat under MA200 - trendbrott");
                return true;
            }

            if (pl < -20m && w.TotalWarningScore >= 25)
            {
                a.RecommendedAction = PositionAction.Sell;
                a.ActionReason = $"FÖRLUST {pl:0.0}% + {w.TotalWarningScore} varningspoäng.";
                a.ConfidenceScore = 85;
                a.HardExitTriggered = true;
                a.NextTrigger = null;
                a.SellReasons.Add($"?? {pl:0.0}% förlust + multipla varningar");
                return true;
            }

            return false;
        }

        private static bool TryScaleOutPolicy(PositionAnalysisModel a, EarlyWarningFlagsModel w, int reductionStepsTaken, bool isFullyUncertain, bool? trendIntact)
        {
            decimal pl = a.ProfitLossPercent;
            int warningScore = w.TotalWarningScore;

            if (reductionStepsTaken >= 2)
            {
                a.NextTrigger = "Max reduktion nådd. Sälj resten vid Death Cross eller bekräftat MA200-brott.";
                return false;
            }

            if (isFullyUncertain)
            {
                if (warningScore >= 60 && pl >= 15m)
                {
                    a.RecommendedAction = PositionAction.ReducePosition;
                    a.RecommendedReducePercent = 25;
                    a.ActionReason = $"OSÄKER DATA men EXTREMA VARNINGAR ({warningScore}p) + vinst. Försiktig reduce.";
                    a.NextTrigger = "Bygg mer prisdata. Agera på Trailing Stop/Death Cross.";
                    a.ConfidenceScore = 55;
                    a.SellReasons.Add($"?? Reduce 25%: Extremvarningar trots osäker data");
                    return true;
                }
                
                if (pl < 25m)
                {
                    a.NextTrigger = "Data otillräcklig. Avvakta bekräftelse.";
                    return false;
                }
            }

            bool isSidewaysMarket = trendIntact == false;  // null räknas inte som sidledes
            decimal effectiveProfitTriggerMed = isSidewaysMarket ? PROFIT_TRIGGER_MED + 10m : PROFIT_TRIGGER_MED;
            int effectiveWarningTrigger = isSidewaysMarket ? WARNING_TRIGGER_MED : WARNING_TRIGGER_LOW;

            int reducePercent = 0;
            string reason = "";
            string nextTrigger = "";

            if (pl >= PROFIT_TRIGGER_HIGH)
            {
                if (warningScore >= 15)
                {
                    reducePercent = 50;
                    reason = $"VINST +{pl:0.0}% + varningar ({warningScore}p). Säkra halva.";
                    nextTrigger = "Sälj resten vid Death Cross eller MA200-brott.";
                }
                else
                {
                    reducePercent = 25;
                    reason = $"VINST +{pl:0.0}%. Ta delvinst.";
                    nextTrigger = $"Nästa reduce vid +50% eller varningar > {WARNING_TRIGGER_LOW}.";
                }
            }
            else if (pl >= effectiveProfitTriggerMed && warningScore >= effectiveWarningTrigger)
            {
                if (isSidewaysMarket && warningScore < WARNING_TRIGGER_HIGH)
                {
                    a.SellReasons.Add("?? Varningar men sidledes trend - avvaktar bekräftelse");
                    return false;
                }

                if (warningScore >= WARNING_TRIGGER_MED)
                {
                    reducePercent = 50;
                    reason = $"VINST +{pl:0.0}% + HÖG varning ({warningScore}p). Säkra halva.";
                    nextTrigger = "Sälj resten vid försämring.";
                }
                else
                {
                    reducePercent = 25;
                    reason = $"VINST +{pl:0.0}% + varningar ({warningScore}p). Ta delvinst.";
                    nextTrigger = $"Nästa reduce om varningar > {WARNING_TRIGGER_MED}.";
                }
            }
            else if (warningScore >= WARNING_TRIGGER_HIGH && pl >= 15m && trendIntact != false)
            {
                reducePercent = 50;
                reason = $"HÖGA VARNINGAR ({warningScore}p) + vinst + intakt trend. Minska.";
                nextTrigger = "Sälj resten vid Death Cross eller MA200-brott.";
            }
            else if (warningScore >= 30 && reductionStepsTaken == 1 && pl >= 15m)
            {
                reducePercent = 50;
                reason = $"VARNINGAR ({warningScore}p) + redan reducerat 1x. Minska mer.";
                nextTrigger = "Sälj resten vid kritisk signal.";
            }

            if (reducePercent > 0)
            {
                a.RecommendedAction = PositionAction.ReducePosition;
                a.RecommendedReducePercent = reducePercent;
                a.ActionReason = reason;
                a.NextTrigger = nextTrigger;
                a.ConfidenceScore = 70 + (warningScore / 5);
                a.SellReasons.Add($"?? Reduce {reducePercent}%: {reason}");
                return true;
            }

            return false;
        }

        private static void DetermineStandardRecommendation(PositionAnalysisModel a, FundamentalModel f, TechnicalIndicatorsModel t, EarlyWarningFlagsModel w, bool isFullyUncertain, int addOnStepsTaken, DateTime? nextReportDate)
        {
            int sellScore = a.SellReasons.Count * 12;
            int holdScore = a.HoldReasons.Count * 10;
            int buyScore = a.BuyMoreReasons.Count * 15;

            sellScore += w.TotalWarningScore;
            int faBonus = f.FAScore >= 30 ? 8 : (f.FAScore < 15 ? -8 : 0);

            if (isFullyUncertain)
            {
                a.RecommendedAction = PositionAction.Hold;
                a.ActionReason = $"DATA OTILLRÄCKLIG: Kan ej beräkna MA40/MA200. P/L: {a.ProfitLossPercent:+0.0;-0.0}%";
                a.ConfidenceScore = 40;
                a.NextTrigger = "Invänta mer prisdata. Agera endast på Trailing Stop.";
                return;
            }

            if (buyScore > sellScore && buyScore > holdScore && a.BuyMoreReasons.Count >= 2)
            {
                if (CanAddToPosition(a, t, w, addOnStepsTaken, nextReportDate, out var blockedReasons))
                {
                    bool strongBuy = buyScore >= 45 && f.FAScore >= 30 && t.TAScore >= 65;
                    a.RecommendedAction = strongBuy ? PositionAction.StrongBuy : PositionAction.AddOnDip;
                    a.ActionReason = string.Join(" | ", a.BuyMoreReasons.Take(2));
                    a.ConfidenceScore = Math.Clamp(45 + buyScore / 4 + faBonus, 35, 75);
                    a.NextTrigger = "Köp vid pullback till MA40.";
                }
                else
                {
                    a.RecommendedAction = PositionAction.Hold;
                    a.ActionReason = $"Köp-mer blockerad: {string.Join(" | ", blockedReasons.Take(2))}";
                    a.ConfidenceScore = Math.Clamp(48 + holdScore / 4 + faBonus - w.TotalWarningScore / 3, 35, 70);
                    a.NextTrigger = "Avvakta tills blockerande riskfaktorer har försvunnit.";
                }
                return;
            }


            // Default: HOLD
            a.RecommendedAction = PositionAction.Hold;
            a.ActionReason = a.HoldReasons.Count > 0
                ? string.Join(" | ", a.HoldReasons.Take(2))
                : $"Ingen tydlig signal. P/L: {a.ProfitLossPercent:+0.0;-0.0}%, TA: {t.TAScore}/100";

            a.ConfidenceScore = Math.Clamp(50 + holdScore / 4 + faBonus - w.TotalWarningScore / 3, 35, 70);

            if (w.TotalWarningScore >= 15)
                a.NextTrigger = $"Övervaka. Reduce om varningar > {WARNING_TRIGGER_LOW} + vinst.";
            else if (a.ProfitLossPercent > 15)
                a.NextTrigger = $"Ta vinst vid +{PROFIT_TRIGGER_HIGH}% eller försämring.";
            else
                a.NextTrigger = "Kontrollera om 1 vecka.";
        }

        private static void ApplyUncertaintyClamp(PositionAnalysisModel a, bool isFullyUncertain)
        {
            if (!isFullyUncertain) return;

            a.ConfidenceScore = Math.Min(a.ConfidenceScore, 50);

            if (!string.IsNullOrWhiteSpace(a.ActionReason) &&
                !a.ActionReason.StartsWith("DATA", StringComparison.OrdinalIgnoreCase) &&
                !a.ActionReason.StartsWith("OSÄKERT", StringComparison.OrdinalIgnoreCase))
            {
                a.ActionReason = "?? OSÄKER DATA: " + a.ActionReason;
            }
        }

        private static EarlyWarningFlagsModel CollectEarlyWarnings(PositionAnalysisModel a, TechnicalIndicatorsModel t)
        {
            var w = new EarlyWarningFlagsModel();

            if (!t.MA40TrendingUp && a.PriceAboveMA40)
                w.MA40Flattening = true;

            if (t.Momentum14 < 0 && a.PriceAboveMA40 && a.PriceAboveMA200)
                w.MomentumDiverging = true;

            if (t.Rsi14 < 45 && a.MA40AboveMA200)
                w.RSIWeakening = true;

            if (!a.PriceAboveMA40 && a.PriceAboveMA200)
                w.PriceBelowMA40 = true;

            if (t.DistributionVolume)
                w.DistributionDetected = true;

            if (t.OBVDivergence)
                w.OBVDiverging = true;

            if (t.Stage?.Contains("Stage 3") == true)
                w.StageThreeTop = true;

            if (t.MA40 > 0 && t.MA200 > 0)
            {
                decimal ratio = t.MA40 / t.MA200;
                if (ratio < 1.02m && ratio > 0.98m && !t.MA40TrendingUp)
                    w.DeathCrossImminent = true;
            }

            if (!a.PriceAboveMA200)
                w.PriceBelowMA200 = true;

            w.TotalWarningScore = CalculateWarningScore(w);
            return w;
        }

        private static int CalculateWarningScore(EarlyWarningFlagsModel w)
        {
            int score = 0;

            if (w.MA40Flattening) score += 5;
            if (w.MomentumDiverging) score += 5;
            if (w.RSIWeakening) score += 5;

            if (w.PriceBelowMA40) score += 15;
            if (w.DistributionDetected) score += 15;
            if (w.OBVDiverging) score += 10;
            if (w.StageThreeTop) score += 15;

            if (w.DeathCrossImminent) score += 25;
            if (w.PriceBelowMA200) score += 25;

            return score;
        }

        private static void CalculateTrailingStop(PositionAnalysisModel a, decimal? highestPrice, int riskScore, int barCountSinceBuy)
        {
            const int MIN_BARS_FOR_TRAILING = 10;
            
            decimal stopLevel = riskScore >= 60 ? TRAILING_STOP_TIGHT :
                               riskScore >= 30 ? TRAILING_STOP_NORMAL :
                               TRAILING_STOP_LOOSE;

            decimal effectiveHigh = highestPrice ?? a.BuyPrice;
            if (a.CurrentPrice > effectiveHigh)
                effectiveHigh = a.CurrentPrice;

            a.HighestPriceSinceBuy = effectiveHigh;

            if (barCountSinceBuy < MIN_BARS_FOR_TRAILING)
            {
                a.DrawdownFromHigh = 0;
                a.TrailingStopTriggered = false;
                a.SellReasons.Add($"?? Trailing stop ej aktiv (endast {barCountSinceBuy} bars sedan köp, kräver {MIN_BARS_FOR_TRAILING})");
                if (string.IsNullOrEmpty(a.NextTrigger))
                    a.NextTrigger = $"Trailing stop aktiveras när minst {MIN_BARS_FOR_TRAILING} bars finns efter köp.";
                return;
            }

            if (effectiveHigh > a.BuyPrice)
            {
                decimal drawdown = (effectiveHigh - a.CurrentPrice) / effectiveHigh;
                a.DrawdownFromHigh = drawdown * 100;
                a.TrailingStopTriggered = drawdown >= stopLevel;
            }
            else
            {
                a.DrawdownFromHigh = 0;
                a.TrailingStopTriggered = false;
            }
        }

        private static void CollectSellReasons(PositionAnalysisModel a, TechnicalIndicatorsModel t, EarlyWarningFlagsModel w)
        {
            if (w.DeathCrossImminent)
                a.SellReasons.Add("?? Death Cross nära - MA40 närmar sig MA200");

            if (t.Rsi14 > 80)
                a.SellReasons.Add("?? RSI > 80 - extremt överköpt");

            if (w.StageThreeTop)
                a.SellReasons.Add("?? Stage 3 Top - möjlig toppformation");

            if (w.DistributionDetected)
                a.SellReasons.Add("?? Distribution - hög volym vid nedgång");

            if (w.OBVDiverging)
                a.SellReasons.Add("?? OBV divergens - dolt säljtryck");

            if (!t.PriceAboveMA40 && !t.MA40TrendingUp)
                a.SellReasons.Add("?? Under MA40 + MA40 lutar ner");

            if (t.Momentum14 < -0.08m)
                a.SellReasons.Add($"?? Starkt negativt momentum ({t.Momentum14:P1})");
        }

        private static void CollectHoldReasons(PositionAnalysisModel a, FundamentalModel f, TechnicalIndicatorsModel t)
        {
            if (t.PriceAboveMA40 && t.PriceAboveMA200)
                a.HoldReasons.Add("? Pris över MA40 och MA200");

            if (t.MA40AboveMA200 && t.MA40TrendingUp)
                a.HoldReasons.Add("? MA40 > MA200 + lutar uppåt");

            if (t.Stage?.Contains("Stage 2") == true)
                a.HoldReasons.Add("? Stage 2 Bull - optimalt");

            if (t.Rsi14 >= 45 && t.Rsi14 <= 65)
                a.HoldReasons.Add($"? RSI optimal ({t.Rsi14:F0})");

            if (t.OBVTrendingUp && t.VolumeDataAvailable)
                a.HoldReasons.Add("? OBV trendar uppåt");

            if (f.FAScore >= 30)
                a.HoldReasons.Add($"? Stark FA ({f.FAScore}/50)");
        }

        private static void CollectBuyMoreReasons(PositionAnalysisModel a, FundamentalModel f, TechnicalIndicatorsModel t)
        {
            if (!(a.PriceAboveMA200 && a.MA40AboveMA200 && t.MA40TrendingUp))
                return;
            if (t.Momentum14 <= 0m)
                return;
            if (t.GoldenCross)
                a.BuyMoreReasons.Add("?? Golden Cross");

            bool healthyPullback =
                a.PriceAboveMA200 &&
                a.MA40AboveMA200 &&
                t.MA40TrendingUp &&
                !a.PriceAboveMA40 &&
                t.Rsi14 >= 35 && t.Rsi14 <= 50;

            if (healthyPullback)
                a.BuyMoreReasons.Add("?? Pullback till MA40-stöd");

            if (t.Rsi14 < 35 && a.PriceAboveMA200 && a.MA40AboveMA200)
                a.BuyMoreReasons.Add("?? RSI översåld i upptrend");

            if (t.BreakoutVolume && a.PriceAboveMA40 && t.TAScore >= 70)
                a.BuyMoreReasons.Add("?? Breakout med volym");

            if (f.FAScore >= 35 && t.TAScore >= 65)
                a.BuyMoreReasons.Add("?? Stark FA + TA");
        }

        private static bool CanAddToPosition(PositionAnalysisModel a, TechnicalIndicatorsModel t, EarlyWarningFlagsModel w, int addOnStepsTaken, DateTime? nextReportDate, out List<string> blockedReasons)
        {
            blockedReasons = new List<string>();

            bool trendQualified =
                a.PriceAboveMA200 &&
                a.MA40AboveMA200 &&
                t.MA40TrendingUp &&
                !a.DeathCross &&
                !(a.Stage?.Contains("Stage 4") == true);

            if (!trendQualified)
                blockedReasons.Add("trendkvalitet otillräcklig");

            if (t.Momentum14 <= 0m)
                blockedReasons.Add("momentum <= 0");

            if (addOnStepsTaken >= 1)
                blockedReasons.Add("max 1 köp-mer steg redan använt");

            if (nextReportDate.HasValue)
            {
                var reportWarning = ReportWarningHelper.AnalyzeReportRisk(nextReportDate);
                if (reportWarning.DaysUntilReport.HasValue &&
                    reportWarning.DaysUntilReport.Value >= 0 &&
                    reportWarning.DaysUntilReport.Value <= REPORT_BLOCK_DAYS_FOR_BUY_MORE)
                {
                    blockedReasons.Add($"rapport inom {REPORT_BLOCK_DAYS_FOR_BUY_MORE} dagar");
                }
            }

            if (w.TotalWarningScore >= BUY_MORE_MAX_WARNING_SCORE_HARD)
            {
                blockedReasons.Add($"varningsscore {w.TotalWarningScore} >= {BUY_MORE_MAX_WARNING_SCORE_HARD}");
            }
            else if (w.TotalWarningScore >= BUY_MORE_MAX_WARNING_SCORE_SOFT)
            {
                bool extraStrength = t.TAScore >= 70 && t.Momentum14 > 0.02m;
                if (!extraStrength)
                    blockedReasons.Add($"varningsscore {w.TotalWarningScore} kräver starkare TA/momentum");
            }

            if (w.PriceBelowMA200 || w.PriceBelowMA40)
                blockedReasons.Add("pris under MA-stöd");

            return blockedReasons.Count == 0;
        }
        private static void CalculateSuggestedLevels(PositionAnalysisModel a, TechnicalIndicatorsModel t, decimal? computedMA40, decimal? computedMA200)
        {
            decimal ma40Value = computedMA40 ?? t.MA40;
            decimal ma200Value = computedMA200 ?? t.MA200;
            
            decimal maBasedStop;
            if (a.PriceAboveMA40 && a.PriceAboveMA200 && ma40Value > 0)
                maBasedStop = ma40Value * 0.97m;
            else if (a.PriceAboveMA200 && ma200Value > 0)
                maBasedStop = ma200Value * 0.97m;
            else
                maBasedStop = a.CurrentPrice * 0.94m;

            decimal atrBasedStop = 0;
            if (t.ATR14 > 0)
            {
                decimal mult = a.RiskScore >= 60 ? 1.5m : a.RiskScore >= 30 ? 2.0m : 2.5m;
                atrBasedStop = a.CurrentPrice - (t.ATR14 * mult);
            }

            a.SuggestedStopLoss = atrBasedStop > 0 ? Math.Max(maBasedStop, atrBasedStop) : maBasedStop;
            a.ATRBasedStop = atrBasedStop > 0 ? atrBasedStop : null;

            decimal pl = a.ProfitLossPercent;
            // ATR-based take-profit levels, adapts to per-stock volatility
            if (t.ATR14 > 0 && a.BuyPrice > 0)
            {
                decimal atrMultLow = 5.0m;   // First target: 5× ATR
                decimal atrMultMed = 8.0m;   // Second target: 8× ATR
                decimal atrMultHigh = 12.0m; // Third target: 12× ATR

                decimal atrTarget = a.BuyPrice + (t.ATR14 * (pl < 10 ? atrMultLow : pl < 25 ? atrMultMed : atrMultHigh));
                // Fallback: minimum +20/35/50% as floor
                decimal percentFloor = a.BuyPrice * (pl < 10 ? 1.20m : pl < 25 ? 1.35m : 1.50m);
                a.SuggestedTakeProfit = Math.Max(atrTarget, percentFloor);
            }
            else
            {
                if (pl < 10)
                    a.SuggestedTakeProfit = a.BuyPrice * 1.20m;
                else if (pl < 25)
                    a.SuggestedTakeProfit = a.BuyPrice * 1.35m;
                else
                    a.SuggestedTakeProfit = a.BuyPrice * 1.50m;
            }

            if (a.MA40AboveMA200 && t.MA40TrendingUp && ma40Value > 0)
                a.SuggestedAddMorePrice = ma40Value * 1.01m;
        }

        public static (string indicator, string text, string color) FormatAction(PositionAction action)
        {
            return action switch
            {
                PositionAction.StrongSell => ("??", "SÄLJ OMEDELBART", "#D32F2F"),
                PositionAction.Sell => ("??", "SÄLJ", "#F57C00"),
                PositionAction.ReducePosition => ("??", "MINSKA POSITION", "#FF9800"),
                PositionAction.Hold => ("?", "BEHÅLL", "#757575"),
                PositionAction.AddOnDip => ("??", "KÖP MER VID DIP", "#4CAF50"),
                PositionAction.StrongBuy => ("??", "KÖP MER NU", "#1B5E20"),
                _ => ("?", "OKÄND", "#9E9E9E")
            };
        }

        public static PositionSizeRecommendationModel CalculatePositionSize(decimal portfolioValue, decimal currentPrice, decimal stopLoss, int riskScore, decimal maxRiskPerTradePercent = 2m)
        {
            if (portfolioValue <= 0 || currentPrice <= 0)
                return new PositionSizeRecommendationModel { Shares = 0, Reason = "Ogiltig input" };

            decimal riskPerShare = currentPrice - stopLoss;
            if (riskPerShare <= 0)
                return new PositionSizeRecommendationModel { Shares = 0, Reason = "Ogiltig stoploss" };

            decimal adjustedMaxRisk = riskScore >= 60
                ? maxRiskPerTradePercent * 0.5m
                : riskScore >= 30
                    ? maxRiskPerTradePercent * 0.75m
                    : maxRiskPerTradePercent;

            decimal maxRiskAmount = portfolioValue * (adjustedMaxRisk / 100m);
            int shares = (int)(maxRiskAmount / riskPerShare);

            if (shares <= 0)
                return new PositionSizeRecommendationModel { Shares = 0, Reason = "Risk för hög" };

            decimal totalCost = shares * currentPrice;
            decimal portfolioPercent = totalCost / portfolioValue * 100m;

            if (portfolioPercent > 25m)
            {
                shares = (int)(portfolioValue * 0.25m / currentPrice);
                totalCost = shares * currentPrice;
                portfolioPercent = totalCost / portfolioValue * 100m;
            }

            return new PositionSizeRecommendationModel
            {
                Shares = shares,
                TotalCost = totalCost,
                PortfolioPercent = portfolioPercent,
                RiskAmount = shares * riskPerShare,
                RiskPercent = adjustedMaxRisk,
                RiskPerShare = riskPerShare,
                StopLossUsed = stopLoss,
                Reason = $"{shares} aktier à {currentPrice:F2} = {totalCost:N0} SEK ({portfolioPercent:F1}%)"
            };
        }
    }
}

