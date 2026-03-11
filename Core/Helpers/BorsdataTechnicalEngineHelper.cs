using Core.Models;
using Core.Models.ResponseModel;

namespace Core.Helpers
{
    public static class BorsdataTechnicalEngineHelper
    {
        public static TechnicalIndicatorsModel Build(BorsdataStockPriceResponse priceData)
        {
            var TechnicalIndicatorsModelResult = new TechnicalIndicatorsModel();
            var candles = priceData.StockPricesList;

            if (candles is null || candles.Count < 200)
            {
                return TechnicalIndicatorsModelResult;
            }
   
            decimal close = candles.Last().C ?? 0;
            TechnicalIndicatorsModelResult.CurrentPrice = close; // Save for R/R calculations

            TechnicalIndicatorsModelResult.MA40 = candles.TakeLast(40)
                             .Where(x => x.C.HasValue)
                             .Average(x => x.C.Value);

            TechnicalIndicatorsModelResult.MA200 = candles.TakeLast(200)
                             .Where(x => x.C.HasValue)
                             .Average(x => x.C.Value);

            decimal ma40_prev5 = candles.SkipLast(5)
                                       .TakeLast(40)
                                       .Where(x => x.C.HasValue)
                                       .Average(x => x.C.Value);

            decimal ma200_prev5 = candles.SkipLast(5)
                                        .TakeLast(200)
                                        .Where(x => x.C.HasValue)
                                        .Average(x => x.C.Value);

            decimal ma40_prev1 = candles.SkipLast(1)
                                       .TakeLast(40)
                                       .Where(x => x.C.HasValue)
                                       .Average(x => x.C.Value);

            decimal ma200_prev1 = candles.SkipLast(1)
                                        .TakeLast(200)
                                        .Where(x => x.C.HasValue)
                                        .Average(x => x.C.Value);

            // Relationships
            TechnicalIndicatorsModelResult.PriceAboveMA40 = close > TechnicalIndicatorsModelResult.MA40;
            TechnicalIndicatorsModelResult.PriceAboveMA200 = close > TechnicalIndicatorsModelResult.MA200;
            TechnicalIndicatorsModelResult.MA40AboveMA200 = TechnicalIndicatorsModelResult.MA40 > TechnicalIndicatorsModelResult.MA200;

            TechnicalIndicatorsModelResult.MA40TrendingUp = TechnicalIndicatorsModelResult.MA40 > ma40_prev5;
            TechnicalIndicatorsModelResult.MA200TrendingUp = TechnicalIndicatorsModelResult.MA200 > ma200_prev5;

            TechnicalIndicatorsModelResult.GoldenCross = ma40_prev1 <= ma200_prev1 && TechnicalIndicatorsModelResult.MA40 > TechnicalIndicatorsModelResult.MA200;
            TechnicalIndicatorsModelResult.DeathCross = ma40_prev1 >= ma200_prev1 && TechnicalIndicatorsModelResult.MA40 < TechnicalIndicatorsModelResult.MA200;

            TechnicalIndicatorsModelResult.DistanceToMA40Percent = TechnicalIndicatorsModelResult.MA40 > 0 
                ? ((close - TechnicalIndicatorsModelResult.MA40) / TechnicalIndicatorsModelResult.MA40) * 100m 
                : 0;
            TechnicalIndicatorsModelResult.DistanceToMA200Percent = TechnicalIndicatorsModelResult.MA200 > 0 
                ? ((close - TechnicalIndicatorsModelResult.MA200) / TechnicalIndicatorsModelResult.MA200) * 100m 
                : 0;
            TechnicalIndicatorsModelResult.ExtendedAboveMA40 = TechnicalIndicatorsModelResult.DistanceToMA40Percent > 15m;

            // ==============================================================
            // ATR (Average True Range) - Prio 2.4
            // ==============================================================
            TechnicalIndicatorsModelResult.ATR14 = CalculateATR(candles, 14);
            TechnicalIndicatorsModelResult.ATRPercent = close > 0 ? (TechnicalIndicatorsModelResult.ATR14 / close) * 100m : 0;

            // ==============================================================
            // EMA40 (Exponential Moving Average)
            // Reacts faster to price changes than SMA, better for swing trading
            // ==============================================================
            TechnicalIndicatorsModelResult.EMA40 = CalculateEMA(candles, 40);

            // ==============================================================
            // Momentum & RSI (Wilder's RSI - Prio 2.2)
            // ==============================================================
            var close14 = candles[candles.Count - 15].C ?? 0;
            TechnicalIndicatorsModelResult.Momentum14 = close14 != 0 ? (close / close14) - 1 : 0;
            TechnicalIndicatorsModelResult.Rsi14 = CalculateWildersRsi(candles, 14);

            // ==============================================================
            // Stage 1–4 (Weinstein model)
            // ==============================================================
            TechnicalIndicatorsModelResult.Stage = DetermineStage(TechnicalIndicatorsModelResult);
            TechnicalIndicatorsModelResult.TwoDayTrendConfirmation = candles.TakeLast(2).All(c => c.C.HasValue && c.C.Value > TechnicalIndicatorsModelResult.MA40);

            // ==============================================================
            // VOLUME ANALYSIS
            // ==============================================================
            CalculateVolumeAnalysis(TechnicalIndicatorsModelResult, candles);

            // ==============================================================
            // TA Score v2 (0–100) - now includes VolumeScore
            // ==============================================================
            TechnicalIndicatorsModelResult.TAScore = CalculateTAScore(TechnicalIndicatorsModelResult);

            TechnicalIndicatorsModelResult.TASignal = GetFinalSignal(TechnicalIndicatorsModelResult);

            TechnicalIndicatorsModelResult.RiskScore = CalculateRiskScore(TechnicalIndicatorsModelResult, candles, close);
            TechnicalIndicatorsModelResult.RiskLevel = GetRiskLevel(TechnicalIndicatorsModelResult.RiskScore);

            TechnicalIndicatorsModelResult.SwingType = DetermineSwingType(TechnicalIndicatorsModelResult, close);

            return TechnicalIndicatorsModelResult;
        }

