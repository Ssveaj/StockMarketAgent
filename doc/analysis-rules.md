# Analysis Rules

This document describes the fundamental analysis, technical analysis, and signal generation logic implemented in the `Core/Helper/` engine classes.

---

## 1. Fundamental Analysis (`BorsdataFundamentalEngineHelper`)

**Entry point:** `Build(BorsdataReportResponse reports, BorsdataKpiResponse kpis, string ticker)` → `FundamentalModel`

### Processing Pipeline

1. **KPI Extraction** — Reads latest-year KPI values, normalizes percentage KPIs to ratio format
2. **Report-Based Calculations** — Computes TTM values, margins, ROIC from R12 reports
3. **CAGR Calculation** — Revenue, EPS, FCF growth rates with quality metadata
4. **Data Quality Detection** — Lumpy revenue, earnings quality, negative transitions
5. **Trend Analysis** — Revenue, EBIT, FCF, margin improvement (≥60% years improving = growing)
6. **FA Score & Signal** — Composite score 0–50

### KPI Normalization

All percentage KPIs are stored as **ratio** internally (0.15 = 15%). The `NormalizeToRatioWithFlags()` method handles unit ambiguity:

| KPI ID | Name | Normalization Rule | Ambiguity Zone |
|---|---|---|---|
| 1 | DividendYield | ≤0.20 = ratio, >0.20 = percent÷100 | None |
| 2, 3, 4, 10, 11, 19 | P/E, P/S, P/B, EV/EBIT, EV/EBITDA, PEG | No normalization (ratio multiples) | None |
| 20 | DividendPayout | ≤1.5 = ratio, >1.5 = percent÷100 | None |
| 33, 34, 37 | ROE, ROA, ROIC | ≤1.0 = ratio, >2.0 = percent÷100 | **1.0 < x ≤ 2.0** (null) |
| 39 | EquityRatio | ≤1.5 = ratio, >1.5 = percent÷100 | None |
| 40, 42, 44 | DebtToEquity, NetDebt/EBITDA, CurrentRatio | No normalization | None |

When a value falls in the ambiguity zone, it is set to **null** and flagged via `KpiUnitAmbiguous`.

### ROIC Calculation

1. Skip if investment company (Financial_Assets > 50% of Total_Assets)
2. Calculate Invested Capital: `Equity + Net_Debt` (primary), or `TotalAssets - Cash - CurrentLiabilities` (fallback)
3. Estimate tax rate from `(PBT - NetIncome) / PBT`. Fallback to 22% (Swedish corporate tax) if data is missing, company has losses, or implicit tax is outside 5–50%
4. `ROIC = NOPAT / Invested Capital` where `NOPAT = Operating_Income × (1 - taxRate)`
5. Sanity check: ROIC must be between -100% and +200%, otherwise null

Tax fallback is tracked via `TaxEstimationUsedFallback` and `TaxFallbackReason` for observability.

### CAGR Quality

CAGR uses actual year differences (not data point count). Quality metadata tracks:
- `DataPoints` — number of years with data
- `YearSpan` — first-to-last year difference
- `IsReliable` — true if ≥3 data points AND ≥3 year span

Unreliable CAGR contributes **half** points to FA Score.

### Data Quality Flags

| Flag | Detection | Impact |
|---|---|---|
| `LumpyRevenue` | Quarterly revenue CV > 1.5 (or yearly CV > 1.0) | Margin points halved, P/E bonus skipped |
| `EarningsQualityWarning` | FCF < 50% of EBIT | -3 FA Score |
| `NegativeFcfTransition` | FCF went from positive (first year) to negative (last year) | Flagged for display |
| `KpiUnitAmbiguous` | ROIC/ROE/ROA value in 1.0–2.0 zone | Value set to null |
| `KpiOutOfRange` | KPI value outside reasonable bounds | Flagged for display |

### FA Score (0–50 points)

