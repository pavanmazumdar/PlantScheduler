using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cosmos
{
    /// <summary>
    /// A simple JSON-file-backed implementation of <see cref="ICosmosClient"/> for local development.
    /// It serializes a nested dictionary of items to a file in %LOCALAPPDATA%\PlantScheduler\plantstore.json by default.
    /// </summary>
    public class JsonFileCosmosClient : ICosmosClient
    {
        private static readonly object _fileLock = new object();

        private static readonly string DefaultFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PlantScheduler", "plantstore.json");

        // structure: databaseId -> containerId -> partitionKey -> id -> json string
        private static ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>> _databases;

        private readonly string _filePath;

        private string _databaseId;
        private string _containerId;

        public JsonFileCosmosClient() : this(DefaultFilePath) { }

        public JsonFileCosmosClient(string filePath)
        {
            _filePath = filePath ?? DefaultFilePath;
            EnsureLoaded();
        }

        private void EnsureLoaded()
        {
            if (_databases != null) return;

            lock (_fileLock)
            {
                if (_databases != null) return;

                if (File.Exists(_filePath))
                {
                    try
                    {
                        var text = File.ReadAllText(_filePath, Encoding.UTF8);
                        var d = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, string>>>>>(text);
                        if (d != null)
                        {
                            _databases = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>>();
                            foreach (var db in d)
                            {
                                var containers = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>();
                                foreach (var c in db.Value)
                                {
                                    var partitions = new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>();
                                    foreach (var p in c.Value)
                                    {
                                        partitions[p.Key] = new ConcurrentDictionary<string, string>(p.Value);
                                    }
                                    containers[c.Key] = partitions;
                                }
                                _databases[db.Key] = containers;
                            }
                        }
                        else
                        {
                            _databases = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>>();
                        }
                    }
                    catch
                    {
                        // if file corrupted, start fresh
                        _databases = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>>();
                    }
                }
                else
                {
                    // ensure folder exists
                    try { Directory.CreateDirectory(Path.GetDirectoryName(_filePath)); } catch { }
                    _databases = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>>();
                    SaveToFile();
                }
            }
        }

        private void SaveToFile()
        {
            lock (_fileLock)
            {
                var plain = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, string>>>>();
                foreach (var db in _databases)
                {
                    var containers = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>();
                    foreach (var c in db.Value)
                    {
                        var partitions = new Dictionary<string, Dictionary<string, string>>();
                        foreach (var p in c.Value)
                        {
                            partitions[p.Key] = p.Value.ToDictionary(kv => kv.Key, kv => kv.Value);
                        }
                        containers[c.Key] = partitions;
                    }
                    plain[db.Key] = containers;
                }

                var text = JsonConvert.SerializeObject(plain, Formatting.Indented);
                File.WriteAllText(_filePath, text, Encoding.UTF8);
            }
        }

        public Task Initialize(string databaseId, string containerId)
        {
            if (string.IsNullOrWhiteSpace(databaseId)) throw new ArgumentNullException(nameof(databaseId));
            if (string.IsNullOrWhiteSpace(containerId)) throw new ArgumentNullException(nameof(containerId));

            _databaseId = databaseId;
            _containerId = containerId;

            var containers = _databases.GetOrAdd(databaseId, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>());
            containers.GetOrAdd(containerId, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>());

            return Task.CompletedTask;
        }

        public Task CreateItemAsync<T>(string id, string partitionKey, T item)
        {
            ValidateInitialized();
            var container = GetContainer();
            var pk = (partitionKey ?? string.Empty).ToLowerInvariant();
            var partition = container.GetOrAdd(pk, _ => new ConcurrentDictionary<string, string>());
            partition.TryAdd(id, JsonConvert.SerializeObject(item));
            SaveToFile();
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
                SaveToFile();
            }
            return Task.CompletedTask;
        }

        public Task ReplaceItemAsync<T>(string id, string partitionKey, T item)
        {
            ValidateInitialized();
            var container = GetContainer();
            var pk = (partitionKey ?? string.Empty).ToLowerInvariant();
            var partition = container.GetOrAdd(pk, _ => new ConcurrentDictionary<string, string>());
            partition[id] = JsonConvert.SerializeObject(item);
            SaveToFile();
            return Task.CompletedTask;
        }

        public Task<T> ListItemAsync<T>(string id, string partitionKey)
        {
            ValidateInitialized();
            var container = GetContainer();
            var pk = (partitionKey ?? string.Empty).ToLowerInvariant();
            if (container.TryGetValue(pk, out var partition))
            {
                if (partition.TryGetValue(id, out var json))
                {
                    var obj = JsonConvert.DeserializeObject<T>(json);
                    return Task.FromResult(obj);
                }
            }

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
                    results.AddRange(partition.Values.Select(v => JsonConvert.DeserializeObject<T>(v)));
                }
            }
            else
            {
                foreach (var partition in container.Values)
                {
                    results.AddRange(partition.Values.Select(v => JsonConvert.DeserializeObject<T>(v)));
                }
            }

            return Task.FromResult(results);
        }

        private ConcurrentDictionary<string, ConcurrentDictionary<string, string>> GetContainer()
        {
            if (string.IsNullOrWhiteSpace(_databaseId) || string.IsNullOrWhiteSpace(_containerId))
                throw new InvalidOperationException("Client not initialized. Call Initialize(databaseId, containerId) first.");

            var containers = _databases.GetOrAdd(_databaseId, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>());
            return containers.GetOrAdd(_containerId, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>());
        }

        private void ValidateInitialized()
        {
            if (string.IsNullOrWhiteSpace(_databaseId) || string.IsNullOrWhiteSpace(_containerId))
                throw new InvalidOperationException("Client not initialized. Call Initialize(databaseId, containerId) first.");
        }
    }
}