        // ==============================================================
        // VOLUME ANALYSIS
        // ==============================================================
        private static void CalculateVolumeAnalysis(TechnicalIndicatorsModel TechnicalIndicatorsModel, List<StockPriceList> candles)
        {
            // Check if volume data exists (at least 15 of 20 days)
            var volumesLast20 = candles.TakeLast(20)
                .Where(x => x.V.HasValue && x.V.Value > 0)
                .Select(x => x.V!.Value)
                .ToList();

            if (volumesLast20.Count < 15)
            {
                TechnicalIndicatorsModel.VolumeDataAvailable = false;
                TechnicalIndicatorsModel.VolumeLevel = "Missing";
                TechnicalIndicatorsModel.VolumeScore = 0;
                return;
            }

            TechnicalIndicatorsModel.VolumeDataAvailable = true;
            TechnicalIndicatorsModel.AverageVolume20 = volumesLast20.Average();
            TechnicalIndicatorsModel.CurrentVolume = candles.Last().V ?? 0;

            // Volume Ratio
            TechnicalIndicatorsModel.VolumeRatio = TechnicalIndicatorsModel.AverageVolume20 > 0 ? TechnicalIndicatorsModel.CurrentVolume / TechnicalIndicatorsModel.AverageVolume20 : 1.0m;
            // Classification
            TechnicalIndicatorsModel.VolumeLevel = TechnicalIndicatorsModel.VolumeRatio switch
            {
                >= 2.0m => "Very high",
                >= 1.5m => "High",
                >= 0.8m => "Normal",
                >= 0.5m => "Low",
                _ => "Very low"
            };

            TechnicalIndicatorsModel.LowVolumeWarning = TechnicalIndicatorsModel.VolumeRatio < 0.6m;

            CalculateBreakoutDistribution(TechnicalIndicatorsModel, candles);

            CalculateOBVSimplified(TechnicalIndicatorsModel, candles);

            // VOLUME SCORE (-5 till +15)
            TechnicalIndicatorsModel.VolumeScore = CalculateVolumeScore(TechnicalIndicatorsModel);
        }

