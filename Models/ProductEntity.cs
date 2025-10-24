using Microsoft.Azure.Cosmos.Table;  

namespace CLDV6212_POE.Models
{
    public class ProductEntity : TableEntity
    {
        public string Category { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string URL { get; set; }  

        
        public ProductEntity(string category, string productId)
        {
            PartitionKey = category;   
            RowKey = productId;       
        }

        
        public ProductEntity() { }
    }
}
