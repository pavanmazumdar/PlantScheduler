using Cosmos;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserInformation.Constants;

namespace UserInformation
{
    public class UserInfoStore : IUserInfoStore
    {
        public UserInfoStore(ICosmosClientFactory cosmosClientFactory)
        {
            CosmosClientFactory = cosmosClientFactory;
        }

        public async Task CreateUserItem(UserInfoItem item)
        {
            
            Validator.ThrowIfNull(item, nameof(item));

            var cosmosClient = CosmosClientFactory.GetCosmosClient();
            await cosmosClient.Initialize(UserInfoConstants.DatabaseId, UserInfoConstants.ContainerId).ConfigureAwait(false);
            await cosmosClient.CreateItemAsync(item.Id, item.PartitionKey, item).ConfigureAwait(false);
        }

        private ICosmosClientFactory CosmosClientFactory { get; }
    }
}