        private static void CalculateBreakoutDistribution(TechnicalIndicatorsModel TechnicalIndicatorsModel, List<StockPriceList> candles)
        {
            if (candles.Count < 6)
            {
                return;
            }
            var last3Days = candles.TakeLast(3).ToList();
            var prior3Days = candles.SkipLast(3).TakeLast(3).ToList();

            var avgVolLast3 = last3Days.Where(x => x.V > 0).Select(x => x.V!.Value).DefaultIfEmpty(0).Average();
            var avgVolPrior3 = prior3Days.Where(x => x.V > 0).Select(x => x.V!.Value).DefaultIfEmpty(1).Average();

            decimal volumeChange = avgVolPrior3 > 0 ? avgVolLast3 / avgVolPrior3 : 1;

            decimal priceStart = prior3Days.FirstOrDefault()?.C ?? 0;
            decimal priceEnd = last3Days.LastOrDefault()?.C ?? 0;
            decimal priceChange = priceStart > 0 ? (priceEnd - priceStart) / priceStart : 0;

            // Breakout: Volume +50% AND price +2%
            TechnicalIndicatorsModel.BreakoutVolume = volumeChange >= 1.5m && priceChange > 0.02m;

            // Distribution: Volume +50% AND price -2%
            TechnicalIndicatorsModel.DistributionVolume = volumeChange >= 1.5m && priceChange < -0.02m;
        }

        private static void CalculateOBVSimplified(TechnicalIndicatorsModel TechnicalIndicatorsModel, List<StockPriceList> candles)
        {
            // Extended OBV calculation - uses up to 120 days to capture
            // institutional accumulation/distribution patterns over months
            int obvPeriod = Math.Min(candles.Count, 121);
            if (obvPeriod < 41)
            {
                return;
            }
            var obvCandles = candles.TakeLast(obvPeriod).ToList();

            // Split into two halves: older vs newer
            int halfPoint = obvCandles.Count / 2;
            decimal obvFirstHalf = 0;
            decimal obvSecondHalf = 0;

            for (int i = 1; i < obvCandles.Count; i++)
            {
                if (!obvCandles[i].C.HasValue || !obvCandles[i].V.HasValue || !obvCandles[i - 1].C.HasValue)
                    continue;

                decimal diff = obvCandles[i].C.Value - obvCandles[i - 1].C.Value;
                decimal vol = obvCandles[i].V.Value;

                decimal contribution = diff > 0 ? vol : (diff < 0 ? -vol : 0);

                if (i <= halfPoint)
                    obvFirstHalf += contribution;
                else
                    obvSecondHalf += contribution;
            }

            // OBV trending up if second half has higher OBV than first half
            TechnicalIndicatorsModel.OBVTrendingUp = obvSecondHalf > obvFirstHalf;

            // Divergence: price up last 20d BUT OBV down
            decimal priceChange20d = 0;
            if (obvCandles.Count >= 21 && obvCandles[obvCandles.Count - 21].C > 0)
            {
                priceChange20d = (obvCandles.Last().C!.Value - obvCandles[obvCandles.Count - 21].C!.Value) / obvCandles[obvCandles.Count - 21].C!.Value;
            }

            TechnicalIndicatorsModel.OBVDivergence = priceChange20d > 0.03m && !TechnicalIndicatorsModel.OBVTrendingUp;
        }

        private static int CalculateVolumeScore(TechnicalIndicatorsModel technicalIndicatorsModel)
        {
            int score = 0;

            // Breakout volume = +5p
            if (technicalIndicatorsModel.BreakoutVolume) score += 5;

            // OBV trending up = +5p
            if (technicalIndicatorsModel.OBVTrendingUp) score += 5;

            if (technicalIndicatorsModel.VolumeRatio >= 0.8m) score += 3;
            else if (technicalIndicatorsModel.VolumeRatio < 0.6m) score -= 3;

            // Distribution = -5p
            if (technicalIndicatorsModel.DistributionVolume) score -= 5;

            // OBV divergence = -3p
            if (technicalIndicatorsModel.OBVDivergence) score -= 3;

            return Math.Clamp(score, -5, 15);
        }

        // ==============================================================
        // WILDER'S RSI - Exponential smoothing
        // ==============================================================
        private static decimal CalculateWildersRsi(List<StockPriceList> candles, int period)
        {
            if (candles.Count < period * 2 + 1)
            {
                return 50; // Default
            }
            decimal avgGain = 0, avgLoss = 0;
            int startIdx = candles.Count - period * 2;
            
            for (int i = startIdx + 1; i <= startIdx + period; i++)
            {
                if (i < 1 || !candles[i].C.HasValue || !candles[i - 1].C.HasValue)
                    continue;
                    
                decimal diff = candles[i].C!.Value - candles[i - 1].C!.Value;
                if (diff > 0) avgGain += diff;
                else avgLoss += Math.Abs(diff);
            }
            avgGain /= period;
            avgLoss /= period;

            // Wilder's smoothing (remaining periods)
            for (int i = startIdx + period + 1; i < candles.Count; i++)
            {
                if (!candles[i].C.HasValue || !candles[i - 1].C.HasValue)
                    continue;
                    
                decimal diff = candles[i].C!.Value - candles[i - 1].C!.Value;
                decimal gain = diff > 0 ? diff : 0;
                decimal loss = diff < 0 ? Math.Abs(diff) : 0;

                // Wilder's smoothing formula: (prev * (period-1) + current) / period
                avgGain = (avgGain * (period - 1) + gain) / period;
                avgLoss = (avgLoss * (period - 1) + loss) / period;
            }

            if (avgLoss == 0) return 100;
            if (avgGain == 0) return 0;

            decimal rs = avgGain / avgLoss;
            return 100 - (100 / (1 + rs));
        }

