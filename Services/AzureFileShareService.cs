using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Microsoft.AspNetCore.Http; 
using System;
using System.IO;
using System.Threading.Tasks;

namespace CLDV6212_POE.Services
{
    public class AzureFileShareService
    {
        private readonly string _connectionString;

        public AzureFileShareService(string connectionString)
        {
            _connectionString = connectionString;
        }
    }
}
