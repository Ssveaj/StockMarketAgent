# Calculation Model

Detailed description of **how** and **why** each calculation works in the analysis engines. This document explains the reasoning behind formula choices, threshold values, and edge-case handling.

For the authoritative lookup reference (thresholds, rules, score tables), see `analysis-rules.md`. This document does **not** repeat those tables — it explains why they exist.

---

## 1. Fundamental Analysis

### 1.1 Data Pipeline

The fundamental engine (`BorsdataFundamentalEngineHelper.Build()`) processes data in this order:

1. **KPI extraction** — Latest-year values from Börsdata's KPI summary API
2. **Report-based calculations** — TTM margins, ROIC from R12 (rolling 12 months) reports
3. **CAGR** — Compound Annual Growth Rate with quality metadata
4. **Data quality detection** — Lumpy revenue, earnings quality, negative transitions
5. **Trend analysis** — Multi-year direction for revenue, EBIT, FCF, margins
6. **Scoring** — Composite FA Score (0–50) and signal text
7. **Sector adjustment** — Optional per-sector threshold override

Each step is null-safe. Missing data never crashes the pipeline — it simply reduces the score toward neutral.

### 1.2 Unit Convention

All percentage KPIs are stored internally as **ratio** (0.15 = 15%). This eliminates a class of bugs where display-percent gets double-divided by 100. The `NormalizeToRatioWithFlags()` method handles the ambiguity that Börsdata sometimes returns 15 (meaning 15%) and sometimes 0.15 (also 15%) depending on the KPI.

**Why ratio?** Comparison logic reads naturally: `if (roic > 0.15m)` means "if ROIC exceeds 15%". There is no question about whether the value is already in percent.

### 1.3 ROIC Calculation

ROIC (Return on Invested Capital) measures how efficiently a company turns capital into profit, regardless of how that capital was financed (debt vs equity).

**Formula:**
```
NOPAT = Operating Income × (1 - tax rate)
Invested Capital = Equity + Net Debt
ROIC = NOPAT / Invested Capital
```

**Why ROIC over ROE?** ROE is inflated by leverage — a company with 90% debt and 10% equity can have a sky-high ROE even with mediocre operations. ROIC removes the capital structure effect and reveals actual business quality. Exception: for banks and financial companies, ROE is the standard metric because leverage **is** their business model.

**Tax estimation:** The implicit tax rate is computed from `(PBT - NetIncome) / PBT`. A fallback of 22% (Swedish corporate tax) is used when:
- Data is missing
- The company has losses (tax is meaningless)
- The implicit rate falls outside 5%–50% (likely contaminated by minority interests or extraordinary items)

The fallback is tracked via `TaxEstimationUsedFallback` so the UI can display a transparency warning.

**Invested Capital priority:**
1. `Equity + Net Debt` — most accurate
2. `Total Assets - Cash - Current Liabilities` — fallback when Net Debt is missing
3. `Total Assets - Cash` — simplified fallback (may overstate invested capital)

**Sanity check:** ROIC must fall between -100% and +200%. Values outside this range indicate data errors (e.g., negative invested capital in biotech companies with large cash reserves and small equity) and are set to null.

### 1.4 CAGR (Compound Annual Growth Rate)

**Formula:**
```
CAGR = (EndValue / StartValue)^(1 / years) - 1
```

**Why actual year difference, not data point count?** If a company has data for 2020, 2022, and 2024, the growth happened over 4 years (2020→2024), not 2. Using data point count would overstate growth.

Unreliable CAGR (< 3 data points or < 3 year span) contributes half points to the FA Score. This prevents a company with only 2 years of data from receiving the same growth credit as one with a proven 5-year track record.

**Clamping:** CAGR is capped at +500% and floored at -99% to prevent nonsensical values from dominating the score.

### 1.5 Lumpy Revenue Detection

