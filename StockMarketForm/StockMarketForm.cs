using Core.Enums;
using Core.Helpers;
using Core.Interfaces;
using Core.Models;
using Core.Models.ResponseModel;
using Color = System.Drawing.Color;
using FontStyle = System.Drawing.FontStyle;
using Label = System.Windows.Forms.Label;

namespace StockMarketForm
{
    public partial class StockMarketForm : Form
    {
        private List<BorsInstrument> allCompanies = new();
        private readonly IStockMarketUseCase stockMarketUseCase;
        private readonly IGetStockPricesUseCase getStockPriceUseCase;
        private readonly IGetStockKPIUseCase getStockKPIUseCase;
        private readonly IGetStockReportUseCase getStockReportUseCase;
        private readonly IFileConversionUseCase fileConversionUseCase;
        private readonly IGetShortsUseCase getShortsUseCase;
        private readonly IGetInsidersUseCase getInsidersUseCase;
        private readonly IGetMetadataUseCase getMetadataUseCase;
        private readonly IGetCalendarUseCase getCalendarUseCase;
        private bool searchPlaceholderActive = true;
        private BorsdataStockPriceResponse? selectedStockPrice;
        private BorsdataKpiResponse? selectedKpiSummary;
        private BorsdataReportResponse? selectedReport;
        private ShortEntry? selectedShortData;
        private List<InsiderEntry>? selectedInsiderData;
        private BorsInstrument? selectedInstrument;
        private FundamentalModel? fundamentalModel;
        private KavastuModel? kavastuModel;
        private TechnicalIndicatorsModel? technicalIndicatorsModel;
        private SignalResultModel? lastSignalResult;
        private string? selectedCompanyName;
        private int? selectedInsId;
        private int? lastLeftClickedInsId;
        private readonly ToolTip toolTip = new() { AutoPopDelay = 15000, InitialDelay = 300, ReshowDelay = 200 };
        
        public StockMarketForm(IStockMarketUseCase stockMarketUseCase, IGetStockPricesUseCase getStockPriceUseCase,
            IGetStockKPIUseCase getStockKPIUseCase, IGetStockReportUseCase getStockReportUseCase, 
            IFileConversionUseCase fileConversionUseCase,
            IGetShortsUseCase getShortsUseCase, IGetInsidersUseCase getInsidersUseCase, IGetMetadataUseCase getMetadataUseCase,
            IGetCalendarUseCase getCalendarUseCase)
        {
            this.stockMarketUseCase = stockMarketUseCase;
            this.getStockPriceUseCase = getStockPriceUseCase;
            this.getStockKPIUseCase = getStockKPIUseCase;
            this.getStockReportUseCase = getStockReportUseCase;
            this.fileConversionUseCase = fileConversionUseCase;
            this.getShortsUseCase = getShortsUseCase;
            this.getInsidersUseCase = getInsidersUseCase;
            this.getMetadataUseCase = getMetadataUseCase;
            this.getCalendarUseCase = getCalendarUseCase;

            InitializeComponent();
            ApplyModernStyling();
        }
        private void ApplyModernStyling()
        {
            btnAnalysis.FlatStyle = FlatStyle.Flat;
            btnAnalysis.FlatAppearance.BorderSize = 0;
            btnAnalysis.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnAnalysis.Cursor = Cursors.Hand;


            btnAddPdf.FlatStyle = FlatStyle.Flat;
            btnAddPdf.FlatAppearance.BorderSize = 0;
            btnAddPdf.BackColor = Color.FromArgb(70, 130, 180);
            btnAddPdf.ForeColor = Color.White;
            btnAddPdf.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAddPdf.Cursor = Cursors.Hand;

            StyleDataGridView(borsdatagridview);
            StyleDataGridView(stockPricesGrid);
            StyleDataGridView(kpiGrid);
            StyleDataGridView(reportGridYear);
            StyleDataGridView(reportGridQuarter);
            StyleDataGridView(reportGridR12);

            textBoxSearch.Font = new Font("Segoe UI", 11);
            textBoxSearch.BorderStyle = BorderStyle.FixedSingle;

            this.MinimumSize = new Size(1200, 600);
        }