        // ==============================================================
        // ATR - Average True Range (Prio 2.4)
        // ==============================================================
        private static decimal CalculateATR(List<StockPriceList> candles, int period)
        {
            if (candles.Count < period + 1) return 0;
            
            var trueRanges = new List<decimal>();
            for (int i = candles.Count - period; i < candles.Count; i++)
            {
                if (!candles[i].H.HasValue || !candles[i].L.HasValue || !candles[i - 1].C.HasValue)
                    continue;
                    
                decimal high = candles[i].H!.Value;
                decimal low = candles[i].L!.Value;
                decimal prevClose = candles[i - 1].C!.Value;
                
                // True Range = max of:
                // 1. High - Low (today's range)
                // 2. |High - Previous Close| (gap up)
                // 3. |Low - Previous Close| (gap down)
                decimal tr = Math.Max(high - low, 
                             Math.Max(Math.Abs(high - prevClose), 
                                      Math.Abs(low - prevClose)));
                trueRanges.Add(tr);
            }
            
            return trueRanges.Count > 0 ? trueRanges.Average() : 0;
        }

       
        // ==============================================================
        // Stage model
        // ==============================================================
        private static string DetermineStage(TechnicalIndicatorsModel technicalIndicatorsModel)
        {
            if (technicalIndicatorsModel.PriceAboveMA40 && technicalIndicatorsModel.PriceAboveMA200 && technicalIndicatorsModel.MA40AboveMA200)
                return "Stage 2 – Bull";

            if (!technicalIndicatorsModel.PriceAboveMA40 && !technicalIndicatorsModel.PriceAboveMA200 && !technicalIndicatorsModel.MA40AboveMA200)
                return "Stage 4 – Bear";

            if (!technicalIndicatorsModel.PriceAboveMA40 && technicalIndicatorsModel.PriceAboveMA200)
                return "Stage 3 – Top";

            return "Stage 1 – Base";
        }

        // ==============================================================
        // Total: 40 + 12 + 13 + 8 + 12 + 15 = 100p 
        // ==============================================================
        private static int CalculateTAScore(TechnicalIndicatorsModel technicalIndicatorsModel)
        {
            int score = 0;

            if (technicalIndicatorsModel.PriceAboveMA40) score += 13;
            if (technicalIndicatorsModel.PriceAboveMA200) score += 13;
            if (technicalIndicatorsModel.MA40AboveMA200) score += 14;

            if (technicalIndicatorsModel.MA40TrendingUp) score += 8;
            if (technicalIndicatorsModel.MA200TrendingUp) score += 4;

            if (technicalIndicatorsModel.Momentum14 > 0) score += 8;
            if (technicalIndicatorsModel.Momentum14 > 0.05m) score += 5;

            // RSI (max 8p) - gradient scoring: center zone scores higher
            var rsi = technicalIndicatorsModel.Rsi14;
            if (rsi >= 45 && rsi <= 65) score += 8;        // Ideal zone
            else if (rsi >= 40 && rsi <= 70) score += 5;   // Good zone
            else if (rsi >= 35 && rsi <= 75) score += 2;   // Marginal zone

            if (technicalIndicatorsModel.GoldenCross) score += 4;
            if (technicalIndicatorsModel.TwoDayTrendConfirmation) score += 8;

            score += technicalIndicatorsModel.VolumeScore;

            return Math.Clamp(score, 0, 100);
        }