| Category | Max Points | Key Thresholds |
|---|---|---|
| Profitability (ROIC, OpMargin, NetMargin) | 20p | ROIC >15% = 12p, >10% = 8p, >5% = 4p |
| Growth (Revenue CAGR, EPS CAGR, FCF CAGR) | 10p | CAGR >10% = 4p, >5% = 2p |
| Trends (Revenue, EBIT, FCF, Margin improving) | 10p | 3+3+2+2 for each growing |
| Debt (D/E, EquityRatio, NetDebt/EBITDA) | 8p | D/E <0.5 = +4p, >2.0 = -4p |
| Valuation (P/E, P/B, EV/EBIT, PEG) | -8 to +6p | P/E >50 = -4p, <15 = +2p; PEG <1 = +2p, >3 = -1p |
| Dividend | 2p | Yield 2–8% = +2p |
| Earnings Quality penalty | -3p | If FCF << EBIT |

### FA Signal Text

| Score Range | Signal |
|---|---|
| ≥35 | "KÖP – Stark kvalitet" |
| 22–34 | "NEUTRAL – Okej kvalitet" |
| 10–21 | "SVAG – Avvakta" |
| <10 | "UNDVIK – Hög risk" |

---

## 2. Sector-Adjusted Scoring (`SectorAdjustedFAScoreHelper`)

Adjusts FA scoring thresholds per `SectorType`. Each sector defines different benchmarks for:
- P/E cheap/expensive levels
- Profitability expectations (ROIC/ROE)
- Margin expectations
- Acceptable debt levels
- Growth expectations

Example differences:
- **Technology:** P/E 20–60 normal, ROIC 20%+ expected, low debt required
- **Finance:** P/E 8–20 normal, uses ROE instead of ROIC, high leverage normal
- **Real Estate:** P/E less relevant, high debt acceptable, uses P/NAV
- **Biotech:** Ignores P/E and margins, focuses on cash runway and equity ratio

---

## 3. Technical Analysis (`BorsdataTechnicalEngineHelper`)

**Entry point:** `Build(BorsdataStockPriceResponse priceData)` → `TechnicalIndicatorsModel`

Requires **≥200 candles** of price data.

### Indicators Computed

| Indicator | Method | Details |
|---|---|---|
| MA40 / MA200 | Simple Moving Average | Computed from close prices |
| EMA40 | Exponential Moving Average | Faster reaction than SMA40, `multiplier = 2/(period+1)` |
| MA Slopes | 5-day comparison | `MA40TrendingUp = MA40 > MA40_5daysAgo` |
| Golden/Death Cross | 1-day crossing | `MA40 crosses above/below MA200` |
| Distance to MA | Percentage | `(Close - MA) / MA × 100` |
| RSI(14) | **Wilder's smoothing** | Not simple SMA-RSI. Uses exponential smoothing |
| ATR(14) | Average True Range | `max(H-L, |H-prevC|, |L-prevC|)` averaged over 14 days |
| Momentum(14) | Rate of change | `(Close / Close_14daysAgo) - 1` |
| Weinstein Stage | Rule-based | Stage 1 (Base), 2 (Bull), 3 (Top), 4 (Bear) |
| Volume Ratio | Current / 20-day avg | Classification: Mycket hög/Hög/Normal/Låg/Mycket låg |
| Breakout Volume | 3-day detection | Volume +50% AND price +2% |
| Distribution Volume | 3-day detection | Volume +50% AND price -2% |
| OBV Trend | Up to 120-day window | Splits window in half, compares second-half vs first-half OBV |
| OBV Divergence | Price up + OBV down | Price >3% up but OBV trending down |
| Relative Strength | Stock vs index return | Computed via `CalculateRelativeStrength()` when index data supplied |

### Stage Classification (Weinstein Model)

| Condition | Stage |
|---|---|
| Price > MA40 AND Price > MA200 AND MA40 > MA200 | **Stage 2 – Bull** |
| Price < MA40 AND Price < MA200 AND MA40 < MA200 | **Stage 4 – Bear** |
| Price < MA40 AND Price > MA200 | **Stage 3 – Top** |
| Everything else | **Stage 1 – Base** |

### TA Score (0–100 points)