Some companies (biotech, licensing, project-based) have highly irregular revenue patterns. Standard margin and growth analysis is unreliable for these companies.

**Detection:** Coefficient of Variation (CV) of quarterly revenues: `CV = StdDev / Mean`. CV > 1.5 (quarterly) or > 1.0 (yearly) = lumpy.

**Why this matters for scoring:** Margin points are halved and P/E bonus is skipped. A biotech with one milestone payment of 500M followed by three quarters of 2M has a meaningless 98% operating margin. Halving the margin score prevents this from inflating FA Score.

### 1.6 Earnings Quality Check

Compares Free Cash Flow to EBIT. If FCF < 50% of EBIT, the earnings quality flag is raised.

**Why?** A company can report strong operating income while burning cash (heavy capex, aggressive revenue recognition, one-time gains). The -3 FA Score penalty catches this.

### 1.7 Trend Analysis

Each trend metric checks whether ≥60% of year-over-year comparisons show improvement.

**Why 60%?** A threshold of 50% would pass any company that merely didn't decline. 60% ensures a majority of years show genuine improvement while allowing for one or two bad years in a 5-year window.

### 1.8 FA Score Design Choices

The score is intentionally capped at **50** (not 100) because it contributes only one dimension of the combined signal. This gives TA equal weight without inflating fundamentals' influence on the final recommendation.

**Profitability (0–20p)** receives the most weight because it is the strongest predictor of long-term returns. Growth (0–10p) is weighted less because it is inherently less reliable — fast-growing companies frequently revert to the mean.

**Debt deductions outweigh bonuses** (-7 to +8p) because excessive debt destroys value asymmetrically: the downside of bankruptcy risk exceeds the upside of moderate leverage.

**PEG ratio** (PEG < 1.0 = +2p, PEG > 3.0 = -1p) prevents the valuation section from unfairly penalizing fast-growing companies with high P/E ratios.

For exact score thresholds and point breakdowns, see `analysis-rules.md` § 1.

### 1.9 Sector-Adjusted Scoring

The universal FA Score uses the same thresholds for a bank (P/E 10 is normal) and a SaaS company (P/E 40 is normal). The sector-adjusted variant overrides thresholds per `SectorType`.

**Why sector adjustment?** Without it, every bank receives valuation bonuses (low P/E) and every tech company receives valuation penalties (high P/E), regardless of whether those valuations are normal for their sector.

For per-sector threshold details, see `analysis-rules.md` § 2.

---

## 2. Technical Analysis

### 2.1 Indicator Choices

The technical engine (`BorsdataTechnicalEngineHelper.Build()`) requires ≥200 candles of price data. Indicators were chosen for the Weinstein stage model adapted to swing trading:

**Moving Averages (SMA40, SMA200, EMA40):**
- SMA40 represents the medium-term institutional trend (~2 months)
- SMA200 is the most watched long-term trend line (~10 months)
- EMA40 reacts faster than SMA40 (heavier weight on recent prices), better for timing swing entries
- Slope is measured over 5 days (not 1) for stability

**Why SMA and not just EMA?** SMA200 is the industry standard that institutions watch. Using EMA200 would give different levels than what the market reacts to. EMA40 is provided alongside SMA40 as a faster alternative for entry timing.

