using Core.Enums;
using Core.Helpers;
using Core.Models;
using System.Text;

namespace StockMarketForm
{
    public partial class PositionResultForm : Form
    {
        public PositionResultForm(PositionAnalysisModel analysis)
        {
            InitializeComponent();
            BindAnalysis(analysis);
        }

        private void PositionResultForm_Load(object? sender, EventArgs e)
        {
        }

        private void BindAnalysis(PositionAnalysisModel analysis)
        {
            var (actionIndicator, actionText, _) = PositionAdvisorHelper.FormatAction(analysis.RecommendedAction);
            lblHeader.Text = $"{actionIndicator} {actionText}";
            lblCompany.Text = string.IsNullOrWhiteSpace(analysis.Ticker)
                ? analysis.Name ?? ""
                : $"{analysis.Name} ({analysis.Ticker})";
            lblSubHeader.Text = $"Konfidens {analysis.ConfidenceScore}%";
            pnlHeader.BackColor = analysis.RecommendedAction switch
            {
                PositionAction.StrongSell or PositionAction.Sell => Color.FromArgb(211, 47, 47),
                PositionAction.ReducePosition => Color.FromArgb(245, 127, 23),
                PositionAction.Hold => Color.FromArgb(97, 97, 97),
                PositionAction.AddOnDip or PositionAction.StrongBuy => Color.FromArgb(46, 125, 50),
                _ => Color.FromArgb(45, 65, 95)
            };

            Text = $"Positionsrådgivare – {analysis.Name}";
            txtDetails.Text = BuildDetailsText(analysis);
            ApplySectionFormatting();
            txtDetails.SelectionStart = 0;
            txtDetails.SelectionLength = 0;
        }

        private void ApplySectionFormatting()
        {
            int originalSelectionStart = txtDetails.SelectionStart;
            int originalSelectionLength = txtDetails.SelectionLength;

            int searchStart = 0;
            while (searchStart < txtDetails.TextLength)
            {
                int lineEnd = txtDetails.Text.IndexOf('\n', searchStart);
                if (lineEnd == -1)
                {
                    lineEnd = txtDetails.TextLength;
                }

                int lineLength = lineEnd - searchStart;
                if (lineLength > 0)
                {
                    string line = txtDetails.Text.Substring(searchStart, lineLength).TrimEnd('\r');
                    if (line.StartsWith("===") && line.EndsWith("==="))
                    {
                        txtDetails.Select(searchStart, lineLength);
                        txtDetails.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
                        txtDetails.SelectionColor = Color.White;
                        txtDetails.SelectionBackColor = Color.FromArgb(45, 65, 95);
                        txtDetails.SelectionAlignment = HorizontalAlignment.Center;
                    }
                    else
                    {
                        txtDetails.Select(searchStart, lineLength);
                        txtDetails.SelectionAlignment = HorizontalAlignment.Center;
                    }
                }

                searchStart = lineEnd + 1;
            }

            txtDetails.Select(originalSelectionStart, originalSelectionLength);
            txtDetails.SelectionColor = Color.FromArgb(45, 45, 45);
            txtDetails.SelectionBackColor = Color.FromArgb(248, 250, 253);
            txtDetails.SelectionFont = new Font("Segoe UI", 10, FontStyle.Regular);
        }

