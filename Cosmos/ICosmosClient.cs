using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cosmos
{
    public interface ICosmosClient
    {
        Task Initialize(string databaseId, string containerId);

        Task CreateItemAsync<T>(string id, string partitionKey, T item);

        Task DeleteItemAsync(string id, string partitionKey);

        Task ReplaceItemAsync<T>(string id, string partitionKey, T item);

        Task<T> ListItemAsync<T>(string id, string partitionKey); 

        Task<List<T>> ListAllItemsAsync<T>(string partitionKey);
    }
}
