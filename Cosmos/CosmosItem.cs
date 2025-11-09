using Newtonsoft.Json;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cosmos
{
    public abstract class CosmosItem : ICosmosItem
    {
        public CosmosItem(string id, string partitionKey)
        {
            Id = Validator.ThrowIfNullOrWhitespace(id, nameof(id)).ToLowerInvariant();
            PartitionKey = Validator.ThrowIfNullOrWhitespace(partitionKey, nameof(partitionKey)).ToLowerInvariant();
        }

        [JsonProperty(PropertyName = "id")]
        public string Id { get; }

        [JsonProperty(PropertyName = "partitionKey")]
        public string PartitionKey { get; }
    }
}