        private void StyleDataGridView(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 65, 95);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            grid.ColumnHeadersHeight = 35;

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grid.DefaultCellStyle.Padding = new Padding(3);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 250);
            grid.RowTemplate.Height = 28;

            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 130, 180);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;

            grid.GridColor = Color.FromArgb(220, 220, 220);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }
        private async void StockMarketForm_Load(object sender, EventArgs e)
        {
            try
            {
                SearchGeneration();
                // Ladda metadata i bakgrunden
                _ = getMetadataUseCase.GetBranchesAsync();
                _ = getMetadataUseCase.GetSectorsAsync();
                _ = getMetadataUseCase.GetMarketsAsync();
                _ = getMetadataUseCase.GetStockSplitsAsync();

                borsdatagridview.AutoGenerateColumns = false;

                var getListOfStockMarkets = await this.stockMarketUseCase.ExecuteUseCaseAsync();
                allCompanies = getListOfStockMarkets;
                borsdatagridview.DataSource = allCompanies;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Serverfel: {ex.Message}");
            }
        }
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (searchPlaceholderActive)
                {
                    return;
                }

                string query = textBoxSearch.Text.Trim().ToLower();
                if (string.IsNullOrWhiteSpace(query))
                {
                    borsdatagridview.DataSource = allCompanies;
                    return;
                }

                var filtered = allCompanies.Where(x => (x.Name?.ToLower().Contains(query) ?? false)
                || (x.Ticker?.ToLower().Contains(query) ?? false)
                || (x.StockPriceCurrency?.ToLower().Contains(query) ?? false))
                    .ToList();

                borsdatagridview.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Serverfel: {ex.Message}");
            }
        }
        private async void borsdatagridview_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                var selected = borsdatagridview.Rows[e.RowIndex].DataBoundItem as BorsInstrument;
                if (selected is null)
                {
                    return;
                }

                bool sameRowClickedAgain = lastLeftClickedInsId == selected.InsId;
                lastLeftClickedInsId = selected.InsId;

                ClearTable(tableFA);
                ClearTable(tableTA);
                ClearTable(tableConclusion);
                fundamentalModel = null;
                technicalIndicatorsModel = null;
                btnAddPdf.Enabled = false;

                selectedCompanyName = selected.Name;
                selectedInsId = selected.InsId;
                selectedInstrument = selected;
                selectedStockPrice = await getStockPriceUseCase.ExecuteUseCaseAsync(selected.InsId);
                selectedKpiSummary = await getStockKPIUseCase.ExecuteUseCaseAsync(selected.InsId);
                selectedShortData = await getShortsUseCase.GetByInsIdAsync(selected.InsId);
                selectedInsiderData = null;

                selectedReport = await getStockReportUseCase.ExecuteUseCaseAsync(selected.InsId);

                ShowStockPrices(selectedStockPrice);
                ShowKpis(selectedKpiSummary);
                ShowReports(selectedReport);
                ShowPriceChart(selectedStockPrice);
                
                // Visa P/E-historik direkt vid bolagsval
                await ShowKpiHistoryChart(selected.InsId);

                btnAnalysis.Enabled = true;

                if (sameRowClickedAgain)
                {
                    await RunPositionOrderSelectedStock();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Serverfel: {ex.Message}");
            }
        }
        private void ShowStockPrices(BorsdataStockPriceResponse data)
        {
            stockPricesGrid.DataSource = data.StockPricesList;
        }
        private void ShowKpis(BorsdataKpiResponse data)
        {
            kpiGrid.DataSource = data.Kpis.SelectMany(k => k.Values.Select(v =>
            new
            {
                KPI = k.KpiId,
                År = v.Y,
                Period = v.P,
                Värde = v.V
            })).ToList();
        }
        private void ShowReports(BorsdataReportResponse report)
        {
            reportGridYear.DataSource = report.ReportsYear;
            reportGridQuarter.DataSource = report.ReportsQuarter;
            reportGridR12.DataSource = report.ReportsR12;
        }

        private void ShowPriceChart(BorsdataStockPriceResponse priceData)
        {
            try
            {
                var candles = priceData.StockPricesList;
                if (candles == null || candles.Count < 200)
                {
                    stockChartPlot.Plot.Clear();
                    stockChartPlot.Refresh();
                    return;
                }

                int daysToShow = Math.Min(2500, candles.Count);
                var recentCandles = candles.TakeLast(daysToShow).ToList();

                var dates = recentCandles
                    .Select(c => DateTime.TryParse(c.D, out var d) ? d.ToOADate() : 0)
                    .ToArray();
                var closes = recentCandles
                    .Select(c => (double)(c.C ?? 0))
                    .ToArray();

                var ma40Values = CalculateMovingAverage(candles.Select(c => (double)(c.C ?? 0)).ToList(), 40)
                    .TakeLast(daysToShow).ToArray();
                var ma200Values = CalculateMovingAverage(candles.Select(c => (double)(c.C ?? 0)).ToList(), 200)
                    .TakeLast(daysToShow).ToArray();

                // Rensa och rita
                stockChartPlot.Plot.Clear();

                var lastCandle = candles.Last();
                decimal closePrice = lastCandle.C ?? 0;
                string lastDate = lastCandle.D ?? "";
                string currency = selectedInstrument?.StockPriceCurrency ?? "SEK";
                
                bool dateParseOk = DateTime.TryParse(lastDate, out var parsedDate);
                bool isToday = dateParseOk && parsedDate.Date == DateTime.Today;
                bool isYesterday = dateParseOk && parsedDate.Date == DateTime.Today.AddDays(-1);
                bool isWeekend = DateTime.Now.DayOfWeek == DayOfWeek.Saturday || DateTime.Now.DayOfWeek == DayOfWeek.Sunday;
                bool beforeUpdate = DateTime.Now.Hour < 18; // Before 18:00 = data may not be updated
                
                string dateDisplay;
                if (isToday)
                {
                    dateDisplay = "stängning idag";
                }
                else if (isYesterday && !isWeekend && beforeUpdate)
                {
                    dateDisplay = $"igår, uppdateras ~18:00";
                }
                else if (isYesterday)
                {
                    dateDisplay = "stängning igår";
                }
                else
                {
                    int daysOld = (DateTime.Today - parsedDate.Date).Days;
                    dateDisplay = daysOld <= 3 ? $"{parsedDate:ddd dd/MM}" : parsedDate.ToString("yyyy-MM-dd");
                }

                // Kurslinje - visa kurs i legendtext
                var priceLine = stockChartPlot.Plot.Add.Scatter(dates, closes);
                priceLine.LegendText = $"Kurs: {closePrice:N2} {currency} ({dateDisplay})";
                priceLine.Color = ScottPlot.Color.FromHex("#1976D2");
                priceLine.LineWidth = 2;
                priceLine.MarkerSize = 0;

                decimal ma40Value = (decimal)ma40Values.LastOrDefault(v => !double.IsNaN(v));
                if (ma40Values.Length == dates.Length)
                {
                    var ma40Line = stockChartPlot.Plot.Add.Scatter(dates, ma40Values);
                    ma40Line.LegendText = $"MA40: {ma40Value:N2}";
                    ma40Line.Color = ScottPlot.Color.FromHex("#FF9800");
                    ma40Line.LineWidth = 2;
                    ma40Line.MarkerSize = 0;
                }

                decimal ma200Value = (decimal)ma200Values.LastOrDefault(v => !double.IsNaN(v));
                if (ma200Values.Length == dates.Length)
                {
                    var ma200Line = stockChartPlot.Plot.Add.Scatter(dates, ma200Values);
                    ma200Line.LegendText = $"MA200: {ma200Value:N2}";
                    ma200Line.Color = ScottPlot.Color.FromHex("#E91E63");
                    ma200Line.LineWidth = 2;
                    ma200Line.MarkerSize = 0;
                }

                // Stil
                int years = daysToShow / 250;
                stockChartPlot.Plot.Title($"{selectedCompanyName} - Kursutveckling ({years} år)");
                stockChartPlot.Plot.XLabel("Datum");
                stockChartPlot.Plot.YLabel($"Pris ({currency})");
                stockChartPlot.Plot.Axes.DateTimeTicksBottom();
                stockChartPlot.Plot.ShowLegend(ScottPlot.Alignment.UpperLeft);

                stockChartPlot.Refresh();

                // Byt till graf-fliken
                RowDataTab.SelectedTab = kursgrafTab;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Graf-fel: {ex.Message}");
            }
        }

        private static List<double> CalculateMovingAverage(List<double> data, int period)
        {
            var result = new List<double>();
            for (int i = 0; i < data.Count; i++)
            {
                if (i < period - 1)
                {
                    result.Add(double.NaN);
                }
                else
                {
                    var avg = data.Skip(i - period + 1).Take(period).Average();
                    result.Add(avg);
                }
            }
            return result;
        }

        private async Task ShowKpiHistoryChart(int insId)
        {
            try
            {
                var peHistory = await getMetadataUseCase.GetKpiHistoryAsync(insId, 2);
                
                if (peHistory == null || peHistory.Values.Count < 2)
                {
                    kpiChartPlot.Plot.Clear();
                    kpiChartPlot.Plot.Title($"{selectedCompanyName} - Ingen P/E-historik tillgänglig");
                    kpiChartPlot.Refresh();
                    return;
                }

                var sortedValues = peHistory.Values
                    .Where(v => v.V.HasValue && v.V.Value > 0 && v.V.Value < 500) // Allow higher P/E
                    .OrderBy(v => v.Y)
                    .ToList();

                if (sortedValues.Count < 2)
                {
                    // Visa nuvarande P/E om historik saknas
                    kpiChartPlot.Plot.Clear();
                    string msg = fundamentalModel?.PE.HasValue == true 
                        ? $"{selectedCompanyName} - P/E nu: {fundamentalModel.PE:0.0} (ingen historik)"
                        : $"{selectedCompanyName} - Ingen positiv P/E-historik";
                    kpiChartPlot.Plot.Title(msg);
                    kpiChartPlot.Refresh();
                    return;
                }

                var years = sortedValues.Select(v => (double)v.Y).ToArray();
                var peValues = sortedValues.Select(v => (double)v.V!.Value).ToArray();

                double avgPE = peValues.Average();

                // Rensa och rita
                kpiChartPlot.Plot.Clear();

                // P/E linje
                var peLine = kpiChartPlot.Plot.Add.Scatter(years, peValues);
                peLine.LegendText = "P/E";
                peLine.Color = ScottPlot.Color.FromHex("#1976D2");
                peLine.LineWidth = 3;
                peLine.MarkerSize = 8;

                // Genomsnittslinje
                var avgLine = kpiChartPlot.Plot.Add.HorizontalLine(avgPE);
                avgLine.LegendText = $"Snitt: {avgPE:0.0}";
                avgLine.Color = ScottPlot.Color.FromHex("#FF5722");
                avgLine.LineWidth = 2;
                avgLine.LinePattern = ScottPlot.LinePattern.Dashed;

                // Nuvarande P/E-indikator
                if (fundamentalModel?.PE.HasValue == true && fundamentalModel.PE > 0)
                {
                    var currentLine = kpiChartPlot.Plot.Add.HorizontalLine((double)fundamentalModel.PE.Value);
                    currentLine.LegendText = $"Nu: {fundamentalModel.PE:0.0}";
                    currentLine.Color = ScottPlot.Color.FromHex("#4CAF50");
                    currentLine.LineWidth = 2;
                }

                // Stil
                kpiChartPlot.Plot.Title($"{selectedCompanyName} - P/E-historik ({sortedValues.Count} år)");
                kpiChartPlot.Plot.XLabel("År");
                kpiChartPlot.Plot.YLabel("P/E");
                kpiChartPlot.Plot.ShowLegend(ScottPlot.Alignment.UpperRight);

                kpiChartPlot.Refresh();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"KPI-graf-fel: {ex.Message}");
            }
        }
        private void SearchGeneration()
        {
            try
            {
                textBoxSearch.Text = "Sök bolag eller ticker...";
                textBoxSearch.ForeColor = Color.Gray;
                searchPlaceholderActive = true;

                textBoxSearch.GotFocus += (s, ev) =>
                {
                    if (searchPlaceholderActive)
                    {
                        textBoxSearch.Text = "";
                        textBoxSearch.ForeColor = Color.Black;
                        searchPlaceholderActive = false;
                    }
                };

                textBoxSearch.LostFocus += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
                    {
                        textBoxSearch.Text = "Sök bolag eller ticker...";
                        textBoxSearch.ForeColor = Color.Gray;
                        searchPlaceholderActive = true;
                        borsdatagridview.DataSource = allCompanies;
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Serverfel: {ex.Message}");
            }
        }

        private async void positionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await RunPositionOrderSelectedStock();
        }
        private async void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                // Visa loading-indikator
                btnAnalysis.Enabled = false;
                btnAnalysis.Text = "⏳ Analyserar...";
                this.Cursor = Cursors.WaitCursor;
                Application.DoEvents();

                ClearTable(tableFA);
                ClearTable(tableTA);
                ClearTable(tableConclusion);

                if (selectedStockPrice == null || selectedKpiSummary == null || selectedReport == null || selectedCompanyName == null || selectedInsId == null)
                {
                    MessageBox.Show("Välj ett bolag först.", "Ingen data");
                    ResetAnalysisButton();
                    return;
                }

                fundamentalModel = BorsdataFundamentalEngineHelper.Build(selectedReport, selectedKpiSummary, selectedCompanyName);
                technicalIndicatorsModel = BorsdataTechnicalEngineHelper.Build(selectedStockPrice);

                if (selectedInstrument != null)
                {
                    var sectorAdjustedScore = SectorAdjustedFAScoreHelper.CalculateWithAutoSector(
                        fundamentalModel,
                        selectedInstrument.SectorId,
                        selectedReport,
                        out var detectedSector,
                        out var breakdown);
                    
                    fundamentalModel.SectorAdjustedFAScore = sectorAdjustedScore;
                    fundamentalModel.SectorName = detectedSector.ToString();
                    fundamentalModel.SectorScoreBreakdown = breakdown;
                }

                kavastuModel = KavastuEngineHelper.Evaluate(fundamentalModel, technicalIndicatorsModel);

                lastSignalResult = SignalEngineHelper.Calculate(fundamentalModel, technicalIndicatorsModel);

                AddHeader(tableFA, $"FUNDAMENTAL ANALYS - {selectedCompanyName}");
                FillPanel2WithFA(fundamentalModel);

                AddHeader(tableTA, $"TEKNISK ANALYS - {selectedCompanyName}");
                FillPanel1WithTA(technicalIndicatorsModel);

                FillConclusionPanel(fundamentalModel, technicalIndicatorsModel);
               
                if (selectedInsId.HasValue)
                {
                    await ShowReportWarning(selectedInsId.Value);
                    await ShowDividendCalendar(selectedInsId.Value);
                    selectedInsiderData = await getInsidersUseCase.GetByInsIdAsync(selectedInsId.Value);
                }

                ShowInsiderActivity();

                await ShowKpiHistoryChart(selectedInsId.Value);

                btnAddPdf.Enabled = true;
                ResetAnalysisButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Serverfel: {ex.Message}");
                ResetAnalysisButton();
            }
        }
        private void ClearTable(TableLayoutPanel table)
        {
            table.Controls.Clear();
            table.RowStyles.Clear();
            table.RowCount = 0;
        }
        private void ResetAnalysisButton()
        {
            btnAnalysis.Text = "📊 Analysera";
            btnAnalysis.Enabled = true;
            this.Cursor = Cursors.Default;
        }
        private void AddCombinedConclusion(FundamentalModel f, TechnicalIndicatorsModel t)
        {
            var (totalSignal, signalColor, reasoning) = CalculateCombinedSignal(f, t);
            int combinedScore = SignalEngineHelper.CalculateCombinedScore(f.FAScore, t.TAScore, t.RiskScore);

            int row = tableConclusion.RowCount++;
            tableConclusion.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));

            var signalPanel = new Panel
            {
                BackColor = signalColor,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 0, 8)
            };

            var signalLabel = new Label
            {
                Text = totalSignal,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            signalPanel.Controls.Add(signalLabel);
            tableConclusion.Controls.Add(signalPanel, 0, row);
            tableConclusion.SetColumnSpan(signalPanel, 2);

            AddRow(tableConclusion, "Analys", reasoning);
            AddRow(tableConclusion, "Total Score", $"{combinedScore} / 100");
            AddRow(tableConclusion, "FA Score", $"{f.FAScore} / 50");
            AddRow(tableConclusion, "TA Score", $"{t.TAScore} / 100");
            AddRow(tableConclusion, "Risk", t.RiskLevel ?? "-");

            // Visa bransch och sektor
            if (selectedInstrument != null)
            {
                var branchName = getMetadataUseCase.GetBranchName(selectedInstrument.BranchId);
                var sectorName = getMetadataUseCase.GetSectorName(selectedInstrument.SectorId);
                var marketName = getMetadataUseCase.GetMarketName(selectedInstrument.MarketId);
                var upcomingSplit = getMetadataUseCase.GetUpcomingSplit(selectedInstrument.InsId);
                
                if (!string.IsNullOrEmpty(marketName))
                    AddRow(tableConclusion, "Marknad", marketName, 
                        "Vilken börs/lista aktien handlas på.\nLarge Cap = stabilt, First North = högre risk.");
                if (!string.IsNullOrEmpty(sectorName))
                    AddRow(tableConclusion, "Sektor", sectorName);
                if (!string.IsNullOrEmpty(branchName))
                    AddRow(tableConclusion, "Bransch", branchName);
                
                // Varning om kommande split
                if (upcomingSplit != null)
                {
                    string splitType = upcomingSplit.SplitType == "RS" ? "Omvänd split" : "Split";
                    AddRow(tableConclusion, $"⚠️ {splitType}", 
                        $"{upcomingSplit.Ratio} ({upcomingSplit.SplitDate:yyyy-MM-dd})",
                        "Kommande aktiesplit kan påverka kursen.\nSplit = fler aktier, lägre pris per aktie.\nOmvänd split = färre aktier, högre pris.");
                }

                if (kavastuModel != null)
                {
                    AddRow(tableConclusion, "Kavastu", kavastuModel.Decision, "Strikt köpsignal som kräver ALLA kriterier:\n• Pris över MA40 & MA200\n• MA40 över MA200 och lutar upp\n• Positivt momentum\n• RSI 40-70 (eller Momentum Override)\n• 2-dagars bekräftelse\n• TA Score ≥ 60");
                    AddRow(tableConclusion, "Kavastu-skäl", kavastuModel.Reason);
                }
            }
        }

        private void FillConclusionPanel(FundamentalModel f, TechnicalIndicatorsModel t)
        {
            AddHeader(tableConclusion, $"SLUTSATS - {selectedCompanyName}");
            AddCombinedConclusion(f, t);

        }
        private (string signal, Color color, string reasoning) CalculateCombinedSignal(FundamentalModel f, TechnicalIndicatorsModel t)
        {
            var result = SignalEngineHelper.Calculate(f, t);
            Color signalColor = result.Signal switch
            {
                SignalType.StrongBuy => Color.FromArgb(46, 125, 50),   // Dark green
                SignalType.MomentumBuy => Color.FromArgb(0, 150, 136), // Teal
                SignalType.Buy => Color.FromArgb(76, 175, 80),         // Green
                SignalType.BuyWithRisk => Color.FromArgb(76, 175, 80), // Green
                SignalType.BuyOnDip => Color.FromArgb(255, 193, 7),    // Yellow
                SignalType.Watch => Color.FromArgb(255, 193, 7),       // Yellow
                SignalType.Hold => Color.FromArgb(245, 127, 23),       // Orange
                SignalType.Avoid => Color.FromArgb(198, 40, 40),       // Red
                _ => Color.FromArgb(158, 158, 158)                     // Gray
            };

            return (result.SignalText, signalColor, result.Reasoning);
        }

        private void FillPanel2WithFA(FundamentalModel f)
        {
            AddSectionHeader(tableFA, "SAMMANFATTNING", "🎯");
            
            bool hasSectorScore = f.SectorAdjustedFAScore.HasValue && !string.IsNullOrEmpty(f.SectorName) && f.SectorName != "Unknown";
            int displayScore = hasSectorScore ? f.SectorAdjustedFAScore!.Value : f.FAScore;
            string scoreLabel = hasSectorScore ? $"FA Score ({f.SectorName})" : "FA Score";
            string scoreTooltip = hasSectorScore
                ? $"Sektorjusterad FA Score för {f.SectorName} (0-50 poäng)\n\n• 35+ = KÖP (stark kvalitet)\n• 22-34 = NEUTRAL (okej kvalitet)\n• 10-21 = SVAG (avvakta)\n• < 10 = UNDVIK (hög risk)\n\nJusterar trösklar för {f.SectorName}:\n• Tech: P/E 30-50 normalt\n• Banker: ROE istället för ROIC\n• Fastigheter: Hög skuld normalt"
                : "Fundamental Analysis Score (0-50 poäng)\n• 35+ = KÖP (stark kvalitet)\n• 22-34 = NEUTRAL (okej kvalitet)\n• 10-21 = SVAG (avvakta)\n• < 10 = UNDVIK (hög risk)\n\nPoäng baseras på lönsamhet, tillväxt, trender, skuldsättning och värdering.";
            
            AddScoreBar(tableFA, scoreLabel, displayScore, 50, scoreTooltip);
            AddSignalRow(tableFA, "Signal", f.FASignal);
            
            // =======================================================================
            // DATAKVALITETSFLAGGOR (Prio 1.1, 1.4)
            // =======================================================================
            if (f.LumpyRevenue)
            {
                AddRowWithColor(tableFA, "LUMPY REVENUE", $"CV: {f.RevenueVolatility:0.00}", Color.OrangeRed,
                    "Kvartalsintäkter varierar kraftigt (>150%).\nTypiskt för biotech/licensbolag.\n\nEFFEKT:\n• Marginal-poäng dämpas 50%\n• P/E-bonus ignoreras\n• CAGR är opålitligt");
            }
            
            if (f.EarningsQualityWarning)
            {
                AddRowWithColor(tableFA, "EARNINGS QUALITY", "FCF << EBIT", Color.OrangeRed,
                    "Fritt kassaflöde är mer än 50% lägre än EBIT.\nKan indikera:\n• Engångsposter i resultatet\n• Kreativ redovisning\n• Hög capex\n\n-3p i FA Score");
            }
            
            // CAGR-kvalitet
            if (f.RevenueCagrQuality != null && !f.RevenueCagrQuality.IsReliable)
            {
                AddRow(tableFA, "📊 CAGR-kvalitet", $"Tunn data ({f.RevenueCagrQuality.DataPoints} år)",
                    $"CAGR baseras på endast {f.RevenueCagrQuality.DataPoints} datapunkter över {f.RevenueCagrQuality.YearSpan} år.\n≥3 datapunkter och ≥3 års spann krävs för pålitligt CAGR.\n\nCARG-poäng halveras vid tunn data.");
            }

            AddSectionHeader(tableFA, "VÄRDERING", "💰");
            AddRow(tableFA, "P/E", f.PE?.ToString("0.0") ?? "-",
                "Price/Earnings - Aktiekurs delat med vinst per aktie.\nLågt P/E (< 15) = billig, Högt P/E (> 30) = dyr.\nNegativt P/E = bolaget går med förlust.");
            AddRow(tableFA, "P/B", f.PB?.ToString("0.0") ?? "-",
                "Price/Book - Aktiekurs delat med bokfört värde per aktie.\nP/B < 1 = aktien handlas under tillgångarnas värde.\nP/B > 3 = hög premie, kräver stark tillväxt.");
            AddRow(tableFA, "P/S", f.PS?.ToString("0.0") ?? "-",
                "Price/Sales - Börsvärde delat med omsättning.\nAnvändbart för förlustbolag. P/S < 1 = billigt.");
            AddRow(tableFA, "EV/EBIT", f.EVTEBIT?.ToString("0.0") ?? "-",
                "Enterprise Value / EBIT.\nBättre än P/E för jämförelser.\n< 10 = billig, > 25 = dyr.");
            AddRow(tableFA, "EV/EBITDA", f.EVTEBITDA?.ToString("0.0") ?? "-",
                "Enterprise Value / EBITDA.\nPopulärt värderingsmått.\n< 8 = billig, > 15 = dyr.");


            AddSectionHeader(tableFA, "LÖNSAMHET", "📈");
            
            var (roicDisplay, roicIsExtreme, roicWarning) = BorsdataFundamentalEngineHelper.FormatRoicForDisplay(f);
            string roicTooltip = "Return on Invested Capital - Avkastning på investerat kapital.\n> 15% = utmärkt, > 10% = bra, < 5% = svagt.\nVisar hur effektivt bolaget använder kapitalet.";
            if (roicWarning != null)
            {
                roicTooltip += $"\n\n⚠ VARNING:\n{roicWarning}";
            }
            AddRow(tableFA, "ROIC", roicDisplay, roicTooltip);
            
            string roeDisplay = f.ROE.HasValue ? $"{f.ROE.Value * 100:0.0} %" : "-";
            AddRow(tableFA, "ROE", roeDisplay,
                "Return on Equity - Avkastning på eget kapital.\n> 15% = bra, > 20% = utmärkt.\nKan vara missvisande vid hög skuldsättning.");
            AddRow(tableFA, "Operating Margin", FormatPct(f.OperatingMargin),
                "Rörelsemarginal - Rörelseresultat / Omsättning.\n> 15% = stark marginal, < 5% = svag.\nVisar lönsamheten i kärnverksamheten.");
            AddRow(tableFA, "Net Margin", FormatPct(f.NetMargin),
                "Nettomarginal - Nettovinst / Omsättning.\nDet som blir kvar efter alla kostnader.\n> 10% = bra, > 20% = utmärkt.");

            AddSectionHeader(tableFA, "TILLVÄXT", "🚀");
            AddRow(tableFA, "Revenue CAGR", FormatPct(f.RevenueCAGR),
                "Compound Annual Growth Rate - Genomsnittlig årlig omsättningstillväxt.\n> 10% = stark tillväxt, > 20% = mycket stark.\nBeräknas över tillgängliga årsrapporter.");
            AddRow(tableFA, "EPS CAGR", FormatPct(f.EPSCAGR),
                "Vinst per aktie - Genomsnittlig årlig EPS-tillväxt.\nBör helst växa snabbare än omsättningen.\nVisar att bolaget blir mer lönsamt över tid.");
            AddRow(tableFA, "FCF CAGR", FormatPct(f.FcfCAGR),
                "Free Cash Flow Growth - Tillväxt i fritt kassaflöde.\nDet faktiska kassaflödet som kan delas ut eller återinvesteras.\nViktigare än redovisad vinst.");

            AddSectionHeader(tableFA, "FINANSIELL STYRKA", "🛡️");
            AddRow(tableFA, "Debt/Equity", f.DebtToEquity?.ToString("0.00") ?? "-",
                "Skuldsättningsgrad - Totala skulder / Eget kapital.\n< 0.5 = låg skuld, > 1.0 = hög skuld, > 2.0 = riskabel.\nLägre är generellt bättre.");
            
            string soliditetDisplay = f.EquityRatio.HasValue ? $"{f.EquityRatio.Value * 100:0.0} %" : "-";
            AddRow(tableFA, "Soliditet", soliditetDisplay,
                "Eget kapital / Totala tillgångar.\n> 40% = stark balansräkning, < 20% = svag.\nVisar hur mycket av bolaget som är egetfinansierat.");
            AddRow(tableFA, "Nettoskuld/EBITDA", f.NetDebtEBITDA?.ToString("0.0") ?? "-",
                "Nettoskuld dividerat med EBITDA.\n< 2 = låg skuld, > 4 = hög skuld.\nViktigt mått för skuldsatta bolag.");
            AddRow(tableFA, "Balanslikviditet", f.CurrentRatio?.ToString("0.00") ?? "-",
                "Omsättningstillgångar / Kortfristiga skulder.\n> 1.5 = bra, < 1 = likviditetsrisk.");

            AddSectionHeader(tableFA, "UTDELNING", "💵");
            
            string divYieldDisplay = f.DividendYield.HasValue ? $"{f.DividendYield.Value * 100:0.0} %" : "-";
            AddRow(tableFA, "Direktavkastning", divYieldDisplay,
                "Årlig utdelning / Aktiekurs.\n2-5% = normal, > 6% = kan vara riskfyllt.\n0% = ingen utdelning.");
            
            // DividendPayout lagras som ratio (0.45 = 45%)
            string divPayoutDisplay = f.DividendPayout.HasValue ? $"{f.DividendPayout.Value * 100:0} %" : "-";
            AddRow(tableFA, "Utdelningsandel", divPayoutDisplay,
                "Andel av vinsten som delas ut.\n< 50% = hållbart, > 80% = kan vara svårt att upprätthålla.");

            AddSectionHeader(tableFA, "TRENDER", "📉");
            AddRow(tableFA, "Omsättning", BoolCheck(f.Trend.RevenueGrowing),
                "Växer omsättningen över tid?\n✔ = minst 60% av åren visar tillväxt.\nGrundläggande för långsiktig framgång.");
            AddRow(tableFA, "EBIT", BoolCheck(f.Trend.EBITGrowing),
                "Växer rörelseresultatet över tid?\n✔ = bolaget blir mer lönsamt.\nViktigare än bara omsättningstillväxt.");
            AddRow(tableFA, "FCF", BoolCheck(f.Trend.FCFGrowing),
                "Växer fritt kassaflöde över tid?\n✔ = bolaget genererar mer faktiska pengar.\nBästa måttet på verklig lönsamhet.");
            AddRow(tableFA, "Marginalförbättring", BoolCheck(f.Trend.MarginImproving),
                "Förbättras rörelsemarginalen över tid?\n✔ = bolaget blir effektivare.\nVisar operationell förbättring.");
        }
        private void FillPanel1WithTA(TechnicalIndicatorsModel t)
        {
            AddSectionHeader(tableTA, "SAMMANFATTNING", "🎯");
            AddScoreBar(tableTA, "TA Score", t.TAScore, 100,
                "Technical Analysis Score (0-100 poäng)\n• 75+ = STARK KÖP (Stage 2 Bull)\n• 60-74 = KÖP (stark trend)\n• 45-59 = KÖP (swing trade)\n• 30-44 = NEUTRAL (bevaka)\n• < 30 = AVVAKTA\n\nPoäng baseras på MA-relationer, trend, momentum och RSI.");
            AddSignalRow(tableTA, "Signal", t.TASignal ?? "-");
            AddSignalRow(tableTA, "Stage", t.Stage ?? "-");

            if (lastSignalResult?.IsMomentumOverride == true)
            {
                AddRow(tableTA, "Momentum Override", "AKTIV",
                    $"Momentum Override är aktivt!\n\nDetta betyder att aktien har:\n• TA Score ≥ {SignalEngineHelper.MOMENTUM_OVERRIDE_TA_MIN}\n• Stark trendstruktur\n• RSI {SignalEngineHelper.MOMENTUM_OVERRIDE_RSI_MIN}-{SignalEngineHelper.MOMENTUM_OVERRIDE_RSI_MAX} (överköpt men stark)\n• Momentum > {SignalEngineHelper.MOMENTUM_OVERRIDE_MOMENTUM_MIN:P0}\n\nHistoriskt har starka momentum-aktier fortsatt stiga trots hög RSI.");
            }
            

            AddSectionHeader(tableTA, "GLIDANDE MEDEL", "📈");
            AddRow(tableTA, "MA40", t.MA40.ToString("0.00"),
                "40-dagars glidande medelvärde.\nVisar medelfristiga trenden (ca 2 månader).\nInstitutionella investerare bevakar denna nivå.");
            AddRow(tableTA, "MA200", t.MA200.ToString("0.00"),
                "200-dagars glidande medelvärde.\nVisar långsiktiga trenden (ca 10 månader).\nDen viktigaste trenden för långsiktiga investerare.");
            AddRow(tableTA, "Pris > MA40", BoolCheck(t.PriceAboveMA40),
                "Är aktiekursen över MA40?\n✔ = Kortsiktig uppåttrend.\n✘ = Kortsiktig nedåttrend.");
            AddRow(tableTA, "Pris > MA200", BoolCheck(t.PriceAboveMA200),
                "Är aktiekursen över MA200?\n✔ = Långsiktig uppåttrend (bull market).\n✘ = Långsiktig nedåttrend (bear market).");
            AddRow(tableTA, "MA40 > MA200", BoolCheck(t.MA40AboveMA200),
                "Är MA40 över MA200?\n✔ = Positiv trendstruktur.\n✘ = Negativ trendstruktur.\nViktigt för trendföljande strategier.");
            
            AddRow(tableTA, "Avstånd MA40", $"{t.DistanceToMA40Percent:+0.0;-0.0}%",
                $"Pris relativt MA40.\nPositivt = över MA40, negativt = under.\n> +15% = Stretched (högrisk entry)\n< -5% = Potentiellt köpläge vid pullback");
            if (t.ExtendedAboveMA40)
            {
                AddRow(tableTA, "Stretched", "Ja (+15% över MA40)",
                    "Kursen är mer än 15% över MA40.\nDetta är högrisk för ny entry.\nBättre att vänta på pullback.");
            }

            AddSectionHeader(tableTA, "TREND", "📉");
            AddRow(tableTA, "MA40 lutar upp", BoolCheck(t.MA40TrendingUp),
                "Lutar MA40 uppåt (jämfört med 5 dagar sedan)?\n✔ = Accelererande trend.\n✘ = Avtagande eller negativ trend.");
            AddRow(tableTA, "MA200 lutar upp", BoolCheck(t.MA200TrendingUp),
                "Lutar MA200 uppåt?\n✔ = Långsiktigt positiv trend.\n✘ = Långsiktigt negativ trend.");
            AddRow(tableTA, "Golden Cross", BoolCheck(t.GoldenCross),
                "MA40 korsar ÖVER MA200 (idag).\n✔ = Stark köpsignal!\nHistoriskt en av de mest pålitliga signalerna.");
            AddRow(tableTA, "Death Cross", BoolCheck(t.DeathCross),
                "MA40 korsar UNDER MA200 (idag).\n✔ = Stark säljsignal!\nIndikerar potentiell långvarig nedgång.");
            AddRow(tableTA, "2-dagars bekräftelse", BoolCheck(t.TwoDayTrendConfirmation),
                "Har kursen stängt över MA40 de senaste 2 dagarna?\n✔ = Bekräftad trend, minskar falska signaler.\n✘ = Obekräftad eller svag trend.");

            AddSectionHeader(tableTA, "MOMENTUM", "⚡");
            AddRow(tableTA, "Momentum 14d", $"{t.Momentum14:P1}",
                "Prisförändring senaste 14 dagarna.\nPositivt = uppåtmomentum.\nNegativt = nedåtmomentum.\n> 5% = starkt momentum.");
            AddRow(tableTA, "RSI 14", t.Rsi14.ToString("0"),
                "Relative Strength Index (Wilder's RSI, 14 dagar).\n< 30 = Översåld (potentiellt köpläge)\n30-70 = Neutralt\n> 70 = Överköpt (potentiellt säljläge)\nIdeal för köp: 40-60");
            
            // NYTT: ATR (Prio 2.4)
            if (t.ATR14 > 0)
            {
                AddRow(tableTA, "ATR 14", $"{t.ATR14:0.00} ({t.ATRPercent:0.0}%)",
                    "Average True Range (14 dagar).\nMäter volatilitet i kronor.\nAnvänds för dynamisk stoploss.\n2-5% = låg volatilitet\n5-10% = normal\n>10% = hög volatilitet");
            }

            AddSectionHeader(tableTA, "RISK", "⚠️");
            AddRiskScoreBar(tableTA, "Risk Score", t.RiskScore, 100,
                "Risknivå (0-100, högre = mer risk)\n• 0-29 = Låg risk ✓\n• 30-59 = Medel risk\n• 60+ = Hög risk ⚠️\n\nBaseras på volatilitet, MA-struktur, RSI-extremer, momentum och avstånd från MA40.");
            AddSignalRow(tableTA, "Risknivå", t.RiskLevel ?? "-");
            AddRow(tableTA, "Swing Typ", t.SwingType ?? "-",
                "Rekommenderad hålltid baserat på nuvarande marknadsläge:\n• Kort Swing: 2-10 dagar\n• Mellan Swing: 2-8 veckor\n• Lång Swing: 2-6 månader");

            // Blankningsdata
            if (selectedShortData != null)
            {
                AddSectionHeader(tableTA, "BLANKNING", "📉");
                
                string shortsPercent = selectedShortData.ShortsProc.HasValue 
                    ? $"{Math.Abs(selectedShortData.ShortsProc.Value):0.00} %" 
                    : "-";
                
                string shortsTrend = GetShortsTrendDescription(selectedShortData);
                
                
                AddRow(tableTA, "Blankad andel", shortsPercent,
                    "Andel av aktien som är blankad.\n> 5% = Hög blankning (varningssignal)\n> 10% = Mycket hög blankning\n\nHög blankning kan leda till 'short squeeze' vid uppgång.");
                
                AddRow(tableTA, "Antal blankare", selectedShortData.ShortsHolders?.ToString("0") ?? "-",
                    "Antal institutioner som blankar aktien.");
                
                AddRow(tableTA, "Trend (3 mån)", shortsTrend,
                    "Förändring i blankningsandel senaste 3 månaderna.\n↑ = Ökande blankning (negativt)\n↓ = Minskande blankning (positivt)");
            }

            // VOLYM-ANALYS
            AddSectionHeader(tableTA, "VOLYM", "📊");
            
            if (t.VolumeDataAvailable)
            { 
                AddRow(tableTA, "Volym-nivå", t.VolumeLevel,
                    $"Dagens volym jämfört med 20-dagars genomsnitt.\n• Mycket hög: >200%\n• Hög: 150-200%\n• Normal: 80-150%\n• Låg: 50-80%\n• Mycket låg: <50%");
                
                AddRow(tableTA, "Volym-ratio", $"{t.VolumeRatio:F2}x",
                    "Dagens volym / Genomsnitt 20 dagar.\n1.0 = normalt, 1.5 = 50% över genomsnitt.");
                
                AddScoreBar(tableTA, "Volume Score", Math.Max(0, t.VolumeScore + 5), 20,
                    "Volym-poäng (-5 till +15).\nHögre = bättre volymbekräftelse.\n\n+5p = Breakout-volym\n+5p = OBV trendar upp\n+3p = Normal/hög volym\n-3p = Låg volym\n-5p = Distribution\n-3p = OBV-divergence");
                
                // Volym-signaler
                if (t.BreakoutVolume)
                    AddRow(tableTA, "Breakout-volym", "JA",
                        "Hög volym (+50%) kombinerat med prisuppgång (+2%).\nStark bekräftelse på att uppgången är genuin!");
                
                if (t.DistributionVolume)
                    AddRow(tableTA, "Distribution", "VARNING",
                        "Hög volym (+50%) kombinerat med prisnedgång (-2%).\nInstitutioner kan vara på väg ut!");
                
                if (t.OBVDivergence)
                    AddRow(tableTA, "OBV-divergence", "VARNING",
                        "Priset stiger men OBV (On-Balance Volume) faller.\nDold svaghet - köptrycket avtar trots prisuppgång.");
                
                if (t.LowVolumeWarning)
                    AddRow(tableTA, "Låg volym", $"{t.VolumeRatio:F2}x",
                        "Volym under 60% av genomsnitt.\nUppgångar utan volym är svagare.");
                
                // OBV-trend
                AddRow(tableTA, "OBV-trend", t.OBVTrendingUp ? "↑ Uppåt" : "↓ Nedåt",
                    "On-Balance Volume trend (20 dagar).\n↑ = Köptryck dominerar\n↓ = Säljtryck dominerar");
            }
            else
            {
                AddRow(tableTA, "Volymdata", "Saknas",
                    "Ingen tillförlitlig volymdata tillgänglig för detta instrument.");
            }
        }
        private void AddRiskScoreBar(TableLayoutPanel table, string label, int score, int maxScore, string? tooltip = null)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

            var lbl1 = new Label
            {
                Text = tooltip != null ? $"{label} ℹ️" : label,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(3),
                ForeColor = Color.FromArgb(60, 60, 60),
                Cursor = tooltip != null ? Cursors.Help : Cursors.Default
            };

            if (tooltip != null)
            {
                toolTip.SetToolTip(lbl1, tooltip);
            }

            var panel = new Panel
            {
                Height = 20,
                Width = 150,
                BackColor = Color.FromArgb(230, 230, 230),
                Margin = new Padding(3)
            };

            int fillWidth = maxScore > 0 ? (int)((double)score / maxScore * 150) : 0;

            Color barColor = score >= 60 ? Color.FromArgb(244, 67, 54) :   // High risk = red
                             score >= 30 ? Color.FromArgb(255, 193, 7) :   // Medium risk = yellow
                             Color.FromArgb(76, 175, 80);                   // Low risk = green

            var fill = new Panel
            {
                Height = 20,
                Width = Math.Min(fillWidth, 150),
                BackColor = barColor,
                Dock = DockStyle.Left
            };

            var scoreLbl = new Label
            {
                Text = $"{score}",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            fill.Controls.Add(scoreLbl);
            panel.Controls.Add(fill);
            table.Controls.Add(lbl1, 0, row);
            table.Controls.Add(panel, 1, row);
        }
        private void AddHeader(TableLayoutPanel table, string title)
        {
            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            table.Controls.Add(lbl, 0, row);
            table.SetColumnSpan(lbl, 2);
        }
        private void AddRow(TableLayoutPanel table, string label, string value, string? tooltip = null)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lbl1 = new Label
            {
                Text = tooltip != null ? $"{label} ℹ️" : label,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(3),
                Cursor = tooltip != null ? Cursors.Help : Cursors.Default
            };

            var lbl2 = new Label
            {
                Text = value,
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                Margin = new Padding(3)
            };

            if (tooltip != null)
            {
                toolTip.SetToolTip(lbl1, tooltip);
            }

            if (value == "✔")
            {
                lbl2.ForeColor = Color.Green;
            }
            else if (value == "✘")
            {
                lbl2.ForeColor = Color.Red;
            }

            table.Controls.Add(lbl1, 0, row);
            table.Controls.Add(lbl2, 1, row);
        }
        private string FormatPct(decimal? v)
        {
            return v.HasValue ? $"{v.Value * 100:0.0} %" : "-";
        }
        private string BoolCheck(bool? b)
        {
            if (b == true) return "✔";
            if (b == false) return "✘";
            return "-";
        }

        private string GetShortsTrendDescription(ShortEntry? shorts)
        {
            if (shorts?.Trend3m == null) return "-";
            
            var trend = shorts.Trend3m.Value;
            if (trend > 20) return $"↑ Stark ökning (+{trend:0}%)";
            if (trend > 5) return $"↑ Ökning (+{trend:0}%)";
            if (trend < -20) return $"↓ Stark minskning ({trend:0}%)";
            if (trend < -5) return $"↓ Minskning ({trend:0}%)";
            return $"→ Stabil ({trend:0}%)";
        }
        private void AddSectionHeader(TableLayoutPanel table, string title, string emoji = "")
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

            var panel = new Panel
            {
                BackColor = Color.FromArgb(45, 65, 95),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 0, 4)
            };

            var lbl = new Label
            {
                Text = $"{emoji} {title}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            panel.Controls.Add(lbl);
            table.Controls.Add(panel, 0, row);
            table.SetColumnSpan(panel, 2);
        }
        private void AddScoreBar(TableLayoutPanel table, string label, int score, int maxScore, string? tooltip = null)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

            var lbl1 = new Label
            {
                Text = tooltip != null ? $"{label} ℹ️" : label,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(3),
                ForeColor = Color.FromArgb(60, 60, 60),
                Cursor = tooltip != null ? Cursors.Help : Cursors.Default
            };

            if (tooltip != null)
            {
                toolTip.SetToolTip(lbl1, tooltip);
            }

            var panel = new Panel
            {
                Height = 20,
                Width = 150,
                BackColor = Color.FromArgb(230, 230, 230),
                Margin = new Padding(3)
            };

            int fillWidth = maxScore > 0 ? (int)((double)score / maxScore * 150) : 0;
            Color barColor = score >= maxScore * 0.7 ? Color.FromArgb(76, 175, 80) :
                             score >= maxScore * 0.4 ? Color.FromArgb(255, 193, 7) :
                             Color.FromArgb(244, 67, 54);

            var fill = new Panel
            {
                Height = 20,
                Width = Math.Min(fillWidth, 150),
                BackColor = barColor,
                Dock = DockStyle.Left
            };

            var scoreLbl = new Label
            {
                Text = $"{score}",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            fill.Controls.Add(scoreLbl);
            panel.Controls.Add(fill);
            table.Controls.Add(lbl1, 0, row);
            table.Controls.Add(panel, 1, row);
        }
        private void AddSignalRow(TableLayoutPanel table, string label, string signal)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

            var lbl1 = new Label
            {
                Text = label,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(3),
                ForeColor = Color.FromArgb(60, 60, 60)
            };

            bool isPositive = signal.Contains("KÖP") || signal.Contains("Stark") || signal.Contains("Bull");
            bool isNegative = signal.Contains("UNDVIK") || signal.Contains("Bear") || signal.Contains("Death");

            var lbl2 = new Label
            {
                Text = signal,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(3),
                ForeColor = isPositive ? Color.FromArgb(46, 125, 50) :
                           isNegative ? Color.FromArgb(198, 40, 40) :
                           Color.FromArgb(245, 127, 23)
            };

            table.Controls.Add(lbl1, 0, row);
            table.Controls.Add(lbl2, 1, row);
        }
        private async void btnAddPdf_Click(object sender, EventArgs e)
        {
            try
            {
                btnAddPdf.Enabled = false;

                if (selectedCompanyName == null || selectedStockPrice == null || selectedKpiSummary == null || selectedReport == null)
                {
                    MessageBox.Show("Välj ett bolag och analysera först.");
                    return;
                }
                
                var nextDividend = selectedInsId.HasValue ? await getCalendarUseCase.GetNextDividendAsync(selectedInsId.Value) : null;
                var nextReport = selectedInsId.HasValue ? await getCalendarUseCase.GetNextReportAsync(selectedInsId.Value) : null;
                
                selectedInsiderData = selectedInsId.HasValue ? await getInsidersUseCase.GetByInsIdAsync(selectedInsId.Value) : null;
                
                string? branchName = selectedInstrument != null ? getMetadataUseCase.GetBranchName(selectedInstrument.BranchId) : null;
                string? sectorName = selectedInstrument != null ? getMetadataUseCase.GetSectorName(selectedInstrument.SectorId) : null;
                string? marketName = selectedInstrument != null ? getMetadataUseCase.GetMarketName(selectedInstrument.MarketId) : null;

                var generatedHtmlContent = PdfHtmlBuilder.Build(
                    company: selectedCompanyName, 
                    f: fundamentalModel,
                    t: technicalIndicatorsModel,
                    reports: selectedReport,
                    kpi: selectedKpiSummary,
                    prices: selectedStockPrice,
                    shorts: selectedShortData,
                    insId: selectedInsId,
                    ticker: selectedInstrument?.Ticker,
                    branch: branchName,
                    sector: sectorName,
                    market: marketName,
                    nextDividend: nextDividend,
                    nextReport: nextReport,
                    insiders: selectedInsiderData
                );

                var pdfResult = await fileConversionUseCase.ExecuteUseCaseAsync(generatedHtmlContent);

                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string filePath = Path.Combine(desktopPath, $"{selectedCompanyName}.pdf");
                File.WriteAllBytes(filePath, pdfResult.PdfByte);
                MessageBox.Show($"PDF skapad!\n\nSparad på:\n{filePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ett fel uppstod vid PDF-generering:\n{ex.Message}");
            }
            finally
            {
                btnAddPdf.Enabled = true;
            }
        }

        private async Task RunPositionOrderSelectedStock()
        {
            if (selectedInsId == null || selectedCompanyName == null)
            {
                MessageBox.Show("Välj ett bolag först.", "Ingen data");
                return;
            }

            // Se till att vi har analysdata
            if (fundamentalModel == null || technicalIndicatorsModel == null)
            {
                fundamentalModel = BorsdataFundamentalEngineHelper.Build(selectedReport!, selectedKpiSummary!, selectedCompanyName);
                technicalIndicatorsModel = BorsdataTechnicalEngineHelper.Build(selectedStockPrice!);
            }


            using var inputDialog = new PositionInputForm(selectedCompanyName);
            if (inputDialog.ShowDialog() != DialogResult.OK)
                return;

            int shares = inputDialog.Shares;
            decimal buyPrice = inputDialog.BuyPrice;
            DateTime buyDate = inputDialog.BuyDate;

            try
            {
                this.Cursor = Cursors.WaitCursor;

                decimal currentPrice = selectedStockPrice?.StockPricesList?.LastOrDefault()?.C ?? 0;
                
                if (currentPrice <= 0)
                {
                    MessageBox.Show("Kunde inte hämta aktuellt pris. Försök igen.", "Fel");
                    return;
                }

                var priceBars = selectedStockPrice?.StockPricesList?
                    .Where(p => p.D != null && p.C.HasValue && p.H.HasValue && p.L.HasValue)
                    .Select(p => (
                        Date: DateTime.TryParse(p.D, out var d) ? d : DateTime.MinValue,
                        Close: p.C!.Value,
                        High: p.H!.Value,
                        Low: p.L!.Value
                    ))
                    .Where(x => x.Date > DateTime.MinValue)
                    .OrderBy(x => x.Date)
                    .ToList() ?? new List<(DateTime, decimal, decimal, decimal)>();

                if (priceBars.Count < 50)
                {
                    MessageBox.Show($"För lite prisdata ({priceBars.Count} dagar). Behöver minst 50 dagar för analys.", "Varning");
                    return;
                }

                DateTime? nextReportDateForGuardrail = null;
                if (selectedInstrument != null)
                {
                    var nextReport = await getCalendarUseCase.GetNextReportAsync(selectedInstrument.InsId);
                    nextReportDateForGuardrail = nextReport?.ReportDate;
                }

                var analysis = PositionAdvisorHelper.Analyze(
                    buyPrice,
                    shares,
                    currentPrice,
                    fundamentalModel,
                    technicalIndicatorsModel,
                    buyDate,
                    priceBars,
                    reductionStepsTaken: 0,
                    addOnStepsTaken: 0,
                    nextReportDate: nextReportDateForGuardrail
                );
                analysis.Name = selectedCompanyName;
                analysis.Ticker = selectedInstrument?.Ticker ?? "";

                ShowPositionAnalysisResult(analysis);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Analysfel: {ex.Message}", "Fel");
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void ShowPositionAnalysisResult(PositionAnalysisModel analysis)
        {
            using var resultDialog = new PositionResultForm(analysis);
            resultDialog.ShowDialog(this);
        }

        private async Task ShowReportWarning(int insId)
        {
            try
            {
                var nextReport = await getCalendarUseCase.GetNextReportAsync(insId);
                
                if (nextReport == null)
                {
                    AddSectionHeader(tableConclusion, "RAPPORTKALENDER", "");
                    AddRow(tableConclusion, "Nästa rapport", "Ingen kommande rapport hittad");
                    return;
                }

                var warning = ReportWarningHelper.AnalyzeReportRisk(nextReport.ReportDate);


                Color warningColor = warning.Level switch
                {
                    WarningLevel.Danger => Color.FromArgb(211, 47, 47),   // Red
                    WarningLevel.Warning => Color.FromArgb(245, 127, 23), // Orange
                    WarningLevel.Safe => Color.FromArgb(46, 125, 50),     // Green
                    _ => Color.FromArgb(158, 158, 158)                     // Gray
                };

                AddSectionHeader(tableConclusion, "RAPPORTVARNING", "");

                int row = tableConclusion.RowCount++;
                tableConclusion.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                var warningLabel = new Label
                {
                    Text = warning.Message,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = warningColor,
                    AutoSize = true,
                    Margin = new Padding(3)
                };

                tableConclusion.Controls.Add(warningLabel, 0, row);
                tableConclusion.SetColumnSpan(warningLabel, 2);

                // Visa datum
                if (nextReport.ReportDate.HasValue)
                {
                    AddRow(tableConclusion, "Rapportdatum", nextReport.ReportDate.Value.ToString("yyyy-MM-dd"));
                }

                // Visa rekommendation om det finns
                if (!string.IsNullOrEmpty(warning.Recommendation))
                {
                    AddRow(tableConclusion, "Rekommendation", warning.Recommendation);
                }

                if (nextReport.ReportType != null)
                {
                    AddRow(tableConclusion, "Rapporttyp", nextReport.ReportTypeName);
                }
            }
            catch (Exception ex)
            {
                AddSectionHeader(tableConclusion, "RAPPORTKALENDER", "");
                AddRow(tableConclusion, "Status", $"Kunde inte hämta: {ex.Message}");
                Console.WriteLine($"Kunde inte hämta rapportkalender: {ex.Message}");
            }
        }
        private async Task ShowDividendCalendar(int insId)
        {
            try
            {
                var nextDividend = await getCalendarUseCase.GetNextDividendAsync(insId);

                AddSectionHeader(tableConclusion, "UTDELNINGSKALENDER", "");

                // Om ingen kommande utdelning hittades
                if (nextDividend == null)
                {
                    AddRow(tableConclusion, "Nästa utdelning", "Ingen kommande utdelning hittad");
                    return;
                }

                // Visa ex-datum (viktigt datum!)
                if (nextDividend.ExDate.HasValue)
                {
                    var daysUntil = (nextDividend.ExDate.Value - DateTime.Today).Days;
                    string exDateText = $"{nextDividend.ExDate.Value:yyyy-MM-dd}";

                    if (daysUntil > 0)
                        exDateText += $" (om {daysUntil} dagar)";
                    else if (daysUntil == 0)
                        exDateText += " (idag!)";
                    else
                        exDateText += $" (var {Math.Abs(daysUntil)} dagar sedan)";

                    AddRow(tableConclusion, "Ex-datum", exDateText,
                        "Ex-datum är sista dagen du kan köpa aktien för att få utdelning. Köp senast dagen innan!");
                }

                // Visa utdelningsbelopp
                if (nextDividend.Dividend.HasValue)
                {
                    string dividendText = $"{nextDividend.Dividend.Value:F2} SEK/aktie";
                    AddRow(tableConclusion, "Utdelning", dividendText);
                }

                if (nextDividend.Dividend.HasValue && selectedStockPrice?.StockPricesList?.LastOrDefault()?.C != null)
                {
                    decimal currentPrice = selectedStockPrice.StockPricesList.Last().C.Value;
                    decimal yieldPercent = (nextDividend.Dividend.Value / currentPrice) * 100;

                    Color yieldColor = yieldPercent >= 5 ? Color.FromArgb(76, 175, 80) :   // Green (high yield)
                                      yieldPercent >= 3 ? Color.FromArgb(245, 127, 23) :   // Orange (medium)
                                      Color.FromArgb(158, 158, 158);                       // Gray (low)

                    AddRowWithColor(tableConclusion, "Direktavkastning", $"{yieldPercent:F2}%", yieldColor,
                        "Direktavkastning = Utdelning / Aktiepris. >5% är högt, 3-5% är bra, <3% är lågt.");
                }

                if (nextDividend.PaymentDate.HasValue)
                {
                    AddRow(tableConclusion, "Utbetalning", nextDividend.PaymentDate.Value.ToString("yyyy-MM-dd"),
                        "Datum när pengarna sätts in på ditt konto");
                }

                // Visa currency om inte SEK
                if (!string.IsNullOrEmpty(nextDividend.Currency) && nextDividend.Currency != "SEK")
                {
                    AddRow(tableConclusion, "Valuta", nextDividend.Currency);
                }

                if (nextDividend.ExDate.HasValue)
                {
                    var daysUntil = (nextDividend.ExDate.Value - DateTime.Today).Days;

                    if (daysUntil >= 0 && daysUntil <= 2)
                    {
                        int row = tableConclusion.RowCount++;
                        tableConclusion.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                        var warningLabel = new Label
                        {
                            Text = daysUntil == 0
                                ? "⚠️ SISTA DAGEN för utdelning - köp idag!"
                                : $"⚠️ Utdelning om {daysUntil} dag(ar) - agera snabbt om du vill ha den!",
                            Font = new Font("Segoe UI", 9, FontStyle.Bold),
                            ForeColor = Color.FromArgb(230, 81, 0),
                            AutoSize = true,
                            Margin = new Padding(3, 8, 3, 3)
                        };

                        tableConclusion.Controls.Add(warningLabel, 0, row);
                        tableConclusion.SetColumnSpan(warningLabel, 2);
                    }
                }
            }
            catch (Exception ex)
            {
                AddSectionHeader(tableConclusion, "UTDELNINGSKALENDER", "");
                AddRow(tableConclusion, "Status", $"Kunde inte hämta: {ex.Message}");
                Console.WriteLine($"Kunde inte hämta utdelningskalender: {ex.Message}");
            }
        }

        private void ShowInsiderActivity()
        {
            AddSectionHeader(tableConclusion, "INSIDERHANDEL", "👤");

            if (selectedInsiderData == null || selectedInsiderData.Count == 0)
            {
                AddRow(tableConclusion, "Senaste 90 dagar", "Ingen insiderhandel rapporterad");
                return;
            }

            var buys = selectedInsiderData.Where(i => i.IsBuy).ToList();
            var sells = selectedInsiderData.Where(i => i.IsSell).ToList();
            decimal totalBuyAmount = buys.Sum(i => i.Amount ?? 0);
            decimal totalSellAmount = sells.Sum(i => i.Amount ?? 0);
            bool isNetBuy = totalBuyAmount > totalSellAmount;

            // Sammanfattning
            AddRow(tableConclusion, "Transaktioner", $"{selectedInsiderData.Count} st (senaste 90 dagar)",
                "Antal insidertransaktioner rapporterade till Finansinspektionen.\nFler köp = insiders tror på bolaget.\nFler sälj = kan vara varningssignal.");

            Color buyColor = Color.FromArgb(46, 125, 50);
            Color sellColor = Color.FromArgb(198, 40, 40);

            if (buys.Count > 0)
                AddRowWithColor(tableConclusion, "Köp", $"{buys.Count} st ({totalBuyAmount:N0} SEK)", buyColor,
                    "Insiderköp. Positiv signal – personer med insyn köper.");
            if (sells.Count > 0)
                AddRowWithColor(tableConclusion, "Sälj", $"{sells.Count} st ({totalSellAmount:N0} SEK)", sellColor,
                    "Insidersälj. Kan vara skatteplanering, men flera sälj samtidigt = varning.");

            // Nettosignal
            string netText = isNetBuy ? "NETTO KÖP ✔" : "NETTO SÄLJ ⚠";
            AddRowWithColor(tableConclusion, "Netto", netText, isNetBuy ? buyColor : sellColor,
                "Netto = Totalt köpbelopp minus säljbelopp.\nNetto KÖP = insiders köper mer än de säljer (positivt).\nNetto SÄLJ = insiders säljer mer (varningssignal).");

            // Visa alla transaktioner
            foreach (var insider in selectedInsiderData)
            {
                string typeIcon = insider.IsBuy ? "🟢" : "🔴";
                string amountText = insider.Amount.HasValue ? $"{insider.Amount.Value:N0} SEK" : "-";
                string label = $"{typeIcon} {insider.FormattedDate}";
                string value = $"{insider.OwnerName ?? "-"} ({insider.OwnerPosition ?? "-"}) – {amountText}";
                
                AddRow(tableConclusion, label, value,
                    $"Person: {insider.OwnerName ?? "-"}\nRoll: {insider.OwnerPosition ?? "-"}\nTyp: {insider.TransactionTypeName ?? "-"}\nVolym: {insider.Shares?.ToString("N0") ?? "-"} aktier\nPris: {insider.Price?.ToString("N2") ?? "-"} SEK\nBelopp: {amountText}");
            }
        }

        private void AddRowWithColor(TableLayoutPanel table, string label, string value, Color valueColor, string? tooltip = null)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lbl1 = new Label
            {
                Text = tooltip != null ? $"{label} ℹ️" : label,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(3),
                Cursor = tooltip != null ? Cursors.Help : Cursors.Default
            };

            var lbl2 = new Label
            {
                Text = value,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = valueColor,
                Margin = new Padding(3)
            };

            if (tooltip != null)
            {
                toolTip.SetToolTip(lbl1, tooltip);
            }

            table.Controls.Add(lbl1, 0, row);
            table.Controls.Add(lbl2, 1, row);
        }
        
    }
}

