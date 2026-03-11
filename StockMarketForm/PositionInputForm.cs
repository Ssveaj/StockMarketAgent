namespace StockMarketForm
{
    public partial class PositionInputForm : Form
    {
        public int Shares => (int)numShares.Value;
        public decimal BuyPrice => numBuyPrice.Value;
        public DateTime BuyDate => dtpBuyDate.Value.Date;

        public PositionInputForm(string? companyName)
        {
            InitializeComponent();
            lblInfo.Text = $"Ange din position i {companyName ?? "bolaget"}:";
            dtpBuyDate.Value = DateTime.Today.AddMonths(-3);
        }
    }
}
