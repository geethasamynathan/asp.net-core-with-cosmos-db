using CosmosProductApi.Models;
using Microsoft.Azure.Cosmos;

namespace CosmosProductApi.Services
{
    public class ProductService
    {
        private readonly Container _container;

        public ProductService(IConfiguration configuration)
        {
            var endpoint = configuration["CosmosDb:AccountEndpoint"];
            var key = configuration["CosmosDb:AccountKey"];
            var databaseName = configuration["CosmosDb:DatabaseName"];
            var containerName = configuration["CosmosDb:ContainerName"];

            if (string.IsNullOrWhiteSpace(endpoint))
                throw new Exception("CosmosDb:AccountEndpoint is missing in appsettings.json");

            if (string.IsNullOrWhiteSpace(key))
                throw new Exception("CosmosDb:AccountKey is missing in appsettings.json");

            if (string.IsNullOrWhiteSpace(databaseName))
                throw new Exception("CosmosDb:DatabaseName is missing in appsettings.json");

            if (string.IsNullOrWhiteSpace(containerName))
                throw new Exception("CosmosDb:ContainerName is missing in appsettings.json");

            var client = new CosmosClient(endpoint, key);
            _container = client.GetContainer(databaseName, containerName);
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var query = _container.GetItemQueryIterator<Product>(
                new QueryDefinition("SELECT * FROM c"));

            var results = new List<Product>();

            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response);
            }

            return results;
        }

        public async Task<Product?> GetByIdAsync(string id, string category)
        {
            try
            {
                var response = await _container.ReadItemAsync<Product>(
                    id,
                    new PartitionKey(category));

                return response.Resource;
            }
            catch (CosmosException)
            {
                return null;
            }
        }

        public async Task<Product> CreateAsync(Product product)
        {
            var response = await _container.CreateItemAsync(
                product,
                new PartitionKey(product.Category));

            return response.Resource;
        }

        public async Task<Product> UpdateAsync(string id, Product product)
        {
            product.Id = id;

            var response = await _container.UpsertItemAsync(
                product,
                new PartitionKey(product.Category));

            return response.Resource;
        }

        public async Task DeleteAsync(string id, string category)
        {
            await _container.DeleteItemAsync<Product>(
                id,
                new PartitionKey(category));
        }
    }
}
