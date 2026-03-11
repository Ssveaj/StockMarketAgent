namespace StockMarketForm
{
    partial class PositionResultForm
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
            lblCompany = new Label();
            lblSubHeader = new Label();
            lblHeader = new Label();
            pnlBody = new Panel();
            txtDetails = new RichTextBox();
            pnlFooter = new Panel();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(45, 65, 95);
            pnlHeader.Controls.Add(lblCompany);
            pnlHeader.Controls.Add(lblSubHeader);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(640, 96);
            pnlHeader.TabIndex = 0;
            // 
            // lblCompany
            // 
            lblCompany.Dock = DockStyle.Bottom;
            lblCompany.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblCompany.ForeColor = Color.Gainsboro;
            lblCompany.Location = new Point(0, 58);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(640, 18);
            lblCompany.TabIndex = 2;
            lblCompany.Text = "Bolag";
            lblCompany.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubHeader
            // 
            lblSubHeader.Dock = DockStyle.Bottom;
            lblSubHeader.ForeColor = Color.Gainsboro;
            lblSubHeader.Location = new Point(0, 76);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Size = new Size(640, 20);
            lblSubHeader.TabIndex = 1;
            lblSubHeader.Text = "Konfidens";
            lblSubHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(640, 96);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Resultat";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(txtDetails);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 96);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(18, 14, 18, 8);
            pnlBody.Size = new Size(640, 435);
            pnlBody.TabIndex = 1;
            // 
            // txtDetails
            // 
            txtDetails.BackColor = Color.FromArgb(248, 250, 253);
            txtDetails.BorderStyle = BorderStyle.FixedSingle;
            txtDetails.Dock = DockStyle.Fill;
            txtDetails.Font = new Font("Consolas", 10F);
            txtDetails.Location = new Point(18, 14);
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.Size = new Size(604, 413);
            txtDetails.TabIndex = 1;
            txtDetails.Text = "";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.WhiteSmoke;
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 531);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(640, 52);
            pnlFooter.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(70, 130, 180);
            btnClose.DialogResult = DialogResult.OK;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(525, 8);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(97, 36);
            btnClose.TabIndex = 2;
            btnClose.Text = "Stäng";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // PositionResultForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 583);
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PositionResultForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Positionsrådgivare";
            Load += PositionResultForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeader;
        private Label lblCompany;
        private Label lblSubHeader;
        private Panel pnlBody;
        private RichTextBox txtDetails;
        private Panel pnlFooter;
        private Button btnClose;
    }
}
