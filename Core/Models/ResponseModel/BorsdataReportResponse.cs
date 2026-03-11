
namespace Core.Models.ResponseModel
{
    public class BorsdataReportResponse
    {
        public int Instrument { get; set; }
        public List<Report> ReportsYear { get; set; } = new();
        public List<Report> ReportsQuarter { get; set; } = new();
        public List<Report> ReportsR12 { get; set; } = new();
    }
    public class Report
    {
        public int? Year { get; set; }
        public int? Period { get; set; }
        public decimal? Revenues { get; set; }
        public decimal? Gross_Income { get; set; }
        public decimal? Operating_Income { get; set; }
        public decimal? Profit_Before_Tax { get; set; }
        public decimal? Profit_To_Equity_Holders { get; set; }
        public decimal? Earnings_Per_Share { get; set; }
        public decimal? Number_Of_Shares { get; set; }
        public decimal? Dividend { get; set; }
        public decimal? Intangible_Assets { get; set; }
        public decimal? Tangible_Assets { get; set; }
        public decimal? Financial_Assets { get; set; }
        public decimal? Non_Current_Assets { get; set; }
        public decimal? Cash_And_Equivalents { get; set; }
        public decimal? Current_Assets { get; set; }
        public decimal? Total_Assets { get; set; }
        public decimal? Total_Equity { get; set; }
        public decimal? Non_Current_Liabilities { get; set; }
        public decimal? Current_Liabilities { get; set; }
        public decimal? Total_Liabilities_And_Equity { get; set; }
        public decimal? Net_Debt { get; set; }
        public decimal? Cash_Flow_From_Operating_Activities { get; set; }
        public decimal? Cash_Flow_From_Investing_Activities { get; set; }
        public decimal? Cash_Flow_From_Financing_Activities { get; set; }
        public decimal? Cash_Flow_For_The_Year { get; set; }
        public decimal? Free_Cash_Flow { get; set; }
        public decimal? Stock_Price_Average { get; set; }
        public decimal? Stock_Price_High { get; set; }
        public decimal? Stock_Price_Low { get; set; }
        public string? Report_Start_Date { get; set; }
        public string? Report_End_Date { get; set; }
        public bool Broken_Fiscal_Year { get; set; }
        public string? Currency { get; set; }
        public decimal? Currency_Ratio { get; set; }
        public decimal? Net_Sales { get; set; }
        public string? Report_Date { get; set; }
    }
}
