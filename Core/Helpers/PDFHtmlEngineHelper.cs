using System.Globalization;
using System.Text;
using System.Text.Json;
using Core.Enums;
using Core.Models;
using Core.Models.ResponseModel;

namespace Core.Helpers;

public static class PdfHtmlBuilder
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Build(string company, FundamentalModel f, TechnicalIndicatorsModel t, BorsdataReportResponse reports, BorsdataKpiResponse kpi, BorsdataStockPriceResponse prices, ShortEntry? shorts = null, int? insId = null, string? ticker = null, string? branch = null, string? sector = null, string? market = null, DividendCalendarItem? nextDividend = null, ReportCalendarItem? nextReport = null, List<InsiderEntry>? insiders = null)
    {
        var sb = new StringBuilder();

        sb.Append(@"
<html>
<head>
<meta charset='UTF-8'>
<style>
    body { font-family: Arial; font-size: 12px; line-height: 1.3; }
    h1 { color: #0D3C55; margin-bottom: 5px; font-size: 24px; }
    h2 { margin-top: 20px; border-bottom: 2px solid #2196F3; padding-bottom: 3px; color: #1976D2; font-size: 16px; }
    .ai-section { background: #E3F2FD; border: 3px solid #2196F3; padding: 15px; margin: 15px 0; border-radius: 5px; page-break-inside: avoid; }
    .signal-box { background: #4CAF50; color: white; padding: 12px; border-radius: 5px; text-align: center; font-size: 20px; font-weight: bold; margin: 15px 0; page-break-inside: avoid; }
    .signal-box.wait { background: #FF9800; }
    .signal-box.sell { background: #F44336; }
    .json-box { background: #F5F5F5; border: 1px solid #9E9E9E; padding: 10px; font-family: 'Courier New', monospace; font-size: 11px; white-space: pre-wrap; margin: 10px 0; page-break-inside: avoid; }
    table { width: 100%; border-collapse: collapse; margin: 10px 0; font-size: 11px; }
    th, td { border: 1px solid #ddd; padding: 4px 6px; text-align: left; }
    th { background: #E3F2FD; font-weight: bold; color: #1976D2; }
    .compact-table td:first-child { font-weight: bold; width: 35%; background: #FAFAFA; }
    .formula-table td:first-child { font-family: 'Courier New', monospace; font-weight: bold; width: 25%; }
    .good { color: #4CAF50; font-weight: bold; }
    .bad { color: #F44336; font-weight: bold; }
    .neutral { color: #FF9800; font-weight: bold; }
    @media print { .ai-section { page-break-inside: avoid; } .signal-box { page-break-inside: avoid; } h2 { page-break-after: avoid; } }
</style>
</head>
<body>
");

        var lastPrice = prices?.StockPricesList?.LastOrDefault()?.C ?? 0m;
        string signalStatus = DetermineMainSignalStatus(f, t);
        string signalClass = signalStatus.Contains("KOP", StringComparison.OrdinalIgnoreCase) || signalStatus.Contains("KÖP", StringComparison.OrdinalIgnoreCase) ? "signal-box" : signalStatus.StartsWith("SÄLJ", StringComparison.OrdinalIgnoreCase) ? "signal-box sell" : "signal-box wait";

        sb.Append($@"
<div class='ai-section'>
<h1>AI ANALYSIS ASSIGNMENT: {company}</h1>

<p><strong>Role:</strong> You are an experienced equity analyst specializing in Swedish stocks.
I do <strong>swing/long-term trading</strong> (weeks to months) and have analyzed <strong>{company}</strong> ({ticker ?? "N/A"}) with my quantitative system.
Below is all the data — your task is to <strong>complement with qualitative analysis</strong> and provide an independent assessment.</p>

<p><strong style='color: #D32F2F;'>INTERPRETATION RULES (READ FIRST):</strong></p>
<ul style='margin: 10px 0; padding-left: 20px; background: #FFF3E0; padding: 10px; border-radius: 5px;'>
<li>All signals and scores come from the <strong>same calculation engine</strong> — the PDF does not add its own signals</li>
<li>Fields ending in <code>Percent</code> = already in percent (27.4 = 27.4%)</li>
<li>Fields ending in <code>Ratio</code> = decimal form (0.274 = 27.4%)</li>
<li><code>SignalText</code> and <code>Reasoning</code> in the Entry Analysis section are the engine's primary decision</li>
<li>R/R ≥ 1.5:1 = good entry, R/R &lt; 1.5:1 = weak entry</li>
<li>Check the <strong>DataQuality</strong> section — flags like LumpyRevenue or KpiUnitAmbiguous reduce data reliability</li>
</ul>

<p><strong>STEP-BY-STEP ASSIGNMENT:</strong></p>
<ol style='margin: 10px 0; padding-left: 20px;'>

<li><strong>READ</strong> all data in this document (JSON + tables). Pay special attention to:
   <ul style='margin: 5px 0;'>
   <li>Entry Analysis: SignalText, Reasoning, R/R, Stop/Target</li>
   <li>DataQuality flags: are there warnings that affect reliability?</li>
   <li>Trends: is Revenue/EBIT/FCF growing? Are margins improving?</li>
   <li>Insider trading: net buy or sell in the last 90 days?</li>
   </ul>
</li>

<li><strong>SEARCH</strong> for current external information:
   <ul style='margin: 5px 0;'>
   <li><code>{ticker ?? company} latest news</code></li>
   <li><code>{ticker ?? company} analyst recommendations</code></li>
   <li><code>{ticker ?? company} quarterly report</code></li>
   <li><code>{branch ?? sector ?? "N/A"} industry trends {DateTime.Now.Year}</code></li>
   </ul>
</li>

<li><strong>ANALYZE</strong> using this framework:
   <ul style='margin: 5px 0;'>
   <li><strong>Signal validation:</strong> Is the engine's signal reasonable? Do FA + TA agree, or is there a conflict?</li>
   <li><strong>Qualitative dimension:</strong> Competitive advantages? Management? Market trends? (things my quantitative engine cannot measure)</li>
   <li><strong>Timing:</strong> Earnings report near? Stretched above MA40? Better to wait for a pullback?</li>
   <li><strong>Risks I may have missed:</strong> Regulatory risk? New competitive threat? Macro headwinds?</li>
   <li><strong>Sector context:</strong> How does {company} perform relative to peers in {branch ?? sector ?? "the same industry"}?</li>
   </ul>
</li>

<li><strong>ASSESS DATA QUALITY:</strong> If any of these flags are active, explain how it affects your assessment:
   <ul style='margin: 5px 0;'>
   <li><code>LumpyRevenue</code> = irregular revenue (biotech/licensing) — margins and CAGR are unreliable</li>
   <li><code>EarningsQualityWarning</code> = cash flow does not match reported earnings</li>
   <li><code>KpiUnitAmbiguous</code> = ROIC/ROE value in gray zone, may be incorrect</li>
   <li><code>TaxFallbackUsed</code> = ROIC calculated with standard tax rate 22% instead of actual</li>
   <li><code>CagrReliable = false</code> = growth data based on too few data points</li>
   </ul>
</li>

<li><strong>PROVIDE YOUR CONCLUSION</strong> using the format below.</li>
</ol>

<p><strong>RESPONSE FORMAT:</strong></p>
<table class='compact-table' style='margin: 10px 0;'>
<tr><td style='width: 30%;'><strong>Recommendation</strong></td><td>BUY / BUY ON PULLBACK / WATCH / HOLD / AVOID</td></tr>
<tr><td><strong>Confidence</strong></td><td>1–10 (with brief justification)</td></tr>
<tr><td><strong>Timing</strong></td><td>NOW / After earnings / At pullback to [level] / At breakout above [level]</td></tr>
<tr><td><strong>Signal Validation</strong></td><td>Do you agree with the engine's signal? Why / why not?</td></tr>
<tr><td><strong>Strengths</strong></td><td>Top 3 (preferably one qualitative that the engine cannot capture)</td></tr>
<tr><td><strong>Risks</strong></td><td>Top 3 (preferably one that requires external research)</td></tr>
<tr><td><strong>Price Target (6–12 mo)</strong></td><td>X–Y SEK (based on what?)</td></tr>
<tr><td><strong>Stop-Loss Level</strong></td><td>X SEK (do you agree with the engine's suggestion?)</td></tr>
<tr><td><strong>Data Quality</strong></td><td>Does any flag affect your assessment? Which one and how?</td></tr>
</table>

<p style='background: #E8F5E9; padding: 8px; border-radius: 5px; margin-top: 10px;'>
<strong>Remember:</strong> My engine measures quantitative factors (KPIs, trends, technical signals).
Your unique contribution is the <strong>qualitative dimension</strong> — the company's competitive position, management, industry dynamics,
news flow, and things that numbers cannot capture. Do not hesitate to <strong>disagree with my signal</strong> if you find
qualitative reasons that outweigh it.
</p>
</div>
<div class='{signalClass}'>ENGINE SIGNAL: {signalStatus}</div>
");

        // ===== SECTION 2: METADATA & JSON =====
        sb.Append($@"
<h2>COMPANY DATA &amp; METADATA</h2>
<table class='compact-table'>
<tr><td>Company</td><td>{company}</td></tr>
<tr><td>Ticker</td><td>{ticker ?? "N/A"}</td></tr>
<tr><td>InsId (Borsdata)</td><td>{insId?.ToString() ?? "N/A"}</td></tr>
<tr><td>Industry</td><td>{branch ?? "N/A"}</td></tr>
<tr><td>Sector</td><td>{sector ?? "N/A"}</td></tr>
<tr><td>Market</td><td>{market ?? "N/A"}</td></tr>
<tr><td>Analysis Date</td><td>{DateTime.Now:yyyy-MM-dd}</td></tr>
<tr><td>Last Price</td><td>{lastPrice.ToString("0.00", Inv)} SEK</td></tr>
</table>
");

        var structuredData = BuildStructuredDataFixed(company, f, t, insId, ticker, branch, sector, market, nextReport, nextDividend, shorts, lastPrice, insiders);
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        string jsonData = JsonSerializer.Serialize(structuredData, jsonOptions);

        sb.Append($@"
<h2>STRUCTURED DATA (JSON)</h2>
<p><em>Machine-readable structured data — all calculated values in one block.</em></p>
<div class='json-box'>{jsonData}</div>
");

        // ===== SECTION 3: MY ANALYSIS & DECISION =====
        sb.Append($@"
<h2>MY ANALYSIS &amp; DECISION</h2>
<table class='compact-table'>
<tr><td>Signal</td><td class='{(signalStatus.StartsWith("KÖP", StringComparison.OrdinalIgnoreCase) ? "good" : signalStatus.StartsWith("SÄLJ", StringComparison.OrdinalIgnoreCase) ? "bad" : "neutral")}'>{signalStatus}</td></tr>
<tr><td>FA Score</td><td>{f.FAScore}/50 - {f.FASignal}</td></tr>
<tr><td>TA Score</td><td>{t.TAScore}/100</td></tr>
<tr><td>Risk Score</td><td>{t.RiskScore}/100 - {t.RiskLevel}</td></tr>
<tr><td>Stage</td><td>{t.Stage}</td></tr>
<tr><td>Swing Type</td><td>{t.SwingType}</td></tr>
</table>
");

        // ===== Calendar =====
        if (nextReport != null || nextDividend != null)
        {
            sb.Append("<h2>CALENDAR EVENTS</h2><table class='compact-table'>");

            if (nextReport?.ReportDate != null)
            {
                var daysToReport = (nextReport.ReportDate.Value - DateTime.Today).Days;
                string warning = daysToReport <= 3 ? "VERY CLOSE - AVOID BUY" :
                                daysToReport <= 7 ? "CLOSE - BE CAREFUL" :
                                daysToReport <= 14 ? "Consider waiting" : "OK";

                sb.Append($"<tr><td>Next Report</td><td>{nextReport.ReportDate:yyyy-MM-dd} ({daysToReport} days) <strong>{warning}</strong></td></tr>");
                sb.Append($"<tr><td>Report Type</td><td>{nextReport.ReportTypeName}</td></tr>");
            }

            if (nextDividend?.ExDate != null)
            {
                var daysToEx = (nextDividend.ExDate.Value - DateTime.Today).Days;
                decimal yieldPercent = nextDividend.Dividend.HasValue && lastPrice > 0 ? (nextDividend.Dividend.Value / lastPrice * 100m) : 0m;

                sb.Append($"<tr><td>Ex-Date (Dividend)</td><td>{nextDividend.ExDate:yyyy-MM-dd} ({daysToEx} days)</td></tr>");
                sb.Append($"<tr><td>Dividend</td><td>{nextDividend.Dividend.GetValueOrDefault().ToString("0.00", Inv)} SEK ({yieldPercent.ToString("0.00", Inv)}%)</td></tr>");

                if (nextDividend.PaymentDate != null)
                    sb.Append($"<tr><td>Payment Date</td><td>{nextDividend.PaymentDate:yyyy-MM-dd}</td></tr>");
            }

            sb.Append("</table>");
        }

        sb.Append(@"
<h2>SCORING MODELS</h2>
<p><em>How FA/TA scores are calculated. Use this to validate whether the signal is reasonable.</em></p>

<h3>Fundamental Analysis (FA Score 0–50)</h3>
<table class='formula-table'>
<tr><th>Component</th><th>Logic</th><th>Points</th></tr>
<tr><td>Profitability</td><td>ROIC (&gt;15% = 12p, &gt;10% = 8p, &gt;5% = 4p), OpMargin (&gt;15% = 4p), NetMargin (&gt;10% = 4p). <em>Halved if LumpyRevenue.</em></td><td>0–20p</td></tr>
<tr><td>Growth</td><td>Revenue CAGR (&gt;10% = 4p), EPS CAGR (&gt;10% = 4p), FCF CAGR (&gt;0 = 2p). <em>Halved if unreliable data.</em></td><td>0–10p</td></tr>
<tr><td>Trends</td><td>Revenue&#8593; (3p), EBIT&#8593; (3p), FCF&#8593; (2p), Margin improvement (2p). Requires ≥60% of years.</td><td>0–10p</td></tr>
<tr><td>Debt</td><td>D/E &lt;0.5 (+4p), &gt;2.0 (-4p). Equity Ratio &gt;40% (+2p), &lt;10% (-4p). NetDebt/EBITDA &lt;1 (+2p), &gt;4 (-3p).</td><td>-7 to +8p</td></tr>
<tr><td>Valuation</td><td>P/E &gt;50 (-4p), &gt;30 (-2p), &lt;15 (+2p). P/B &gt;10 (-2p). EV/EBIT &lt;10 (+2p), &gt;25 (-2p). PEG &lt;1 (+2p), &gt;3 (-1p). <em>P/E bonus skipped if LumpyRevenue.</em></td><td>-8 to +6p</td></tr>
<tr><td>Dividend</td><td>Yield 2–8% = +2p</td><td>0–2p</td></tr>
<tr><td>Earnings Quality</td><td>FCF &lt; 50% of EBIT = -3p</td><td>0 to -3p</td></tr>
</table>

<h3>Technical Analysis (TA Score 0–100)</h3>
<table class='formula-table'>
<tr><th>Component</th><th>Logic</th><th>Points</th></tr>
<tr><td>Trend</td><td>Price &gt; MA40 (13p), Price &gt; MA200 (13p), MA40 &gt; MA200 (14p)</td><td>0–40p</td></tr>
<tr><td>Slope</td><td>MA40 trending up (8p), MA200 trending up (4p)</td><td>0–12p</td></tr>
<tr><td>Momentum</td><td>Momentum &gt; 0 (8p), Momentum &gt; 5% (5p)</td><td>0–13p</td></tr>
<tr><td>RSI</td><td>RSI 45–65 (8p), 40–70 (5p), 35–75 (2p)</td><td>0–8p</td></tr>
<tr><td>Confirmation</td><td>Golden Cross (4p), 2-day trend above MA40 (8p)</td><td>0–12p</td></tr>
<tr><td>Volume</td><td>Breakout +5p, OBV up +5p, Normal/High +3p, Distribution -5p, OBV divergence -3p, Low volume -3p</td><td>-5 to +15p</td></tr>
</table>

<h3>Key Formulas</h3>
<table class='formula-table'>
<tr><th>Metric</th><th>Formula</th></tr>
<tr><td>ROIC</td><td>NOPAT / Invested Capital<br><small>NOPAT = EBIT × (1 - tax rate)<br>Invested Capital = Equity + Net Debt (primary), or Total Assets - Cash - Current Liabilities (fallback)</small></td></tr>
<tr><td>CAGR</td><td>(End Value / Start Value)^(1 / actual years) - 1<br><small>Uses actual year difference, not data point count. Unreliable if &lt;3 data points or &lt;3 year span.</small></td></tr>
<tr><td>RSI (Wilder)</td><td>100 - (100 / (1 + RS))<br><small>RS = exponentially smoothed average gain / loss (14 days)</small></td></tr>
<tr><td>ATR</td><td>Average of True Range over last 14 days<br><small>True Range = max(High-Low, |High-PrevClose|, |Low-PrevClose|)</small></td></tr>
</table>
");

        // ===== SECTION 5: FUNDAMENTAL DATA =====
        sb.Append(@"
<h2>FUNDAMENTAL DATA</h2>
<table class='compact-table'>
<tr><td>P/E</td><td>" + Format(f.PE) + @"</td></tr>
<tr><td>P/B</td><td>" + Format(f.PB) + @"</td></tr>
<tr><td>P/S</td><td>" + Format(f.PS) + @"</td></tr>
<tr><td>ROE</td><td>" + PercentKpi(f.ROE) + @"</td></tr>
<tr><td>ROIC (KPI)</td><td>" + PercentKpi(f.ROICFromKpi) + @"</td></tr>
<tr><td>ROIC (calculated)</td><td>" + PercentRatio(f.ROIC) + @"</td></tr>
<tr><td>Debt/Equity</td><td>" + Format(f.DebtToEquity) + @"</td></tr>
<tr><td>Equity Ratio</td><td>" + PercentKpi(f.EquityRatio) + @"</td></tr>
<tr><td>Operating Margin</td><td>" + PercentRatio(f.OperatingMargin) + @"</td></tr>
<tr><td>Net Margin</td><td>" + PercentRatio(f.NetMargin) + @"</td></tr>
<tr><td>Revenue CAGR</td><td>" + PercentRatio(f.RevenueCAGR) + CagrQualityBadge(f.RevenueCagrQuality) + @"</td></tr>
<tr><td>EPS CAGR</td><td>" + PercentRatio(f.EPSCAGR) + CagrQualityBadge(f.EpsCagrQuality) + @"</td></tr>
<tr><td>FCF CAGR</td><td>" + PercentRatio(f.FcfCAGR) + CagrQualityBadge(f.FcfCagrQuality) + @"</td></tr>
<tr><td>Dividend Yield</td><td>" + PercentKpi(f.DividendYield) + @"</td></tr>
<tr><td>Dividend Payout</td><td>" + PercentKpi(f.DividendPayout) + @"</td></tr>
<tr><td>Revenue Trend</td><td>" + Bool(f.Trend?.RevenueGrowing) + @"</td></tr>
<tr><td>EBIT Trend</td><td>" + Bool(f.Trend?.EBITGrowing) + @"</td></tr>
<tr><td>FCF Trend</td><td>" + Bool(f.Trend?.FCFGrowing) + @"</td></tr>
<tr><td>Margin Trend</td><td>" + Bool(f.Trend?.MarginImproving) + @"</td></tr>
</table>

<h2>DATA QUALITY &amp; AUDIT FLAGS</h2>
<p><em>These flags indicate potential issues with underlying data.</em></p>
<table class='compact-table'>
<tr><td>ROIC Status</td><td>" + FormatRoicStatus(f.RoicUsabilityStatus) + @"</td></tr>
<tr><td>Tax Fallback Used</td><td>" + Bool(f.TaxEstimationUsedFallback) + @"</td></tr>
<tr><td>Fallback Reason</td><td>" + (f.TaxFallbackReason ?? "-") + @"</td></tr>
<tr><td>KPI Unit Ambiguity</td><td>" + Bool(f.KpiUnitAmbiguous) + @" <small>(ROIC/ROE in gray zone 1.0–2.0)</small></td></tr>
<tr><td>KPI Out-of-Range</td><td>" + Bool(f.KpiOutOfRange) + @" <small>(unreasonable values)</small></td></tr>
<tr><td>Lumpy Revenue</td><td>" + Bool(f.LumpyRevenue) + (f.RevenueVolatility.HasValue ? $" <small>(CV: {f.RevenueVolatility.Value:F2})</small>" : "") + @"</td></tr>
<tr><td>Negative FCF Transition</td><td>" + Bool(f.NegativeFcfTransition) + @" <small>(FCF + to -)</small></td></tr>
<tr><td>Earnings Quality Warning</td><td>" + Bool(f.EarningsQualityWarning) + @" <small>(FCF &lt;&lt; EBIT)</small></td></tr>
</table>
");

        // ===== SECTION 6: TECHNICAL DATA =====
        sb.Append($@"
<h2>TECHNICAL DATA</h2>
<table class='compact-table'>
<tr><td>Last Price</td><td>{lastPrice.ToString("0.00", Inv)} SEK</td></tr>
<tr><td>MA40</td><td>{t.MA40.ToString("0.00", Inv)} SEK</td></tr>
<tr><td>MA200</td><td>{t.MA200.ToString("0.00", Inv)} SEK</td></tr>
<tr><td>Distance to MA40</td><td>{t.DistanceToMA40Percent.ToString("+0.0;-0.0;0", Inv)}%{(t.ExtendedAboveMA40 ? " STRETCHED" : "")}</td></tr>
<tr><td>Distance to MA200</td><td>{t.DistanceToMA200Percent.ToString("+0.0;-0.0;0", Inv)}%</td></tr>
<tr><td>ATR14</td><td>{t.ATR14.ToString("0.00", Inv)} ({t.ATRPercent.ToString("0.0", Inv)}%)</td></tr>
<tr><td>Price &gt; MA40</td><td>{Bool(t.PriceAboveMA40)}</td></tr>
<tr><td>Price &gt; MA200</td><td>{Bool(t.PriceAboveMA200)}</td></tr>
<tr><td>MA40 &gt; MA200</td><td>{Bool(t.MA40AboveMA200)}</td></tr>
<tr><td>MA40 Trending Up</td><td>{Bool(t.MA40TrendingUp)}</td></tr>
<tr><td>MA200 Trending Up</td><td>{Bool(t.MA200TrendingUp)}</td></tr>
<tr><td>Golden Cross</td><td>{Bool(t.GoldenCross)}</td></tr>
<tr><td>Death Cross</td><td>{Bool(t.DeathCross)}</td></tr>
<tr><td>RSI14 (Wilder)</td><td>{t.Rsi14.ToString("0.0", Inv)}</td></tr>
<tr><td>Momentum 14d</td><td>{PercentRatio(t.Momentum14)}</td></tr>
<tr><td>2-Day Confirmation</td><td>{Bool(t.TwoDayTrendConfirmation)}</td></tr>
</table>

<h2>VOLUME ANALYSIS</h2>
<table class='compact-table'>
<tr><td>Volume Data Available</td><td>{Bool(t.VolumeDataAvailable)}</td></tr>
<tr><td>Volume Level</td><td>{t.VolumeLevel}</td></tr>
<tr><td>Volume Ratio</td><td>{t.VolumeRatio.ToString("0.00", Inv)}x</td></tr>
<tr><td>Volume Score</td><td>{t.VolumeScore}/15</td></tr>
<tr><td>Breakout Volume</td><td>{Bool(t.BreakoutVolume)}</td></tr>
<tr><td>Distribution Volume</td><td>{Bool(t.DistributionVolume)}</td></tr>
<tr><td>OBV Trending Up</td><td>{Bool(t.OBVTrendingUp)}</td></tr>
<tr><td>OBV Divergence</td><td>{Bool(t.OBVDivergence)}</td></tr>
<tr><td>Low Volume Warning</td><td>{Bool(t.LowVolumeWarning)}</td></tr>
</table>
");

        // ===== SECTION 6B: ENTRY ANALYSIS =====
        var signalResult = Core.Helpers.SignalEngineHelper.Calculate(f, t);

        sb.Append($@"
<h2>ENTRY ANALYSIS</h2>
<table class='compact-table'>
<tr><td>Signal</td><td class='{(signalResult.Signal == SignalType.StrongBuy || signalResult.Signal == SignalType.MomentumBuy || signalResult.Signal == SignalType.Buy ? "good" : signalResult.Signal == SignalType.Avoid ? "bad" : "neutral")}'><strong>{signalResult.SignalText}</strong></td></tr>
<tr><td>Reasoning</td><td>{signalResult.Reasoning}</td></tr>
<tr><td>Bullish Structure</td><td>{Bool(signalResult.IsBullishStructure)}</td></tr>
<tr><td>Momentum Override</td><td>{Bool(signalResult.IsMomentumOverride)}</td></tr>
</table>

<h3>Risk/Reward Analysis</h3>
<table class='compact-table'>
<tr><td>Suggested Stop-Loss</td><td>{(signalResult.SuggestedStop.HasValue ? signalResult.SuggestedStop.Value.ToString("0.00", Inv) + " SEK" : "N/A")}</td></tr>
<tr><td>Suggested Target</td><td>{(signalResult.SuggestedTarget.HasValue ? signalResult.SuggestedTarget.Value.ToString("0.00", Inv) + " SEK" : "N/A")}</td></tr>
<tr><td>Risk/Reward Ratio</td><td class='{(signalResult.RiskRewardRatio >= 1.5m ? "good" : signalResult.RiskRewardRatio >= 1.0m ? "neutral" : "bad")}'>{(signalResult.RiskRewardRatio.HasValue ? signalResult.RiskRewardRatio.Value.ToString("0.00", Inv) + ":1" : "N/A")}</td></tr>
</table>
<p><em>R/R ≥ 1.5:1 = Good entry. Stop based on ATR (2x) or MA40 (3% below). Target based on ATR (3x) within 10–30% range.</em></p>
");

        // ===== SECTION 7: RAW DATA =====
        var cutoffDate = DateTime.Now.AddDays(-30);
        var recentPrices = (prices?.StockPricesList ?? new List<StockPriceList>())
            .Select(p => (price: p, date: TryParse(p.D)))
            .Where(x => x.date.HasValue && x.date.Value >= cutoffDate)
            .OrderBy(x => x.date)
            .Select(x => x.price)
            .ToList();

        sb.Append($@"
<h2>PRICE DATA (Last 30 Days)</h2>
<p><em>Full ~2-year history is available in the structured data. Shown here is the last month for quick overview.</em></p>
<table style='font-size: 10px;'>
<tr><th>Date</th><th>Open</th><th>High</th><th>Low</th><th>Close</th></tr>
");

        foreach (var p in recentPrices.TakeLast(30))
            sb.Append($"<tr><td>{p.D}</td><td>{Format(p.O)}</td><td>{Format(p.H)}</td><td>{Format(p.L)}</td><td>{Format(p.C)}</td></tr>");

        sb.Append("</table>");

        sb.Append(@"
<h2>REPORTS (Last 2 Years)</h2>
<h3>Annual Reports</h3>
<table style='font-size: 10px;'>
<tr><th>Year</th><th>Revenue</th><th>EBIT</th><th>EPS</th><th>FCF</th></tr>
");

        var lastTwoYearsRep = (reports?.ReportsYear ?? new List<Report>())
            .Where(r => r.Year.HasValue)
            .OrderByDescending(r => r.Year)
            .Take(2)
            .ToList();

        foreach (var r in lastTwoYearsRep)
            sb.Append($"<tr><td>{r.Year}</td><td>{Format(r.Revenues)}</td><td>{Format(r.Operating_Income)}</td><td>{Format(r.Earnings_Per_Share)}</td><td>{Format(r.Free_Cash_Flow)}</td></tr>");

        sb.Append("</table><h3>Quarterly Reports (8 most recent)</h3><table style='font-size: 10px;'>");
        sb.Append("<tr><th>Year</th><th>Q</th><th>Revenue</th><th>EBIT</th><th>EPS</th><th>FCF</th></tr>");

        var recentQuarters = (reports?.ReportsQuarter ?? new List<Report>())
            .Where(r => r.Year.HasValue)
            .OrderByDescending(r => r.Year)
            .ThenByDescending(r => QuarterKey(r.Period))
            .Take(8)
            .ToList();

        foreach (var r in recentQuarters)
            sb.Append($"<tr><td>{r.Year}</td><td>{r.Period}</td><td>{Format(r.Revenues)}</td><td>{Format(r.Operating_Income)}</td><td>{Format(r.Earnings_Per_Share)}</td><td>{Format(r.Free_Cash_Flow)}</td></tr>");

        sb.Append("</table>");

        if (shorts != null)
        {
            sb.Append($@"
<h2>SHORT SELLING DATA</h2>
<table class='compact-table'>
<tr><td>Short Interest</td><td>{Math.Abs(shorts.ShortsProc ?? 0).ToString("0.00", Inv)}%</td></tr>
<tr><td>Number of Short Sellers</td><td>{shorts.ShortsHolders?.ToString(Inv) ?? "N/A"}</td></tr>
<tr><td>Trend 1 Month</td><td>{(shorts.Trend1m.HasValue ? shorts.Trend1m.Value.ToString("+0.0;-0.0;0", Inv) + "%" : "N/A")}</td></tr>
<tr><td>Trend 3 Months</td><td>{(shorts.Trend3m.HasValue ? shorts.Trend3m.Value.ToString("+0.0;-0.0;0", Inv) + "%" : "N/A")}</td></tr>
</table>
");
        }

        if (insiders != null && insiders.Count > 0)
        {
            var buys = insiders.Where(i => i.IsBuy).ToList();
            var sells = insiders.Where(i => i.IsSell).ToList();
            decimal totalBuyAmount = buys.Sum(i => i.Amount ?? 0);
            decimal totalSellAmount = sells.Sum(i => i.Amount ?? 0);

            string netSignal = totalBuyAmount > totalSellAmount ? "<span class='good'>NET BUY</span>" :
                               totalSellAmount > totalBuyAmount ? "<span class='bad'>NET SELL</span>" :
                               "<span class='neutral'>NEUTRAL</span>";

            sb.Append($@"
<h2>INSIDER TRADING (Last 90 Days)</h2>
<table class='compact-table'>
<tr><td>Transactions</td><td>{insiders.Count}</td></tr>
<tr><td>Buys</td><td>{buys.Count} ({totalBuyAmount.ToString("N0", Inv)} {insiders.FirstOrDefault()?.Currency ?? "SEK"})</td></tr>
<tr><td>Sells</td><td>{sells.Count} ({totalSellAmount.ToString("N0", Inv)} {insiders.FirstOrDefault()?.Currency ?? "SEK"})</td></tr>
<tr><td>Net</td><td>{netSignal}</td></tr>
</table>

<table style='font-size: 10px;'>
<tr><th>Date</th><th>Person</th><th>Role</th><th>Type</th><th>Volume</th><th>Price</th><th>Amount</th></tr>
");

            foreach (var i in insiders.Take(10))
            {
                string typeClass = i.IsBuy ? "good" : i.IsSell ? "bad" : "";

                sb.Append($"<tr><td>{i.FormattedDate}</td><td>{i.OwnerName ?? "-"}</td><td>{i.OwnerPosition ?? "-"}</td>");
                sb.Append($"<td class='{typeClass}'>{i.TransactionTypeName ?? "-"}</td>");
                sb.Append($"<td>{(i.Shares.HasValue ? i.Shares.Value.ToString("N0", Inv) : "-")}</td>");
                sb.Append($"<td>{Format(i.Price)}</td>");
                sb.Append($"<td>{(i.Amount.HasValue ? i.Amount.Value.ToString("N0", Inv) : "-")}</td></tr>");
            }

            sb.Append("</table>");
            if (insiders.Count > 10)
                sb.Append($"<p><em>Showing 10 of {insiders.Count} transactions.</em></p>");
        }
        else
        {
            sb.Append(@"
<h2>INSIDER TRADING (Last 90 Days)</h2>
<p><em>No insider trading reported in the last 90 days.</em></p>
");
        }

        sb.Append("</body></html>");
        return sb.ToString();
    }

    private static string DetermineMainSignalStatus(FundamentalModel f, TechnicalIndicatorsModel t)
    {
        var r = Core.Helpers.SignalEngineHelper.Calculate(f, t);
        if (r.Signal == SignalType.MomentumBuy)
            return "BUY - Momentum Override";
        return r.SignalText;
    }

    private static object BuildStructuredDataFixed(string company, FundamentalModel f, TechnicalIndicatorsModel t, int? insId, string? ticker, string? branch, string? sector, string? market, ReportCalendarItem? nextReport, DividendCalendarItem? nextDividend, ShortEntry? shorts, decimal lastPrice, List<InsiderEntry>? insiders = null)
    {
        decimal? RatioToPercent(decimal? ratio) => ratio.HasValue ? ratio.Value * 100m : null;

        return new
        {
            Company = company,
            InsId = insId,
            Ticker = ticker,
            Branch = branch,
            Sector = sector,
            Market = market,
            AnalysisDate = DateTime.Now.ToString("yyyy-MM-dd", Inv),
            LastPrice = lastPrice,

            Signal = new
            {
                Status = DetermineMainSignalStatus(f, t),
                FAScore = f.FAScore,
                TAScore = t.TAScore,
                RiskScore = t.RiskScore
            },

            Fundamentals = new
            {
                PE = f.PE, PB = f.PB, PS = f.PS,
                ROEPercent = f.ROE,
                ROICKpiPercent = f.ROICFromKpi,
                EquityRatioPercent = f.EquityRatio,
                DividendYieldPercent = f.DividendYield,
                DividendPayoutPercent = f.DividendPayout,
                ROICRatio = f.ROIC,
                ROICPercent = RatioToPercent(f.ROIC),
                OperatingMarginRatio = f.OperatingMargin,
                OperatingMarginPercent = RatioToPercent(f.OperatingMargin),
                NetMarginRatio = f.NetMargin,
                NetMarginPercent = RatioToPercent(f.NetMargin),
                RevenueCagrRatio = f.RevenueCAGR,
                RevenueCagrPercent = RatioToPercent(f.RevenueCAGR),
                EpsCagrRatio = f.EPSCAGR,
                EpsCagrPercent = RatioToPercent(f.EPSCAGR),
                FcfCagrRatio = f.FcfCAGR,
                FcfCagrPercent = RatioToPercent(f.FcfCAGR),
                DebtToEquity = f.DebtToEquity,
                NetDebtEbitda = f.NetDebtEBITDA
            },

            DataQuality = new
            {
                RoicStatus = f.RoicUsabilityStatus.ToString(),
                TaxFallbackUsed = f.TaxEstimationUsedFallback,
                TaxFallbackReason = f.TaxFallbackReason,
                KpiUnitAmbiguous = f.KpiUnitAmbiguous,
                KpiOutOfRange = f.KpiOutOfRange,
                LumpyRevenue = f.LumpyRevenue,
                RevenueVolatility = f.RevenueVolatility,
                NegativeFcfTransition = f.NegativeFcfTransition,
                EarningsQualityWarning = f.EarningsQualityWarning,
                RevenueCagrReliable = f.RevenueCagrQuality?.IsReliable,
                EpsCagrReliable = f.EpsCagrQuality?.IsReliable,
                FcfCagrReliable = f.FcfCagrQuality?.IsReliable
            },

            Technical = new
            {
                MA40 = t.MA40, MA200 = t.MA200, RSI14 = t.Rsi14, Stage = t.Stage,
                ATR14 = t.ATR14, ATRPercent = t.ATRPercent,
                DistanceToMA40Percent = t.DistanceToMA40Percent,
                DistanceToMA200Percent = t.DistanceToMA200Percent,
                ExtendedAboveMA40 = t.ExtendedAboveMA40,
                Momentum14Ratio = t.Momentum14,
                Momentum14Percent = RatioToPercent(t.Momentum14),
                PriceAboveMA40 = t.PriceAboveMA40,
                PriceAboveMA200 = t.PriceAboveMA200,
                MA40AboveMA200 = t.MA40AboveMA200,
                MA40TrendingUp = t.MA40TrendingUp,
                GoldenCross = t.GoldenCross,
                DeathCross = t.DeathCross
            },

            Volume = t.VolumeDataAvailable ? new
            {
                DataAvailable = t.VolumeDataAvailable,
                Level = t.VolumeLevel, Ratio = t.VolumeRatio, Score = t.VolumeScore,
                BreakoutVolume = t.BreakoutVolume, DistributionVolume = t.DistributionVolume,
                OBVTrendingUp = t.OBVTrendingUp, OBVDivergence = t.OBVDivergence,
                LowVolumeWarning = t.LowVolumeWarning
            } : null,

            Calendar = (nextReport != null || nextDividend != null) ? new
            {
                NextReport = nextReport?.ReportDate?.ToString("yyyy-MM-dd", Inv),
                DaysToReport = nextReport?.ReportDate != null ? (nextReport.ReportDate.Value - DateTime.Today).Days : (int?)null,
                NextDividendEx = nextDividend?.ExDate?.ToString("yyyy-MM-dd", Inv)
            } : null,

            Shorts = shorts != null ? new
            {
                Percentage = Math.Abs(shorts.ShortsProc ?? 0m),
                Trend1m = shorts.Trend1m
            } : null,

            Insiders = insiders != null && insiders.Count > 0 ? new
            {
                Count = insiders.Count,
                Buys = insiders.Count(i => i.IsBuy),
                Sells = insiders.Count(i => i.IsSell),
                NetSignal = insiders.Where(i => i.IsBuy).Sum(i => i.Amount ?? 0) >
                            insiders.Where(i => i.IsSell).Sum(i => i.Amount ?? 0)
                            ? "NET BUY" : "NET SELL",
                Recent = insiders.Take(5).Select(i => new { i.OwnerName, i.OwnerPosition, i.TransactionTypeName, i.FormattedDate, i.Amount }).ToList()
            } : null,

            EntryAnalysis = BuildEntryAnalysis(f, t)
        };
    }

    private static object BuildEntryAnalysis(FundamentalModel f, TechnicalIndicatorsModel t)
    {
        var result = Core.Helpers.SignalEngineHelper.Calculate(f, t);
        return new
        {
            SignalType = result.Signal.ToString(),
            SignalText = result.SignalText,
            Reasoning = result.Reasoning,
            IsBullishStructure = result.IsBullishStructure,
            IsMomentumOverride = result.IsMomentumOverride,
            IsStandardSignal = result.IsStandardSignal,
            HasSignal = result.HasSignal,
            SuggestedStop = result.SuggestedStop,
            SuggestedTarget = result.SuggestedTarget,
            RiskRewardRatio = result.RiskRewardRatio
        };
    }

    private static string Format(decimal? d) => d.HasValue ? d.Value.ToString("0.00", Inv) : "-";

    private static string PercentRatio(decimal? ratio) => ratio.HasValue ? (ratio.Value * 100m).ToString("0.0", Inv) + "%" : "-";

    private static string PercentKpi(decimal? ratio) => ratio.HasValue ? (ratio.Value * 100m).ToString("0.0", Inv) + "%" : "-";

    private static string Bool(bool? b)
    {
        if (b == true) return "<span class='good'>YES</span>";
        if (b == false) return "<span class='bad'>NO</span>";
        return "-";
    }

    private static string FormatRoicStatus(RoicStatus status) => status switch
    {
        RoicStatus.Reliable => "<span class='good'>Reliable (no fallback)</span>",
        RoicStatus.Fallback => "<span class='neutral'>Fallback (22% tax)</span>",
        RoicStatus.Unusable => "<span class='bad'>Unusable (null)</span>",
        _ => "-"
    };

    private static string CagrQualityBadge(CagrQuality? q)
    {
        if (q == null) return "";
        if (q.IsReliable) return $" <span class='good'><small>({q.DataPoints}pts, {q.YearSpan}yr)</small></span>";
        return $" <span class='neutral'><small>thin data ({q.DataPoints}pts, {q.YearSpan}yr)</small></span>";
    }

    private static DateTime? TryParse(string s)
    {
        if (DateTime.TryParse(s, Inv, DateTimeStyles.AssumeLocal, out var dt)) return dt;
        return null;
    }

    private static int QuarterKey(object? period)
    {
        var s = period?.ToString() ?? "";
        s = s.Trim().Replace("Q", "", StringComparison.OrdinalIgnoreCase);
        return int.TryParse(s, NumberStyles.Integer, Inv, out var q) ? q : 0;
    }
}
