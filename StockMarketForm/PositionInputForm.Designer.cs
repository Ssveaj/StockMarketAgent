namespace StockMarketForm
{
    partial class PositionInputForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblInfo = new Label();
            lblSubtitle = new Label();
            pnlContent = new Panel();
            tblInputs = new TableLayoutPanel();
            lblShares = new Label();
            numShares = new NumericUpDown();
            lblBuyPrice = new Label();
            numBuyPrice = new NumericUpDown();
            lblBuyDate = new Label();
            dtpBuyDate = new DateTimePicker();
            pnlButtons = new Panel();
            btnAnalyze = new Button();
            btnCancel = new Button();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            tblInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numShares).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBuyPrice).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(45, 65, 95);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblInfo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(420, 84);
            pnlHeader.TabIndex = 0;
            // 
            // lblInfo
            // 
            lblInfo.Dock = DockStyle.Top;
            lblInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblInfo.ForeColor = Color.White;
            lblInfo.Location = new Point(0, 0);
            lblInfo.Name = "lblInfo";
            lblInfo.Padding = new Padding(16, 12, 16, 0);
            lblInfo.Size = new Size(420, 45);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "Position";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.ForeColor = Color.Gainsboro;
            lblSubtitle.Location = new Point(0, 45);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Padding = new Padding(18, 0, 18, 10);
            lblSubtitle.Size = new Size(420, 39);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Ange antal, inköpskurs och datum";
            lblSubtitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(tblInputs);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 84);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(18, 14, 18, 10);
            pnlContent.Size = new Size(420, 142);
            pnlContent.TabIndex = 1;
            // 
            // tblInputs
            // 
            tblInputs.ColumnCount = 2;
            tblInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblInputs.Controls.Add(lblShares, 0, 0);
            tblInputs.Controls.Add(numShares, 1, 0);
            tblInputs.Controls.Add(lblBuyPrice, 0, 1);
            tblInputs.Controls.Add(numBuyPrice, 1, 1);
            tblInputs.Controls.Add(lblBuyDate, 0, 2);
            tblInputs.Controls.Add(dtpBuyDate, 1, 2);
            tblInputs.Dock = DockStyle.Fill;
            tblInputs.Location = new Point(18, 14);
            tblInputs.Name = "tblInputs";
            tblInputs.RowCount = 3;
            tblInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblInputs.Size = new Size(384, 118);
            tblInputs.TabIndex = 0;
            // 
            // lblShares
            // 
            lblShares.Anchor = AnchorStyles.Left;
            lblShares.AutoSize = true;
            lblShares.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblShares.Location = new Point(3, 9);
            lblShares.Name = "lblShares";
            lblShares.Size = new Size(75, 19);
            lblShares.TabIndex = 0;
            lblShares.Text = "Antal aktier";
            // 
            // numShares
            // 
            numShares.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numShares.Font = new Font("Segoe UI", 10F);
            numShares.Location = new Point(156, 3);
            numShares.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numShares.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numShares.Name = "numShares";
            numShares.Size = new Size(225, 25);
            numShares.TabIndex = 1;
            numShares.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblBuyPrice
            // 
            lblBuyPrice.Anchor = AnchorStyles.Left;
            lblBuyPrice.AutoSize = true;
            lblBuyPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBuyPrice.Location = new Point(3, 45);
            lblBuyPrice.Name = "lblBuyPrice";
            lblBuyPrice.Size = new Size(87, 19);
            lblBuyPrice.TabIndex = 2;
            lblBuyPrice.Text = "Köppris (SEK)";
            // 
            // numBuyPrice
            // 
            numBuyPrice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numBuyPrice.DecimalPlaces = 2;
            numBuyPrice.Font = new Font("Segoe UI", 10F);
            numBuyPrice.Location = new Point(156, 39);
            numBuyPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numBuyPrice.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numBuyPrice.Name = "numBuyPrice";
            numBuyPrice.Size = new Size(225, 25);
            numBuyPrice.TabIndex = 3;
            numBuyPrice.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblBuyDate
            // 
            lblBuyDate.Anchor = AnchorStyles.Left;
            lblBuyDate.AutoSize = true;
            lblBuyDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBuyDate.Location = new Point(3, 81);
            lblBuyDate.Name = "lblBuyDate";
            lblBuyDate.Size = new Size(66, 19);
            lblBuyDate.TabIndex = 4;
            lblBuyDate.Text = "Köpdatum";
            // 
            // dtpBuyDate
            // 
            dtpBuyDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpBuyDate.Font = new Font("Segoe UI", 10F);
            dtpBuyDate.Format = DateTimePickerFormat.Short;
            dtpBuyDate.Location = new Point(156, 75);
            dtpBuyDate.Name = "dtpBuyDate";
            dtpBuyDate.Size = new Size(225, 25);
            dtpBuyDate.TabIndex = 5;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.WhiteSmoke;
            pnlButtons.Controls.Add(btnAnalyze);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 226);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(420, 62);
            pnlButtons.TabIndex = 2;
            // 
            // btnAnalyze
            // 
            btnAnalyze.BackColor = Color.FromArgb(70, 130, 180);
            btnAnalyze.DialogResult = DialogResult.OK;
            btnAnalyze.FlatAppearance.BorderSize = 0;
            btnAnalyze.FlatStyle = FlatStyle.Flat;
            btnAnalyze.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAnalyze.ForeColor = Color.White;
            btnAnalyze.Location = new Point(188, 11);
            btnAnalyze.Name = "btnAnalyze";
            btnAnalyze.Size = new Size(145, 40);
            btnAnalyze.TabIndex = 0;
            btnAnalyze.Text = "📊 Analysera";
            btnAnalyze.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.Location = new Point(339, 11);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(69, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Avbryt";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // PositionInputForm
            // 
            AcceptButton = btnAnalyze;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(420, 288);
            Controls.Add(pnlContent);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PositionInputForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Positionsrådgivare";
            pnlHeader.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            tblInputs.ResumeLayout(false);
            tblInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numShares).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBuyPrice).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblInfo;
        private Label lblSubtitle;
        private Panel pnlContent;
        private TableLayoutPanel tblInputs;
        private Label lblShares;
        private NumericUpDown numShares;
        private Label lblBuyPrice;
        private NumericUpDown numBuyPrice;
        private Label lblBuyDate;
        private DateTimePicker dtpBuyDate;
        private Panel pnlButtons;
        private Button btnAnalyze;
        private Button btnCancel;
    }
}