| Component | Max | Details |
|---|---|---|
| Trend structure | 40p | Price>MA40 (13) + Price>MA200 (13) + MA40>MA200 (14) |
| Slope | 12p | MA40 trending up (8) + MA200 trending up (4) |
| Momentum | 13p | Positive (8) + >5% (5) |
| RSI zone | 8p | Gradient: 45–65 = 8p, 40–70 = 5p, 35–75 = 2p |
| Confirmation | 12p | Golden cross (4) + 2-day confirmation (8) |
| **Volume** | **15p** | Volume Score: breakout +5, OBV up +5, normal vol +3, distribution -5, divergence -3 |

### Risk Score (0–100, higher = more risky)

Factors: daily return volatility (0–30p), trend structure (0–25p), RSI extremes (0–20p), negative momentum (0–15p), distance from MA40 (0–15p), distribution volume (0–15p), OBV divergence (0–10p), low volume (0–5p). Minimum 5 points.

---

## 4. Signal Engine (`SignalEngineHelper`)

**Entry point:** `Calculate(FundamentalModel f, TechnicalIndicatorsModel t, nextReportDate?, rrGateWasBlocked, stretchedGateWasBlocked, MarketRegime?)` → `SignalResult`

This is the **single source of truth** for all signal decisions — used by UI and PDF generation.

### Threshold Constants (Conservative Profile)

Only the Conservative profile is currently implemented. It uses **hysteresis** (different block/release thresholds) to prevent signal flicker.

| Constant | Value | Notes |
|---|---|---|
| FA Strong | 30 | |
| FA OK | 20 | |
| FA Weak | 15 | Below this = `faWeak` |
| FA Signal Minimum | 25 | Required for any buy signal |
| TA Strong | 65 | Requires positive momentum |
| TA OK | 45 | |
| TA Weak | 30 | Below this = `taWeak` |
| Risk Low (enter) | 38 | Below = low risk |
| Risk High (enter) | 63 | Above = high risk |
| R/R Block | 1.8 | Blocks buy if R/R below this |
| R/R Release | 2.0 | Releases block (hysteresis) |
| Stretched Downgrade | 10% | Distance > MA40 → BuyOnDip |
| Stretched Block | 16% | Distance > MA40 → blocks buy |
| Stretched Release | 14% | Releases block (hysteresis) |
| Report Block Days | 5 | Blocks buy within N days of report |
| Momentum Override TA | 85 | Minimum TA Score for override |
| Momentum Override RSI | 70–85 | RSI range for override |
| Momentum Override Momentum | >3% | Minimum momentum for override |
| Momentum Override FA | 15 | Minimum FA Score for override |

### 9-Step Decision Process

1. **Classify FA & TA** — Strong/OK/Weak based on thresholds
2. **Bullish Structure** — `Price > MA200 AND MA40 > MA200 AND MA40 trending up`
3. **Swing Rules** — Price above MA200 is **mandatory** for any buy signal
4. **Momentum Override** — TA ≥85, RSI 70–85, Momentum >3%, FA ≥15 → bypass normal signal rules
5. **RSI Entry Warning** — Overbought (unless momentum override), below MA200, below MA40, or oversold in non-bullish structure
6. **Standard Signal** — `FA ≥25 AND TA ≥ strong threshold AND Price > MA200`
7. **UI Signal Mapping** — Priority cascade (see below)
8. **Gates** — R/R gate, stretched gate, report-proximity gate can **block** buy signals → downgrade to BEVAKA
9. **Volume Modifiers** — Breakout volume upgrades Buy→StrongBuy, distribution/divergence add warnings

### Signal Priority Cascade (Step 7)

Evaluated in order — first match wins:

| Priority | Condition | Signal | `HasSignal` |
|---|---|---|---|
| 7a | Momentum Override active | `MOMENTUM KÖP` (or `KÖP PÅ REKYL` if very stretched) | true |
| 7b | FA strong + TA strong + low risk + no entry warnings + price > MA200 | `STARK KÖP` (or `KÖP PÅ REKYL` if stretched) | true |
| 7c | FA OK + TA strong + low risk + bullish structure + RSI pullback (35–40) + price > MA200 | `KÖP PÅ REKYL` | true |
| 7d | FA OK + TA strong + low risk + entry warning + price > MA200 | `KÖP PÅ REKYL` | true |
| 7e | Medium risk + negative momentum + TA ≥ strong threshold | `BEVAKA` | **false** |
| 7f | (FA strong + TA OK) or (FA OK + TA strong) + no entry warnings + price > MA200 | `KÖP` / `KÖP (med risk)` / `KÖP PÅ REKYL` | true |
| 7g | FA OK + TA OK + price > MA200 | `BEVAKA` | **false** |
| 7h | FA weak + TA weak | `UNDVIK` | false |
| 7i | FA weak (any TA) | `AVVAKTA` | false |
| 7j | TA weak, or entry warning, or price < MA200 | `AVVAKTA` | false |
| 7k | Fallback (none of the above) | `NEUTRAL` | false |