        // Final TA signal – synced with TAScore and Stage
        private static string GetFinalSignal(TechnicalIndicatorsModel technicalIndicatorsModel)
        {
            if (!technicalIndicatorsModel.PriceAboveMA40) return "Avvakta – Under MA40";
            if (!technicalIndicatorsModel.PriceAboveMA200) return "Avvakta – Under MA200";

            bool strongTrend = technicalIndicatorsModel.Stage == "Stage 2 – Bull" && technicalIndicatorsModel.MA40AboveMA200 && technicalIndicatorsModel.MA40TrendingUp;

            if (technicalIndicatorsModel.Rsi14 < 40)
            {
                if (strongTrend && technicalIndicatorsModel.Momentum14 >= 0m)
                    return "KÖP PÅ REKYL – RSI låg i stark upptrend (pullback-läge)";
                return "Avvakta – RSI för låg (< 40)";
            }

            if (technicalIndicatorsModel.Rsi14 > 70)
            {
                if (strongTrend && technicalIndicatorsModel.Momentum14 > 0m)
                    return "KÖP PÅ REKYL – Stark trend men överköpt (vänta in rekyl)";
                return "Avvakta – RSI för hög (> 70)";
            }

            if (technicalIndicatorsModel.TAScore >= 75 && technicalIndicatorsModel.Stage == "Stage 2 – Bull")
                return "STARK KÖP – Alla kriterier uppfyllda";

            if (technicalIndicatorsModel.TAScore >= 60 && technicalIndicatorsModel.MA40AboveMA200)
                return "KÖP – Stark trend";

            if (technicalIndicatorsModel.TAScore >= 45 && technicalIndicatorsModel.MA40TrendingUp)
                return "KÖP – Swing Trade";

            if (technicalIndicatorsModel.TAScore >= 30)
                return "NEUTRAL – Bevaka";

            return "Avvakta – Svag trend";
        }

        // ==============================================================
        // Now includes volume risk and stretched warning
        // ==============================================================
        private static int CalculateRiskScore(TechnicalIndicatorsModel technicalIndicatorsModel, List<StockPriceList> candles, decimal close)
        {
            int riskPoints = 0;

            // Volatility based on daily returns (not price levels)
            var closePrices = candles.TakeLast(61).Where(c => c.C.HasValue).Select(c => c.C.Value).ToList();
            if (closePrices.Count < 21)
            {
                return 50; // Default when insufficient data
            }

            // Daily returns give correct volatility regardless of price level
            var dailyReturns = new List<decimal>();
            for (int i = 1; i < closePrices.Count; i++)
            {
                if (closePrices[i - 1] > 0)
                    dailyReturns.Add((closePrices[i] - closePrices[i - 1]) / closePrices[i - 1]);
            }
            if (dailyReturns.Count < 15)
            {
                return 50;
            }
            decimal vol = StdDev(dailyReturns);

            // Thresholds based on daily return volatility:
            // >3% daily std ≈ >48% annualized = very high volatility
            // >2% daily std ≈ >32% annualized = high volatility
            // >1% daily std ≈ >16% annualized = normal volatility
            if (vol > 0.03m) riskPoints += 30;
            else if (vol > 0.02m) riskPoints += 20;
            else if (vol > 0.01m) riskPoints += 10;

            // Trend structure
            if (!technicalIndicatorsModel.MA40AboveMA200) riskPoints += 25;

            // RSI extremes
            if (technicalIndicatorsModel.Rsi14 < 30 || technicalIndicatorsModel.Rsi14 > 75) riskPoints += 20;
            else if (technicalIndicatorsModel.Rsi14 < 40 || technicalIndicatorsModel.Rsi14 > 65) riskPoints += 10;

            // Negative momentum
            if (technicalIndicatorsModel.Momentum14 < -0.05m) riskPoints += 15;
            else if (technicalIndicatorsModel.Momentum14 < 0) riskPoints += 8;

            if (technicalIndicatorsModel.ExtendedAboveMA40) riskPoints += 15; // Stretched = high-risk entry
            else if (technicalIndicatorsModel.DistanceToMA40Percent > 10m) riskPoints += 8;
            else if (technicalIndicatorsModel.DistanceToMA40Percent < -10m) riskPoints += 12; // Far below MA40

            // NEW: Volume risk
            if (technicalIndicatorsModel.DistributionVolume) riskPoints += 15;       // Institutions selling
            if (technicalIndicatorsModel.OBVDivergence) riskPoints += 10;            // Hidden weakness
            if (technicalIndicatorsModel.LowVolumeWarning) riskPoints += 5;          // Warning

            if (riskPoints == 0 && !technicalIndicatorsModel.TwoDayTrendConfirmation)
                riskPoints = 5;

            return Math.Min(100, riskPoints);
        }

