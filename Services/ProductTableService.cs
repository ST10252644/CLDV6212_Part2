using CLDV6212_POE.Models;
using Microsoft.Azure.Cosmos.Table;
using System.Threading.Tasks;

namespace CLDV6212_POE.Services
{
    public class ProductTableService
    {
        private readonly CloudTable _table;

        public ProductTableService(string storageConnectionString, string tableName)
        {
            var storageAccount = CloudStorageAccount.Parse(storageConnectionString);
            var tableClient = storageAccount.CreateCloudTableClient();
            _table = tableClient.GetTableReference(tableName);
            _table.CreateIfNotExistsAsync().Wait(); 
        }

        public async Task InsertOrMergeProductAsync(ProductEntity product)
        {
            var insertOrMergeOperation = TableOperation.InsertOrMerge(product);
            await _table.ExecuteAsync(insertOrMergeOperation);
        }

        public async Task<ProductEntity> RetrieveProductAsync(string partitionKey, string rowKey)
        {
            var retrieveOperation = TableOperation.Retrieve<ProductEntity>(partitionKey, rowKey);
            var result = await _table.ExecuteAsync(retrieveOperation);
            return result.Result as ProductEntity;
        }

        public async Task DeleteProductAsync(ProductEntity product)
        {
            var deleteOperation = TableOperation.Delete(product);
            await _table.ExecuteAsync(deleteOperation);
        }
    }
}
