namespace StockMarketForm
{
    partial class StockMarketForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            splitContainer1 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            borsdatagridview = new DataGridView();
            Bolag = new DataGridViewTextBoxColumn();
            Ticker = new DataGridViewTextBoxColumn();
            Valuta = new DataGridViewTextBoxColumn();
            Listad = new DataGridViewTextBoxColumn();
            borsdatagridContextMenu = new ContextMenuStrip(components);
            contextMenuSeparator = new ToolStripSeparator();
            positionToolStripMenuItem = new ToolStripMenuItem();
            splitContainer3 = new SplitContainer();
            RowDataTab = new TabControl();
            kursgrafTab = new TabPage();
            stockChartPlot = new ScottPlot.WinForms.FormsPlot();
            peHistoryTab = new TabPage();
            kpiChartPlot = new ScottPlot.WinForms.FormsPlot();
            stockPricesTab = new TabPage();
            stockPricesGrid = new DataGridView();
            kpiTab = new TabPage();
            kpiGrid = new DataGridView();
            reportTab = new TabPage();
            undereporttab = new TabControl();
            tabPage1 = new TabPage();
            reportGridYear = new DataGridView();
            undertabPage2 = new TabPage();
            reportGridQuarter = new DataGridView();
            tabPage3 = new TabPage();
            reportGridR12 = new DataGridView();
            splitContainer4 = new SplitContainer();
            textBoxSearch = new TextBox();
            splitContainer5 = new SplitContainer();
            btnAnalysis = new Button();
            btnAddPdf = new Button();
            splitContainer6 = new SplitContainer();
            splitContainer7 = new SplitContainer();
            tableTA = new TableLayoutPanel();
            tableFA = new TableLayoutPanel();
            tableConclusion = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)borsdatagridview).BeginInit();
            borsdatagridContextMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            RowDataTab.SuspendLayout();
            kursgrafTab.SuspendLayout();
            peHistoryTab.SuspendLayout();
            stockPricesTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stockPricesGrid).BeginInit();
            kpiTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kpiGrid).BeginInit();
            reportTab.SuspendLayout();
            undereporttab.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reportGridYear).BeginInit();
            undertabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reportGridQuarter).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reportGridR12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer4).BeginInit();
            splitContainer4.Panel1.SuspendLayout();
            splitContainer4.Panel2.SuspendLayout();
            splitContainer4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer5).BeginInit();
            splitContainer5.Panel1.SuspendLayout();
            splitContainer5.Panel2.SuspendLayout();
            splitContainer5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer6).BeginInit();
            splitContainer6.Panel1.SuspendLayout();
            splitContainer6.Panel2.SuspendLayout();
            splitContainer6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer7).BeginInit();
            splitContainer7.Panel1.SuspendLayout();
            splitContainer7.Panel2.SuspendLayout();
            splitContainer7.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer6);
            splitContainer1.Size = new Size(1332, 702);
            splitContainer1.SplitterDistance = 793;
            splitContainer1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(borsdatagridview);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(splitContainer3);
            splitContainer2.Size = new Size(793, 702);
            splitContainer2.SplitterDistance = 316;
            splitContainer2.TabIndex = 0;
            // 
            // borsdatagridview
            // 
            borsdatagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.LightGray;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            borsdatagridview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            borsdatagridview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            borsdatagridview.Columns.AddRange(new DataGridViewColumn[] { Bolag, Ticker, Valuta, Listad });
            borsdatagridview.ContextMenuStrip = borsdatagridContextMenu;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            borsdatagridview.DefaultCellStyle = dataGridViewCellStyle2;
            borsdatagridview.Dock = DockStyle.Fill;
            borsdatagridview.GridColor = Color.Black;
            borsdatagridview.Location = new Point(0, 0);
            borsdatagridview.MultiSelect = false;
            borsdatagridview.Name = "borsdatagridview";
            borsdatagridview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            borsdatagridview.Size = new Size(793, 316);
            borsdatagridview.TabIndex = 0;
            borsdatagridview.CellClick += borsdatagridview_CellClick;
            // 
            // Bolag
            // 
            Bolag.DataPropertyName = "Name";
            Bolag.FillWeight = 200F;
            Bolag.HeaderText = "Bolag";
            Bolag.Name = "Bolag";
            Bolag.ReadOnly = true;
            // 
            // Ticker
            // 
            Ticker.DataPropertyName = "Ticker";
            Ticker.HeaderText = "Ticker";
            Ticker.Name = "Ticker";
            // 
            // Valuta
            // 
            Valuta.DataPropertyName = "StockPriceCurrency";
            Valuta.HeaderText = "Valuta";
            Valuta.Name = "Valuta";
            // 
            // Listad
            // 
            Listad.DataPropertyName = "ListingDate";
            Listad.HeaderText = "Listad";
            Listad.Name = "Listad";
            // 
            // borsdatagridContextMenu
            // 
            borsdatagridContextMenu.Items.AddRange(new ToolStripItem[] { contextMenuSeparator, positionToolStripMenuItem });
            borsdatagridContextMenu.Name = "borsdatagridContextMenu";
            borsdatagridContextMenu.Size = new Size(290, 34);
            // 
            // contextMenuSeparator
            // 
            contextMenuSeparator.Name = "contextMenuSeparator";
            contextMenuSeparator.Size = new Size(286, 6);
            // 
            // positionToolStripMenuItem
            // 
            positionToolStripMenuItem.Font = new Font("Segoe UI", 10F);
            positionToolStripMenuItem.Name = "positionToolStripMenuItem";
            positionToolStripMenuItem.Size = new Size(289, 24);
            positionToolStripMenuItem.Text = "📊 Öppen position – vad göra nu?";
            positionToolStripMenuItem.Click += positionToolStripMenuItem_Click;
            // 
            // splitContainer3
            // 
            splitContainer3.Dock = DockStyle.Fill;
            splitContainer3.Location = new Point(0, 0);
            splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(RowDataTab);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(splitContainer4);
            splitContainer3.Size = new Size(793, 382);
            splitContainer3.SplitterDistance = 641;
            splitContainer3.TabIndex = 0;
            // 
            // RowDataTab
            // 
            RowDataTab.Controls.Add(kursgrafTab);
            RowDataTab.Controls.Add(peHistoryTab);
            RowDataTab.Controls.Add(stockPricesTab);
            RowDataTab.Controls.Add(kpiTab);
            RowDataTab.Controls.Add(reportTab);
            RowDataTab.Dock = DockStyle.Fill;
            RowDataTab.Location = new Point(0, 0);
            RowDataTab.Name = "RowDataTab";
            RowDataTab.SelectedIndex = 0;
            RowDataTab.Size = new Size(641, 382);
            RowDataTab.TabIndex = 0;
            // 
            // kursgrafTab
            // 
            kursgrafTab.Controls.Add(stockChartPlot);
            kursgrafTab.Location = new Point(4, 24);
            kursgrafTab.Name = "kursgrafTab";
            kursgrafTab.Padding = new Padding(3);
            kursgrafTab.Size = new Size(633, 354);
            kursgrafTab.TabIndex = 0;
            kursgrafTab.Text = "Kursgraf";
            kursgrafTab.UseVisualStyleBackColor = true;
            // 
            // stockChartPlot
            // 
            stockChartPlot.DisplayScale = 1.25F;
            stockChartPlot.Dock = DockStyle.Fill;
            stockChartPlot.Location = new Point(3, 3);
            stockChartPlot.Name = "stockChartPlot";
            stockChartPlot.Size = new Size(627, 348);
            stockChartPlot.TabIndex = 0;
            // 
            // peHistoryTab
            // 
            peHistoryTab.Controls.Add(kpiChartPlot);
            peHistoryTab.Location = new Point(4, 24);
            peHistoryTab.Name = "peHistoryTab";
            peHistoryTab.Padding = new Padding(3);
            peHistoryTab.Size = new Size(633, 354);
            peHistoryTab.TabIndex = 1;
            peHistoryTab.Text = "P/E-historik";
            peHistoryTab.UseVisualStyleBackColor = true;
            // 
            // kpiChartPlot
            // 
            kpiChartPlot.DisplayScale = 1.25F;
            kpiChartPlot.Dock = DockStyle.Fill;
            kpiChartPlot.Location = new Point(3, 3);
            kpiChartPlot.Name = "kpiChartPlot";
            kpiChartPlot.Size = new Size(627, 348);
            kpiChartPlot.TabIndex = 0;
            // 
            // stockPricesTab
            // 
            stockPricesTab.Controls.Add(stockPricesGrid);
            stockPricesTab.Location = new Point(4, 24);
            stockPricesTab.Name = "stockPricesTab";
            stockPricesTab.Padding = new Padding(3);
            stockPricesTab.Size = new Size(633, 354);
            stockPricesTab.TabIndex = 2;
            stockPricesTab.Text = "Kursdata";
            stockPricesTab.UseVisualStyleBackColor = true;
            // 
            // stockPricesGrid
            // 
            stockPricesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            stockPricesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            stockPricesGrid.Dock = DockStyle.Fill;
            stockPricesGrid.Location = new Point(3, 3);
            stockPricesGrid.Name = "stockPricesGrid";
            stockPricesGrid.Size = new Size(627, 348);
            stockPricesGrid.TabIndex = 0;
            // 
            // kpiTab
            // 
            kpiTab.Controls.Add(kpiGrid);
            kpiTab.Location = new Point(4, 24);
            kpiTab.Name = "kpiTab";
            kpiTab.Padding = new Padding(3);
            kpiTab.Size = new Size(633, 354);
            kpiTab.TabIndex = 1;
            kpiTab.Text = "Nyckeltal (KPI)";
            kpiTab.UseVisualStyleBackColor = true;
            // 
            // kpiGrid
            // 
            kpiGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            kpiGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kpiGrid.Dock = DockStyle.Fill;
            kpiGrid.Location = new Point(3, 3);
            kpiGrid.Name = "kpiGrid";
            kpiGrid.Size = new Size(627, 348);
            kpiGrid.TabIndex = 0;
            // 
            // reportTab
            // 
            reportTab.Controls.Add(undereporttab);
            reportTab.Location = new Point(4, 24);
            reportTab.Name = "reportTab";
            reportTab.Padding = new Padding(3);
            reportTab.Size = new Size(633, 354);
            reportTab.TabIndex = 2;
            reportTab.Text = "Rapporter";
            reportTab.UseVisualStyleBackColor = true;
            // 
            // undereporttab
            // 
            undereporttab.Controls.Add(tabPage1);
            undereporttab.Controls.Add(undertabPage2);
            undereporttab.Controls.Add(tabPage3);
            undereporttab.Dock = DockStyle.Fill;
            undereporttab.Location = new Point(3, 3);
            undereporttab.Name = "undereporttab";
            undereporttab.SelectedIndex = 0;
            undereporttab.Size = new Size(627, 348);
            undereporttab.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(reportGridYear);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(619, 320);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Årsrapporter";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // reportGridYear
            // 
            reportGridYear.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            reportGridYear.Dock = DockStyle.Fill;
            reportGridYear.Location = new Point(3, 3);
            reportGridYear.Name = "reportGridYear";
            reportGridYear.Size = new Size(613, 314);
            reportGridYear.TabIndex = 0;
            // 
            // undertabPage2
            // 
            undertabPage2.Controls.Add(reportGridQuarter);
            undertabPage2.Location = new Point(4, 24);
            undertabPage2.Name = "undertabPage2";
            undertabPage2.Padding = new Padding(3);
            undertabPage2.Size = new Size(619, 320);
            undertabPage2.TabIndex = 1;
            undertabPage2.Text = "Kvartalsrapporter";
            undertabPage2.UseVisualStyleBackColor = true;
            // 
            // reportGridQuarter
            // 
            reportGridQuarter.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            reportGridQuarter.Dock = DockStyle.Fill;
            reportGridQuarter.Location = new Point(3, 3);
            reportGridQuarter.Name = "reportGridQuarter";
            reportGridQuarter.Size = new Size(613, 314);
            reportGridQuarter.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(reportGridR12);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(619, 320);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "R12";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // reportGridR12
            // 
            reportGridR12.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            reportGridR12.Dock = DockStyle.Fill;
            reportGridR12.Location = new Point(3, 3);
            reportGridR12.Name = "reportGridR12";
            reportGridR12.Size = new Size(613, 314);
            reportGridR12.TabIndex = 0;
            // 
            // splitContainer4
            // 
            splitContainer4.Dock = DockStyle.Fill;
            splitContainer4.Location = new Point(0, 0);
            splitContainer4.Name = "splitContainer4";
            splitContainer4.Orientation = Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            splitContainer4.Panel1.Controls.Add(textBoxSearch);
            // 
            // splitContainer4.Panel2
            // 
            splitContainer4.Panel2.Controls.Add(splitContainer5);
            splitContainer4.Size = new Size(148, 382);
            splitContainer4.SplitterDistance = 25;
            splitContainer4.TabIndex = 0;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Dock = DockStyle.Fill;
            textBoxSearch.Location = new Point(0, 0);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(148, 23);
            textBoxSearch.TabIndex = 0;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // splitContainer5
            // 
            splitContainer5.Dock = DockStyle.Fill;
            splitContainer5.Location = new Point(0, 0);
            splitContainer5.Name = "splitContainer5";
            splitContainer5.Orientation = Orientation.Horizontal;
            // 
            // splitContainer5.Panel1
            // 
            splitContainer5.Panel1.Controls.Add(btnAnalysis);
            // 
            // splitContainer5.Panel2
            // 
            splitContainer5.Panel2.Controls.Add(btnAddPdf);
            splitContainer5.Size = new Size(148, 353);
            splitContainer5.SplitterDistance = 168;
            splitContainer5.TabIndex = 0;
            // 
            // btnAnalysis
            // 
            btnAnalysis.BackColor = Color.DarkSeaGreen;
            btnAnalysis.Dock = DockStyle.Fill;
            btnAnalysis.Enabled = false;
            btnAnalysis.Location = new Point(0, 0);
            btnAnalysis.Name = "btnAnalysis";
            btnAnalysis.Size = new Size(148, 168);
            btnAnalysis.TabIndex = 0;
            btnAnalysis.Text = "Analysera FA + TA";
            btnAnalysis.UseVisualStyleBackColor = false;
            btnAnalysis.Click += btnAnalysis_Click;
            // 
            // btnAddPdf
            // 
            btnAddPdf.Dock = DockStyle.Fill;
            btnAddPdf.Enabled = false;
            btnAddPdf.Location = new Point(0, 0);
            btnAddPdf.Name = "btnAddPdf";
            btnAddPdf.Size = new Size(148, 181);
            btnAddPdf.TabIndex = 0;
            btnAddPdf.Text = "Ladda ner PDF";
            btnAddPdf.UseVisualStyleBackColor = true;
            btnAddPdf.Click += btnAddPdf_Click;
            // 
            // splitContainer6
            // 
            splitContainer6.Dock = DockStyle.Fill;
            splitContainer6.Location = new Point(0, 0);
            splitContainer6.Name = "splitContainer6";
            splitContainer6.Orientation = Orientation.Horizontal;
            // 
            // splitContainer6.Panel1
            // 
            splitContainer6.Panel1.Controls.Add(splitContainer7);
            // 
            // splitContainer6.Panel2
            // 
            splitContainer6.Panel2.AutoScroll = true;
            splitContainer6.Panel2.BackColor = SystemColors.ControlDark;
            splitContainer6.Panel2.Controls.Add(tableConclusion);
            splitContainer6.Size = new Size(535, 702);
            splitContainer6.SplitterDistance = 448;
            splitContainer6.TabIndex = 0;
            // 
            // splitContainer7
            // 
            splitContainer7.Dock = DockStyle.Fill;
            splitContainer7.Location = new Point(0, 0);
            splitContainer7.Name = "splitContainer7";
            splitContainer7.Orientation = Orientation.Horizontal;
            // 
            // splitContainer7.Panel1
            // 
            splitContainer7.Panel1.AutoScroll = true;
            splitContainer7.Panel1.BackColor = SystemColors.ActiveBorder;
            splitContainer7.Panel1.Controls.Add(tableTA);
            // 
            // splitContainer7.Panel2
            // 
            splitContainer7.Panel2.AutoScroll = true;
            splitContainer7.Panel2.BackColor = Color.LightGray;
            splitContainer7.Panel2.Controls.Add(tableFA);
            splitContainer7.Size = new Size(535, 448);
            splitContainer7.SplitterDistance = 232;
            splitContainer7.TabIndex = 0;
            // 
            // tableTA
            // 
            tableTA.AutoSize = true;
            tableTA.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableTA.ColumnCount = 2;
            tableTA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableTA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableTA.Dock = DockStyle.Top;
            tableTA.Location = new Point(0, 0);
            tableTA.Name = "tableTA";
            tableTA.RowCount = 1;
            tableTA.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableTA.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableTA.Size = new Size(535, 0);
            tableTA.TabIndex = 0;
            // 
            // tableFA
            // 
            tableFA.AutoSize = true;
            tableFA.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableFA.ColumnCount = 2;
            tableFA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableFA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableFA.Dock = DockStyle.Top;
            tableFA.Location = new Point(0, 0);
            tableFA.Name = "tableFA";
            tableFA.RowCount = 1;
            tableFA.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableFA.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableFA.Size = new Size(535, 0);
            tableFA.TabIndex = 0;
            // 
            // tableConclusion
            // 
            tableConclusion.AutoSize = true;
            tableConclusion.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableConclusion.ColumnCount = 2;
            tableConclusion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableConclusion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableConclusion.Dock = DockStyle.Top;
            tableConclusion.Location = new Point(0, 0);
            tableConclusion.Name = "tableConclusion";
            tableConclusion.RowCount = 1;
            tableConclusion.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableConclusion.Size = new Size(535, 0);
            tableConclusion.TabIndex = 0;
            // 
            // StockMarketForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1332, 702);
            Controls.Add(splitContainer1);
            Name = "StockMarketForm";
            Text = "StockMarket Analysis";
            Load += StockMarketForm_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)borsdatagridview).EndInit();
            borsdatagridContextMenu.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            RowDataTab.ResumeLayout(false);
            kursgrafTab.ResumeLayout(false);
            peHistoryTab.ResumeLayout(false);
            stockPricesTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)stockPricesGrid).EndInit();
            kpiTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kpiGrid).EndInit();
            reportTab.ResumeLayout(false);
            undereporttab.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)reportGridYear).EndInit();
            undertabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)reportGridQuarter).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)reportGridR12).EndInit();
            splitContainer4.Panel1.ResumeLayout(false);
            splitContainer4.Panel1.PerformLayout();
            splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer4).EndInit();
            splitContainer4.ResumeLayout(false);
            splitContainer5.Panel1.ResumeLayout(false);
            splitContainer5.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer5).EndInit();
            splitContainer5.ResumeLayout(false);
            splitContainer6.Panel1.ResumeLayout(false);
            splitContainer6.Panel2.ResumeLayout(false);
            splitContainer6.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer6).EndInit();
            splitContainer6.ResumeLayout(false);
            splitContainer7.Panel1.ResumeLayout(false);
            splitContainer7.Panel1.PerformLayout();
            splitContainer7.Panel2.ResumeLayout(false);
            splitContainer7.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer7).EndInit();
            splitContainer7.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private DataGridView borsdatagridview;
        private SplitContainer splitContainer3;
        private DataGridViewTextBoxColumn Bolag;
        private DataGridViewTextBoxColumn Ticker;
        private DataGridViewTextBoxColumn Valuta;
        private DataGridViewTextBoxColumn Listad;
        private SplitContainer splitContainer4;
        private TextBox textBoxSearch;
        private SplitContainer splitContainer5;
        private Button btnAnalysis;
        private Button btnAddPdf;
        private TabControl RowDataTab;
        private TabPage kursgrafTab;
        private TabPage peHistoryTab;
        private TabPage stockPricesTab;
        private TabPage kpiTab;
        private TabPage reportTab;
        private DataGridView stockPricesGrid;
        private DataGridView kpiGrid;
        private TabControl undereporttab;
        private TabPage tabPage1;
        private TabPage undertabPage2;
        private TabPage tabPage3;
        private DataGridView reportGridYear;
        private DataGridView reportGridQuarter;
        private DataGridView reportGridR12;
        private SplitContainer splitContainer6;
        private SplitContainer splitContainer7;
        private TableLayoutPanel tableTA;
        private TableLayoutPanel tableFA;
        private TableLayoutPanel tableConclusion;
        private ScottPlot.WinForms.FormsPlot stockChartPlot;
        private ScottPlot.WinForms.FormsPlot kpiChartPlot;
        private ContextMenuStrip borsdatagridContextMenu;
        private ToolStripSeparator contextMenuSeparator;
        private ToolStripMenuItem positionToolStripMenuItem;
    }
}
