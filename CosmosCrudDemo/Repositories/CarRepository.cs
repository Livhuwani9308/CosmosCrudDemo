using CosmosCrudDemo.Models;
using Microsoft.Azure.Cosmos;

namespace CosmosCrudDemo.Repositories
{
    public class CarRepository(Container container)
    {
        private readonly Container _container = container;

        public async Task<Car> CreateAsync(Car car)
        {
            var response = await _container.CreateItemAsync(
                car,
                new PartitionKey(car.make)
            );

            return response.Resource;
        }

        public async Task<Car?> GetAsync(string id, string make)
        {
            try
            {
                var response = await _container.ReadItemAsync<Car>(
                    id,
                    new PartitionKey(make)
                );

                return response.Resource;
            }
            catch (CosmosException ex)
                when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<Car> UpdateAsync(Car car)
        {
            var response = await _container.ReplaceItemAsync(
                car,
                car.id,
                new PartitionKey(car.make)
            );

            return response.Resource;
        }

        public async Task DeleteAsync(string id, string make)
        {
            await _container.DeleteItemAsync<Car>(
                id,
                new PartitionKey(make)
            );
        }

        public async Task<List<Car>> GetAllAsync()
        {
            var query = _container.GetItemQueryIterator<Car>(
                "SELECT * FROM c"
            );

            var results = new List<Car>();

            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response);
            }

            return results;
        }
    }
}