        private static decimal StdDev(IEnumerable<decimal> values)
        {
            var data = values.ToList();
            if (data.Count == 0) return 0;

            var avg = data.Average();
            var variance = data.Average(v => (v - avg) * (v - avg));
            return (decimal)Math.Sqrt((double)variance);
        }

        private static string GetRiskLevel(int riskScore)
        {
            if (riskScore >= 60) return "High ⚠️";
            if (riskScore >= 30) return "Medium";
            return "Low ✓";
        }

        // ==============================================================
        // Swing-type
        // ==============================================================
        private static string DetermineSwingType(TechnicalIndicatorsModel t, decimal close)
        {
            if (t.Rsi14 < 35 || t.Momentum14 < -0.02m)
                return "Short Swing (2–10 days)";

            if (t.PriceAboveMA40 && t.MA40AboveMA200 && t.Rsi14 >= 40 && t.Rsi14 <= 65)
                return "Medium Swing (2–8 weeks)";

            if (t.PriceAboveMA200 && t.MA40AboveMA200 && t.MA40TrendingUp)
                return "Long Swing (2–6 months)";

            return "None – Hold";
        }

        // ==============================================================
        // EMA - Exponential Moving Average
        // Weights recent prices higher for faster reaction
        // Multiplier = 2 / (period + 1)
        // ==============================================================
        private static decimal CalculateEMA(List<StockPriceList> candles, int period)
        {
            if (candles.Count < period) return 0;

            // Start with SMA as seed value
            var closes = candles.Where(c => c.C.HasValue).Select(c => c.C!.Value).ToList();
            if (closes.Count < period) return 0;

            decimal sma = closes.Skip(closes.Count - period * 2).Take(period).Average();
            decimal multiplier = 2.0m / (period + 1);
            decimal ema = sma;

            // Apply EMA formula forward from seed
            int startIdx = closes.Count - period;
            for (int i = startIdx; i < closes.Count; i++)
            {
                ema = (closes[i] - ema) * multiplier + ema;
            }

            return ema;
        }

        // ==============================================================
        // RELATIVE STRENGTH VS INDEX
        // RS-line = stock price change relative to index
        // Requires index data as input (e.g. OMXS30 via InsId 3)
        // Called separately from Form1/backtest when index data is available
        // ==============================================================

        public static void CalculateRelativeStrength(TechnicalIndicatorsModel model, IReadOnlyList<decimal> stockCloses, IReadOnlyList<decimal> indexCloses, int lookback = 20)
        {
            if (stockCloses.Count < lookback + 5 || indexCloses.Count < lookback + 5)
                return;

            int sampleCount = Math.Min(stockCloses.Count, indexCloses.Count);

            // RS-line: current vs lookback days ago
            decimal stockNow = stockCloses[sampleCount - 1];
            decimal stockPrev = stockCloses[sampleCount - 1 - lookback];
            decimal indexNow = indexCloses[sampleCount - 1];
            decimal indexPrev = indexCloses[sampleCount - 1 - lookback];

            if (stockPrev <= 0 || indexPrev <= 0) return;

            decimal stockReturn = (stockNow - stockPrev) / stockPrev;
            decimal indexReturn = (indexNow - indexPrev) / indexPrev;

            // Relative strength = stock return minus index return
            model.RelativeStrengthVsIndex = stockReturn - indexReturn;

            // RS-line trending up if stock beats index over last 5 days
            if (sampleCount >= 6)
            {
                decimal stockShortReturn = stockCloses[sampleCount - 1] / stockCloses[sampleCount - 6];
                decimal indexShortReturn = indexCloses[sampleCount - 1] / indexCloses[sampleCount - 6];
                model.RelativeStrengthTrendingUp = stockShortReturn > indexShortReturn;
            }
        }

        public static Enums.MarketRegime DetermineMarketRegime(IReadOnlyList<decimal> indexCloses)
        {
            if (indexCloses.Count < 200) return Enums.MarketRegime.Neutral;

            decimal currentPrice = indexCloses[^1];
            decimal ma200 = indexCloses.TakeLast(200).Average();
            decimal ma50 = indexCloses.TakeLast(50).Average();

            if (currentPrice > ma200 && ma50 > ma200)
                return Enums.MarketRegime.Bull;
            if (currentPrice < ma200 && ma50 < ma200)
                return Enums.MarketRegime.Bear;

            return Enums.MarketRegime.Neutral;
        }
    }
}


