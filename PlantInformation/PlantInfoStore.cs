using Cosmos;
using Microsoft.Azure.Cosmos;
using PlantInformation.Constants;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantInformation
{
    public class PlantInfoStore : IPlantInfoStore
    {
        public PlantInfoStore(ICosmosClientFactory cosmosClientFactory)
        {
            CosmosClientFactory = cosmosClientFactory;
        }

        public async Task CreatePlantItemAsync(PlantInfoItem item)
        {
            Validator.ThrowIfNull(item, nameof(item));

            var cosmosClient = CosmosClientFactory.GetCosmosClient();
            await cosmosClient.Initialize(PlantInfoConstants.DatabaseId, PlantInfoConstants.ContainerId).ConfigureAwait(false);
            await cosmosClient.CreateItemAsync(item.Id, item.PartitionKey, item).ConfigureAwait(false);
        }

        public async Task UpdatePlantItemAsync(PlantInfoItem item)
        {
            var cosmosClient = CosmosClientFactory.GetCosmosClient();
            await cosmosClient.Initialize(PlantInfoConstants.DatabaseId, PlantInfoConstants.ContainerId).ConfigureAwait(false);
            await cosmosClient.CreateItemAsync(item.Id, item.PartitionKey, item).ConfigureAwait(false);

        }

        public async Task DeletePlantItemAsync(PlantInfoItem item)
        {
            var cosmosClient = CosmosClientFactory.GetCosmosClient();
            await cosmosClient.Initialize(PlantInfoConstants.DatabaseId, PlantInfoConstants.ContainerId).ConfigureAwait(false);
            await cosmosClient.DeleteItemAsync(item.Id, item.PartitionKey).ConfigureAwait(false);
        }

        public async Task<IEnumerable<PlantInfoItem>> ListAllPlantsForUserAsync(string userId)
        {
            var cosmosClient = CosmosClientFactory.GetCosmosClient();
            await cosmosClient.Initialize(PlantInfoConstants.DatabaseId, PlantInfoConstants.ContainerId).ConfigureAwait(false);

            List<PlantInfoItem> resultList = await cosmosClient.ListAllItemsAsync<PlantInfoItem>(userId).ConfigureAwait(false);

            return resultList;
        }

        public async Task<PlantInfoItem> GetPlantItemAsync(string id, string userId)
        {
            var cosmosClient = CosmosClientFactory.GetCosmosClient();
            await cosmosClient.Initialize(PlantInfoConstants.DatabaseId, PlantInfoConstants.ContainerId).ConfigureAwait(false);
            return await cosmosClient.ListItemAsync<PlantInfoItem>(id, userId).ConfigureAwait(false);
        }

        private ICosmosClientFactory CosmosClientFactory { get; }
    }
}
