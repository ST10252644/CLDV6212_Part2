namespace CLDV6212_POE.Models
{
    public class OrderModel
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset Timestamp { get; set; }
        public string ProductID { get; set; }
        public string CustomerID { get; set; }
        public int Quantity { get; set; }
    }
}


