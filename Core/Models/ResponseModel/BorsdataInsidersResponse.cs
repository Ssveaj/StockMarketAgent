using System.Text.Json.Serialization;

namespace Core.Models.ResponseModel
{
    /// <summary>
    /// Struktur: {"list": [{"insId": 123, "values": [...]}]}
    /// </summary>
    public class BorsdataInsidersResponse
    {
        [JsonPropertyName("list")]
        public List<InsiderInstrument> List { get; set; } = new();
    }

    public class InsiderInstrument
    {
        [JsonPropertyName("insId")]
        public int InsId { get; set; }

        [JsonPropertyName("values")]
        public List<InsiderTransaction> Values { get; set; } = new();

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }

    public class InsiderTransaction
    {
        [JsonPropertyName("ownerName")]
        public string? OwnerName { get; set; }

        [JsonPropertyName("ownerPosition")]
        public string? OwnerPosition { get; set; }

        [JsonPropertyName("shares")]
        public decimal? Shares { get; set; }

        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        [JsonPropertyName("amount")]
        public decimal? Amount { get; set; }

        [JsonPropertyName("currency")]
        public string? Currency { get; set; }

        /// <summary>
        /// </summary>
        [JsonPropertyName("transactionType")]
        public int? TransactionType { get; set; }

        [JsonPropertyName("transactionDate")]
        public string? TransactionDate { get; set; }

        [JsonPropertyName("verificationDate")]
        public string? VerificationDate { get; set; }

        [JsonPropertyName("misc")]
        public bool? Misc { get; set; }

        [JsonPropertyName("equityProgram")]
        public bool? EquityProgram { get; set; }
    }
    public class InsiderEntry
    {
        public int InsId { get; set; }
        public string? OwnerName { get; set; }
        public string? OwnerPosition { get; set; }
        public string? TransactionTypeName { get; set; }
        public int? TransactionType { get; set; }
        public decimal? Shares { get; set; }
        public decimal? Price { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }
        public string? TransactionDate { get; set; }
        public string FormattedDate => DateTime.TryParse(TransactionDate, out var dt) ? dt.ToString("yyyy-MM-dd") : TransactionDate ?? "-";
        public bool IsBuy => TransactionType == 19;
        public bool IsSell => TransactionType == 20;
    }
}
