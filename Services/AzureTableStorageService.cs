using Azure;
using Azure.Data.Tables;
using CLDV6212_POE.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CLDV6212_POE.Services
{
    public class AzureTableStorageService
    {
        private readonly TableServiceClient _tableServiceClient;
        private readonly TableClient _tableClient;

        public AzureTableStorageService(string connectionString)
        {
            _tableServiceClient = new TableServiceClient(connectionString);
            _tableClient = _tableServiceClient.GetTableClient("Customers");
            _tableClient.CreateIfNotExists();
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            
            customer.PartitionKey = customer.PartitionKey; 
            customer.RowKey = customer.RowKey; 

            var entity = new TableEntity(customer.PartitionKey, customer.RowKey)
            {
                {"Name", customer.Name},
                {"Surname", customer.Surname},
                {"Cell_num", customer.Cell_num},
                {"Email", customer.Email},
                {"Admin", customer.Admin},
                {"ID", customer.ID}
            };

            await _tableClient.AddEntityAsync(entity);
        }


        public async Task<List<Customer>> GetCustomersAsync()
        {
            var customers = new List<Customer>();
            await foreach (var entity in _tableClient.QueryAsync<TableEntity>())
            {
                var customer = new Customer
                {
                    PartitionKey = entity.PartitionKey,
                    RowKey = entity.RowKey,
                    Name = entity.GetString("Name"),
                    Surname = entity.GetString("Surname"),
                    Cell_num = entity.GetString("Cell_num"), 
                    Email = entity.GetString("Email"),
                    Admin = entity.GetBoolean("Admin") ?? false, 
                    ID = entity.GetString("ID"), 
                                                    
                };
                customers.Add(customer);
            }
            return customers;
        }

    }
}
