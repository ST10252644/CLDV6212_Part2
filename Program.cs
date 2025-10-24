using CLDV6212_POE.Data;
using Microsoft.AspNetCore.Identity;
using CLDV6212_POE.Services;
using Azure.Data.Tables;
using Azure.Storage.Queues;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register AzureTableStorageService
builder.Services.AddSingleton<AzureTableStorageService>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("AzureStorageConnection");
    return new AzureTableStorageService(connectionString);
});

// Register AzureFileShareService
builder.Services.AddSingleton<AzureFileShareService>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("AzureStorageConnection");
    return new AzureFileShareService(connectionString); 
});

// Register BlobStorageService
builder.Services.AddSingleton<BlobStorageService>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("BlobStorage");
    return new BlobStorageService(connectionString);
});

// Register ProductTableService
builder.Services.AddSingleton<ProductTableService>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var tableStorageConnectionString = configuration.GetConnectionString("TableStorage"); 
    return new ProductTableService(tableStorageConnectionString, "Products");
});

//register azure queue service
builder.Services.AddSingleton<AzureQueueService>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("AzureStorageConnection");
    return new AzureQueueService(connectionString, "order"); 
});



builder.Services.AddRazorPages();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); 
app.UseAuthorization(); 

app.MapRazorPages();

app.Run();