**RSI (Wilder's smoothing, 14 days):**
Wilder's RSI uses exponential smoothing instead of simple averaging. This matches every major trading platform (TradingView, MetaTrader, Bloomberg) and avoids the "falling off the window" effect where a large price move suddenly drops out of a simple average.

**ATR (Average True Range, 14 days):**
Measures volatility in price units. Used for dynamic stop-loss, dynamic target, and risk assessment.

**Why ATR over standard deviation?** ATR accounts for gaps (price jumps between sessions) via the True Range formula: `max(High-Low, |High-PrevClose|, |Low-PrevClose|)`. Standard deviation of closes misses intraday range and gaps.

**OBV (On-Balance Volume):**
Tracks institutional accumulation/distribution by adding volume on up-days and subtracting on down-days. Uses up to 120 days (split into two halves) to detect slow institutional positioning.

**Why 120 days instead of 40?** Large institutional investors build positions gradually over weeks to months. A 40-day window can miss the start of accumulation. 120 days captures the full pattern.

### 2.2 Stage Classification Design

Stan Weinstein's original model uses 30-week MA (≈150 days). This implementation uses MA40 (short-term) and MA200 (long-term) which is the standard institutional setup on the Swedish market. The combination of both MAs plus their relative position gives a clean four-state classification.

For exact stage conditions, see `analysis-rules.md` § 3.

### 2.3 TA Score Design Choices

**Trend structure (40p)** receives the most weight because without a trend, swing trading fails. This single category determines whether the stock is tradeable at all.

**RSI gradient scoring** (8p): Instead of a binary "in range = 8p, out = 0p", the gradient awards 8p → 5p → 2p for progressively wider zones. This prevents a stock with RSI 41 from scoring 8p while RSI 39 scores 0p. The transition is now smooth.

**Volume (15p)** is the third-largest component because volume confirms price moves. A breakout on low volume is unreliable; a breakout on 150%+ volume is institutional commitment.

For exact score component breakdowns, see `analysis-rules.md` § 3.

### 2.4 Risk Score Design Choices

The risk score (0–100, higher = more risky) aggregates multiple risk factors to give a single "how dangerous is this entry?" number.

**Volatility measurement** uses standard deviation of **daily returns**, not of price levels. A stock priced at 1000 SEK naturally has a larger price standard deviation than one at 10 SEK, but that doesn't mean it is more volatile. Daily returns normalize this.

**Why asymmetric weighting?** Structural damage (broken trend, 0–25p) and volatility (0–30p) dominate because they represent regime-level risk. RSI extremes (0–20p) and momentum (0–15p) are lower because they can reverse quickly.

For exact risk factor breakdowns, see `analysis-rules.md` § 3.

---

## 3. Signal Engine

### 3.1 Combined Score Formula

```
Combined = (FAScore / 50 × 40) + (TAScore / 100 × 40) + (20 - RiskScore / 100 × 20)
```

FA contributes 40%, TA contributes 40%, inverted risk contributes 20%. This makes a perfect FA score (50/50) and a perfect TA score (100/100) equally important, with risk acting as a penalty.

### 3.2 Signal Design Philosophy

The 9-step decision process (see `analysis-rules.md` § 4) follows these design principles:

**Momentum Override** exists because strong trends with high RSI are historically profitable, even though classical analysis says "overbought = sell". The override requires TA ≥ 85, RSI 70–85, momentum > 3%, and FA ≥ 15 — a very high bar that only triggers during exceptional breakouts.

**Hysteresis on gates** prevents signal flicker. Without hysteresis, a stock hovering around the R/R threshold would alternate between KÖP and BEVAKA on consecutive days. The block/release gap (e.g., R/R blocks at 1.8, releases at 2.0) creates a dead zone where the previous state is maintained.

**Price above MA200 is mandatory** for any buy signal because the Weinstein model treats the 200-day MA as the definitive long-term trend divider. Below it, the stock is statistically more likely to continue falling.

### 3.3 Risk/Reward Calculation

**Stop-loss:** `max(MA40 × 0.97, CurrentPrice - 2×ATR14)`. The MA-based stop provides a structural floor; the ATR-based stop adapts to the stock's actual volatility. The higher of the two is used (= tighter stop).

**Target:** `CurrentPrice + 3×ATR14` (fallback: +20% if no ATR). The 3:2 ATR asymmetry (3× up, 2× down) ensures a minimum 1.5:1 R/R even for volatile stocks.

**Why flag targets outside 10–30%?** A 3× ATR target on a very volatile stock might produce a +50% target, which is unrealistic for swing trading. Flagging it alerts the user to use manual judgment.

### 3.4 Volume Modifier Logic

Volume modifiers run **after** all gates, because volume should confirm a signal but never be the sole reason for one. Breakout volume can upgrade Buy → StrongBuy, but distribution volume only adds a warning (never blocks).

---

## 4. Position Advisor

### 4.1 Close-Price High-Watermark

The trailing stop uses the highest **close** price since buy date, not the highest intraday high. This prevents illiquid stocks with occasional large wicks (spikes) from setting unrealistically high watermarks that immediately trigger the stop on the next normal close.

### 4.2 Minimum Bars Gate (10 bars)

Trailing stop is inactive until ≥10 bars exist after the buy date. New positions need time to establish — triggering a trailing stop on day 2 because of a normal pullback would defeat the purpose of swing trading.

### 4.3 Sideways Market Adjustment

When MA40 < MA200 (trend broken), the scale-out policy raises its thresholds: profit trigger goes from 20% → 30%, warning trigger from 20 → 40. This makes it harder to trigger a sell in a sideways/uncertain market, avoiding premature exits on noise.

**Why not just use the same thresholds?** In a strong uptrend (MA40 > MA200), a 20% profit with emerging warnings is a reasonable time to take partial profit. In a broken trend, the same signals might just be noise — the stock has been choppy but hasn't actually broken down yet.

### 4.4 MA200 Break Confirmation

Rather than selling immediately when price drops below MA200, the system requires 2–3 consecutive closes below it. Single-day dips below MA200 are common and frequently reverse. Requiring consecutive closes filters out false breakdowns.

The confirmation threshold adapts: 3 closes required when data is uncertain or warnings are high (more conservative), 2 closes in normal conditions.

### 4.5 Warning Score Design

Warning scores are additive (not multiplicative) so that each signal contributes independently. The maximum theoretical score is 120 (all 9 flags triggered), but scores above 50 are classified as KRITISK.

**Why different point values?** Low-severity flags (MA40 flattening, momentum diverging) get 5 points because they are early, ambiguous signals. Medium-severity flags (price below MA40, distribution) get 10–15 points because they indicate structural weakening. High-severity flags (death cross imminent, price below MA200) get 25 points because they indicate potential regime change.

### 4.6 Position Sizing Philosophy

The position sizer uses a risk-based approach: determine how much money you can lose (max risk amount), divide by risk per share (price - stop), and that gives you the number of shares.

**Risk adjustment by risk score:** High-risk stocks (score ≥ 60) get only 50% of the normal risk budget. This automatically reduces position size for volatile or structurally weak stocks.

**25% portfolio hard cap** exists because even the best risk-adjusted position shouldn't dominate the portfolio. Concentration risk kills returns when the thesis is wrong.

---

## 5. Data Quality Philosophy

The system follows a principle of **transparency over precision**:

- When data is ambiguous (ROIC in the 1.0–2.0 zone), the value is set to null and flagged — never guessed
- When a calculation uses a fallback (22% tax rate), the fallback is tracked and displayed
- When CAGR data is thin (<3 years), the points are halved — not zeroed
- When FCF goes from positive to negative, it is flagged as a transition — not hidden

This allows the user (and the downstream AI analysis in the PDF) to make informed decisions about how much weight to give each metric.

---

## 6. Relative Strength vs Index

The `CalculateRelativeStrength()` method computes how a stock performs relative to its market index over a lookback period (default 20 days):

```
RS = (stock return over period) - (index return over period)
```

A positive RS means the stock is outperforming the index. The RS-line trend (5-day) indicates whether outperformance is accelerating or fading.

**Why relative strength matters:** In the Weinstein model, a stock in Stage 2 with a rising RS-line is a higher-conviction buy than one with a falling RS-line. The stock may be in a technical uptrend, but if it is lagging the broader market, institutional rotation may be moving elsewhere.