        private static string BuildDetailsText(PositionAnalysisModel analysis)
        {
            var builder = new StringBuilder();

            builder.AppendLine(BuildSectionHeader("POSITION"));
            builder.AppendLine($"Antal aktier: {analysis.Shares:N0}");
            builder.AppendLine($"Köppris: {analysis.BuyPrice:N2} kr");
            builder.AppendLine($"Nuvarande pris: {analysis.CurrentPrice:N2} kr");
            builder.AppendLine($"Investerat: {analysis.InvestedAmount:N0} kr");
            builder.AppendLine($"Värde nu: {analysis.CurrentValue:N0} kr");
            builder.AppendLine($"Resultat: {(analysis.ProfitLossPercent >= 0 ? "+" : "")}{analysis.ProfitLoss:N0} kr ({(analysis.ProfitLossPercent >= 0 ? "+" : "")}{analysis.ProfitLossPercent:0.0}%)");
            builder.AppendLine();

            builder.AppendLine(BuildSectionHeader("TEKNISK STATUS"));
            builder.AppendLine($"Stage: {analysis.Stage}");
            builder.AppendLine($"TA Score: {analysis.TAScore}/100");
            builder.AppendLine($"FA Score: {analysis.FAScore}/50");
            builder.AppendLine($"RSI: {analysis.RSI:0}");
            builder.AppendLine($"Momentum: {analysis.Momentum:P1}");
            builder.AppendLine($"Risk: {analysis.RiskScore}/100");
            builder.AppendLine();

            if (analysis.Warnings != null && analysis.Warnings.HasAnyWarning)
            {
                var warningLevel = analysis.Warnings.GetWarningLevel();
                builder.AppendLine(BuildSectionHeader($"VARNINGSNIVÅ: {warningLevel}"));
                builder.AppendLine($"Varningspoäng: {analysis.Warnings.TotalWarningScore}/100");

                if (analysis.Warnings.DeathCrossImminent) builder.AppendLine("• Death Cross nära (MA40 inom 2% av MA200)");
                if (analysis.Warnings.PriceBelowMA200) builder.AppendLine("• Pris under MA200");
                if (analysis.Warnings.StageThreeTop) builder.AppendLine("• Stage 3 Top - möjlig toppformation");
                if (analysis.Warnings.DistributionDetected) builder.AppendLine("• Distribution - institutioner säljer");
                if (analysis.Warnings.OBVDiverging) builder.AppendLine("• OBV divergens - dolt säljtryck");
                if (analysis.Warnings.PriceBelowMA40) builder.AppendLine("• Pris under MA40");
                if (analysis.Warnings.MA40Flattening) builder.AppendLine("• MA40 planar ut");
                if (analysis.Warnings.MomentumDiverging) builder.AppendLine("• Momentum divergerar");
                if (analysis.Warnings.RSIWeakening) builder.AppendLine("• RSI visar svaghet");
                builder.AppendLine();
            }

            builder.AppendLine(BuildSectionHeader("BEDÖMNING"));
            builder.AppendLine(analysis.ActionReason);
            builder.AppendLine();

            if (analysis.SellReasons.Count > 0)
            {
                builder.AppendLine(BuildSectionHeader("VARNINGSSIGNALER"));
                foreach (var reason in analysis.SellReasons.Take(3))
                {
                    builder.AppendLine($"• {reason}");
                }
                builder.AppendLine();
            }

            if (analysis.HoldReasons.Count > 0)
            {
                builder.AppendLine(BuildSectionHeader("POSITIVA SIGNALER"));
                foreach (var reason in analysis.HoldReasons.Take(3))
                {
                    builder.AppendLine($"• {reason}");
                }
                builder.AppendLine();
            }

            if (analysis.BuyMoreReasons.Count > 0)
            {
                builder.AppendLine(BuildSectionHeader("KÖP-MÖJLIGHETER"));
                foreach (var reason in analysis.BuyMoreReasons.Take(2))
                {
                    builder.AppendLine($"• {reason}");
                }
                builder.AppendLine();
            }

            builder.AppendLine(BuildSectionHeader("FÖRSLAGNA NIVÅER"));
            builder.AppendLine($"Stop-loss: {analysis.SuggestedStopLoss:N2} kr");
            builder.AppendLine($"Take profit: {analysis.SuggestedTakeProfit:N2} kr");
            if (analysis.SuggestedAddMorePrice.HasValue)
            {
                builder.AppendLine($"Köp mer vid: {analysis.SuggestedAddMorePrice:N2} kr");
            }
            if (analysis.DrawdownFromHigh.HasValue && analysis.DrawdownFromHigh > 0)
            {
                builder.AppendLine($"Nedgång från topp: {analysis.DrawdownFromHigh:0.0}%");
            }

            return builder.ToString();
        }

        private static string BuildSectionHeader(string title)
        {
            const int headerWidth = 90;
            int innerWidth = headerWidth - 8;
            string trimmedTitle = title.Length > innerWidth
                ? title[..innerWidth]
                : title;

            if (trimmedTitle.Length < innerWidth)
            {
                int leftPadding = (innerWidth - trimmedTitle.Length) / 2;
                int rightPadding = innerWidth - trimmedTitle.Length - leftPadding;
                trimmedTitle = new string(' ', leftPadding) + trimmedTitle + new string(' ', rightPadding);
            }

            return $"=== {trimmedTitle} ===";
        }
    }
}