**Step 7f sub-rules:** If stretched above MA40 → `KÖP PÅ REKYL`. If high risk → `KÖP (med risk)`. Otherwise → `KÖP`.

### Gates (Step 8) — Can Block Buy Signals

After step 7, four sequential gates can downgrade any buy signal to `BEVAKA` (`HasSignal = false`):

| Gate | Condition | Effect |
|---|---|---|
| 8A: Stretched hard-block | Distance to MA40 > 16% (or > 14% if already blocked — hysteresis) | Blocks buy → `BEVAKA` |
| 8B: R/R gate | Risk/Reward ratio < 1.8 (or < 2.0 if already blocked — hysteresis) | Blocks buy → `BEVAKA` |
| 8C: Report proximity | Earnings report within 5 days | Blocks buy → `BEVAKA` |
| 8D: Market regime | Bear market (index < MA200) | Blocks **all** buy → `BEVAKA`. Neutral market downgrades `STARK KÖP` → `KÖP` |

**Critical invariant:** `HasSignal = true` only for actual buy signals. `Watch`/`Hold`/`Neutral`/`Avoid` always have `HasSignal = false`.

### Risk/Reward Calculation

- **Stop-loss:** `max(MA40 × 0.97, CurrentPrice - 2×ATR14)`
- **Target:** `CurrentPrice + 3×ATR14` (fallback: +20% if no ATR)
- **R/R Ratio:** `(Target - Price) / (Price - Stop)`
- Target flagged as `TargetOutsideNormalRange` if outside 10–30%

---

## 5. Kavastu Engine (`KavastuEngineHelper`)

**Entry point:** `Evaluate(FundamentalModel f, TechnicalIndicatorsModel t, bool requireStrongFA = true)` → `KavastuModel`

Separate rule-based evaluation, intentionally **not using** TAScore or SignalEngine. Uses only TA primitives:

All conditions must be true for a buy:
- FA Score ≥ 25
- Price above MA40 AND MA200
- MA40 > MA200 AND MA40 trending up
- Momentum > 0
- RSI between 40–70
- 2-day trend confirmation over MA40
- Stage contains "Stage 2"

Returns a simple `IsBuy` / `Decision` / `Reason` result.

---

## 6. Position Advisor (`PositionAdvisorHelper`)

**Entry point:** `Analyze(buyPrice, shares, currentPrice, fundamental, technical, buyDate, priceBars, reductionStepsTaken, addOnStepsTaken, nextReportDate?)` → `PositionAnalysis`

Manages **open positions** through a 3-step decision pipeline. The helper independently computes MA40/MA200 from the supplied price bars (not from `TechnicalIndicatorsModel`) for consistency with the position's actual price history.

### Data Confidence System

Before analysis begins, data sufficiency is assessed:

| Check | Threshold | Flag |
|---|---|---|
| MA200 computable | ≥205 bars | `ma200Uncertain` if fewer |
| MA40 computable | ≥45 bars | `ma40Uncertain` if fewer |
| ATR available | `ATR14 > 0` | `hasATR` |
| Fully uncertain | No MA200 + No MA40 + No ATR | `isFullyUncertain` |

When `isFullyUncertain = true`:
- Confidence is clamped to ≤50
- Standard analysis defaults to `Hold` ("DATA OTILLRÄCKLIG")
- Only trailing stop and death cross remain as hard exit signals
- Scale-out requires extreme warnings (≥60 score) AND ≥15% profit

### Step 1: Hard Exit Gate (`TryHardExitGate`)

Evaluated first — any match triggers immediate exit, bypassing all other analysis. Checked in priority order:

| # | Condition | Action | Confidence |
|---|---|---|---|
| 1 | Trailing stop triggered | `StrongSell` | 95 |
| 2 | Death Cross (MA40 < MA200) | `StrongSell` | 92 |
| 3 | Stage 4 Bear | `StrongSell` | 90 |
| 4 | Confirmed break below MA200 (2–3 consecutive closes) | `Sell` | 88 |
| 5 | P/L < -20% AND warning score ≥ 25 | `Sell` | 85 |

**MA200 break confirmation:** Requires 2 consecutive closes below MA200 (or 3 if `isFullyUncertain` or warning score ≥ 30). Unconfirmed breaks only add a sell reason without triggering exit.

### Trailing Stop (`CalculateTrailingStop`)

Uses **close-price high-watermark** (not intraday highs) to avoid illiquid spikes.

| Risk Score | Stop Level | Description |
|---|---|---|
| ≥60 (high risk) | 8% | Tight stop |
| 30–59 (normal risk) | 12% | Normal stop |
| <30 (low risk) | 15% | Loose stop |

**Minimum bars gate:** Trailing stop is inactive until ≥10 bars exist after buy date. This prevents false triggers during the initial position-building phase.

**Drawdown calculation:** `drawdown = (highestClose - currentPrice) / highestClose`. Trailing stop triggers when `drawdown ≥ stopLevel`.

### Step 2: Scale-Out Policy (`TryScaleOutPolicy`)

Determines partial position reduction. Maximum **2 reduction steps** allowed per position.

| # | Condition | Reduce % | Key thresholds |
|---|---|---|---|
| 1a | Profit ≥ 35% + warning score ≥ 15 | 50% | `PROFIT_TRIGGER_HIGH` |
| 1b | Profit ≥ 35% (no warnings) | 25% | Take partial profit |
| 2 | Profit ≥ 20% + warning score ≥ 20 (normal trend) | 25–50% | `PROFIT_TRIGGER_MED` + `WARNING_TRIGGER_LOW/MED` |
| 3 | Warning score ≥ 50 + profit ≥ 15% + trend intact | 50% | Extreme warnings override |
| 4 | Warning score ≥ 30 + already reduced 1× + profit ≥ 15% | 50% | Second reduction after continued deterioration |

**Sideways market adjustment:** When `MA40 < MA200` (trend broken), profit trigger increases from 20% → 30% and warning trigger increases from 20 → 40, making scale-out harder to trigger (avoids selling on noise).

**Fully uncertain data:** Only allows reduce if warning score ≥ 60 AND profit ≥ 15% (conservative 25% reduce). Otherwise, blocks scale-out if profit < 25%.

### Early Warning System (`CollectEarlyWarnings`)

Collects 9 warning flags with individual point values:

| Flag | Condition | Points | Severity |
|---|---|---|---|
| `MA40Flattening` | MA40 not trending up + price above MA40 | 5 | Low |
| `MomentumDiverging` | Momentum < 0 + price above both MAs | 5 | Low |
| `RSIWeakening` | RSI < 45 + MA40 above MA200 | 5 | Low |
| `PriceBelowMA40` | Price below MA40 + price above MA200 | 15 | Medium |
| `DistributionDetected` | Distribution volume active | 15 | Medium |
| `OBVDiverging` | OBV divergence active | 10 | Medium |
| `StageThreeTop` | Stage 3 detected | 15 | Medium |
| `DeathCrossImminent` | MA40/MA200 ratio between 0.98–1.02 + MA40 not trending up | 25 | High |
| `PriceBelowMA200` | Price below MA200 | 25 | High |

**Warning level classification:** 0 = INGEN, 1–14 = LÅG, 15–29 = MEDEL, 30–49 = HÖG, ≥50 = KRITISK

### Step 3: Standard Recommendation (`DetermineStandardRecommendation`)

Scores are computed from reason counts: `sellScore = sellReasons × 12 + warningScore`, `holdScore = holdReasons × 10`, `buyScore = buyMoreReasons × 15`. FA bonus: FA ≥ 30 → +8, FA < 15 → -8.

**Buy-more eligibility** requires passing `CanAddToPosition()`:

