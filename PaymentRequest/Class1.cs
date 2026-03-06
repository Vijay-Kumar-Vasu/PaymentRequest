using System;
using Newtonsoft.Json;

namespace MyApp.Models
{
    public class PaymentRequest
    {
        [JsonProperty("amount")]
        public decimal Amount { get; set; }
        [JsonProperty("currency")]

        public string Currency { get; set; }
        [JsonProperty("reference")]

        public string Reference { get; set; }
        [JsonProperty("source")]

        public Source Source { get; set; }
        [JsonProperty("payment_type")]

        public string Payment_Type { get; set; }
        [JsonProperty("processing")]

        public Processing Processing { get; set; }
        [JsonProperty("recipient")]

        public Recipient Recipient { get; set; }
        [JsonProperty("processing_channel_id")]

        public string Processing_Channel_Id { get; set; }

    }

    public class Source
    {
        [JsonProperty("type")]

        public string Type { get; set; }
        [JsonProperty("id")]

        public string Id { get; set; }
    }

    public class Processing
    {
        [JsonProperty("aft")]

        public bool Aft { get; set; }
    }

    public class Recipient
    {
        [JsonProperty("first_name")]
        public string First_Name { get; set; }
        [JsonProperty("last_name")]
        public string Last_Name { get; set; }
        [JsonProperty("account_number")]
        public string Account_Number { get; set; }
    }
}
