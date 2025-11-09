using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cosmos
{
    /// <summary>
    /// A very small in-memory implementation of <see cref="ICosmosClient"/> used for local development/testing.
    /// It intentionally keeps behavior simple and does not attempt to emulate all Cosmos DB semantics.
    /// </summary>
    public class InMemoryCosmosClient : ICosmosClient
    {
        // structure: databaseId -> containerId -> partitionKey -> id -> object
        // make the storage static so data persists across multiple InMemoryCosmosClient instances
        private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, object>>>> _databases
            = new();

        private string _databaseId;
        private string _containerId;

        public Task Initialize(string databaseId, string containerId)
        {
            if (string.IsNullOrWhiteSpace(databaseId)) throw new ArgumentNullException(nameof(databaseId));
            if (string.IsNullOrWhiteSpace(containerId)) throw new ArgumentNullException(nameof(containerId));

            _databaseId = databaseId;
            _containerId = containerId;

            var containers = _databases.GetOrAdd(databaseId, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, object>>>());
            containers.GetOrAdd(containerId, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, object>>());

            return Task.CompletedTask;
        }

        public Task CreateItemAsync<T>(string id, string partitionKey, T item)
        {
            ValidateInitialized();
                var container = GetContainer();
                var pk = (partitionKey ?? string.Empty).ToLowerInvariant();
                var partition = container.GetOrAdd(pk, _ => new ConcurrentDictionary<string, object>());
            // behave like Create: if exists do nothing (caller may expect already exists message)
            partition.TryAdd(id, item);
            return Task.CompletedTask;
        }

        public Task DeleteItemAsync(string id, string partitionKey)
        {
            ValidateInitialized();
                var container = GetContainer();
                var pk = (partitionKey ?? string.Empty).ToLowerInvariant();
                if (container.TryGetValue(pk, out var partition))
            {
                partition.TryRemove(id, out _);
            }
            return Task.CompletedTask;
        }

        public Task ReplaceItemAsync<T>(string id, string partitionKey, T item)
        {
            ValidateInitialized();
                var container = GetContainer();
                var pk = (partitionKey ?? string.Empty).ToLowerInvariant();
                var partition = container.GetOrAdd(pk, _ => new ConcurrentDictionary<string, object>());
            partition[id] = item;
            return Task.CompletedTask;
        }

        public Task<T> ListItemAsync<T>(string id, string partitionKey)
        {
            ValidateInitialized();
                var container = GetContainer();
                var pk = (partitionKey ?? string.Empty).ToLowerInvariant();
                if (container.TryGetValue(pk, out var partition))
            {
                if (partition.TryGetValue(id, out var obj))
                {
                    return Task.FromResult((T)obj);
                }
            }

            // Not found: return default (null for reference types)
            return Task.FromResult(default(T));
        }

        public Task<List<T>> ListAllItemsAsync<T>(string partitionKey)
        {
            ValidateInitialized();
            var container = GetContainer();
            var results = new List<T>();

            if (!string.IsNullOrEmpty(partitionKey))
            {
                    var pk = partitionKey.ToLowerInvariant();
                    if (container.TryGetValue(pk, out var partition))
                {
                    results.AddRange(partition.Values.Cast<T>());
                }
            }
            else
            {
                // return everything in the container
                foreach (var partition in container.Values)
                {
                    results.AddRange(partition.Values.Cast<T>());
                }
            }

            return Task.FromResult(results);
        }

        private ConcurrentDictionary<string, ConcurrentDictionary<string, object>> GetContainer()
        {
            if (string.IsNullOrWhiteSpace(_databaseId) || string.IsNullOrWhiteSpace(_containerId))
                throw new InvalidOperationException("Client not initialized. Call Initialize(databaseId, containerId) first.");

            var containers = _databases.GetOrAdd(_databaseId, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, object>>>());
            return containers.GetOrAdd(_containerId, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, object>>());
        }

        private void ValidateInitialized()
        {
            if (string.IsNullOrWhiteSpace(_databaseId) || string.IsNullOrWhiteSpace(_containerId))
                throw new InvalidOperationException("Client not initialized. Call Initialize(databaseId, containerId) first.");
        }
    }
}