| Blocker | Condition |
|---|---|
| Trend not qualified | Not (price > MA200 AND MA40 > MA200 AND MA40 up AND not DeathCross AND not Stage 4) |
| Momentum non-positive | Momentum ≤ 0 |
| Already added once | `addOnStepsTaken ≥ 1` |
| Report proximity | Report within 5 days |
| Warning score hard limit | Warning score ≥ 30 |
| Warning score soft limit | Warning score ≥ 20 (unless TA ≥ 70 AND momentum > 2%) |
| Price under MA support | Price below MA200 or MA40 |

**Buy-more reasons collected** (all require: price > MA200, MA40 > MA200, MA40 trending up, momentum > 0):
- Golden Cross
- Healthy pullback (price below MA40, RSI 35–50)
- RSI oversold in uptrend (RSI < 35)
- Breakout with volume (breakout volume + price > MA40 + TA ≥ 70)
- Strong FA + TA (FA ≥ 35 + TA ≥ 65)

**StrongBuy** threshold: buyScore ≥ 45 AND FA ≥ 30 AND TA ≥ 65. Otherwise `AddOnDip`.

### Suggested Levels (`CalculateSuggestedLevels`)

**Stop-loss:** `max(MA-based stop, ATR-based stop)`
- MA-based: MA40 × 0.97 (if above both MAs), or MA200 × 0.97 (if above MA200), or price × 0.94 (fallback)
- ATR-based: `price - ATR14 × multiplier` (1.5× high risk, 2.0× normal, 2.5× low risk)

**Take-profit (ATR-adaptive):**

| Current P/L | ATR Multiplier | Percent Floor |
|---|---|---|
| < 10% | 5× ATR from buy price | +20% |
| 10–25% | 8× ATR from buy price | +35% |
| > 25% | 12× ATR from buy price | +50% |

Final target = `max(ATR target, percent floor)`.

**Add-more price:** `MA40 × 1.01` (only when MA40 > MA200 and MA40 trending up).

### Position Sizing (`CalculatePositionSize`)

Risk-adjusted position calculation:

1. Adjust max risk per trade based on risk score: high (≥60) → 50% of base, medium (30–59) → 75%, low (<30) → 100%
2. Calculate shares: `maxRiskAmount / riskPerShare` where `riskPerShare = price - stopLoss`
3. Hard cap: maximum 25% of portfolio value in a single position

### Format Helper

| `PositionAction` | Display | Color |
|---|---|---|
| `StrongSell` | SÄLJ OMEDELBART | Red (#D32F2F) |
| `Sell` | SÄLJ | Orange (#F57C00) |
| `ReducePosition` | MINSKA POSITION | Amber (#FF9800) |
| `Hold` | BEHÅLL | Grey (#757575) |
| `AddOnDip` | KÖP MER VID DIP | Green (#4CAF50) |
| `StrongBuy` | KÖP MER NU | Dark green (#1B5E20) |

---

## 7. Report Warnings (`ReportWarningHelper`)

### Report Warning (`AnalyzeReportRisk`)

| Days Until Report | Level | Message | Recommendation |
|---|---|---|---|
| ≤3 | `Danger` | "RAPPORT OM N DAGAR! Undvik köp." | "Vänta tills efter rapport" |
| 4–7 | `Warning` | "Rapport om N dagar" | "Överväg att vänta eller minska position" |
| >7 | `Safe` | "Nästa rapport: datum (N dagar)" | "Säkert att köpa ur rapportperspektiv" |
| Past (< 0) | `None` | "Senaste rapport har passerat" | — |
| Unknown | `None` | "Inget rapportdatum tillgängligt" | — |

**Constants:** `DANGER_DAYS_BEFORE_REPORT = 3`, `WARNING_DAYS_BEFORE_REPORT = 7`.

**Signal engine integration:** The signal engine blocks buy signals when a report is within **5 days** (`CONSERVATIVE_REPORT_BLOCK_DAYS`). This is tighter than the warning threshold (7 days) — the warning is informational, the block is authoritative.

**Position advisor integration:** `CanAddToPosition()` also blocks buy-more when a report is within 5 days (`REPORT_BLOCK_DAYS_FOR_BUY_MORE`).
