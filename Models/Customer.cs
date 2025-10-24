using Azure;
using System;
using System.ComponentModel.DataAnnotations;
using Azure.Data.Tables;

namespace CLDV6212_POE.Models
{
    public class Customer : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Cell_num { get; set; } 
        public string Email { get; set; }
        public bool Admin { get; set; }
        public string ID { get; set; } 
        public string Password { get; set; }

        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
