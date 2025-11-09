using Microsoft.Azure.Cosmos;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cosmos
{
    public class CosmosClientFactory : ICosmosClientFactory
    {
        public ICosmosClient GetCosmosClient()
        {
            try
            { 
                // If running in local development or when PLANTSCHEDULER_USE_INMEMORY=true is set,
                // return an in-memory client so the app can run without Azure Cosmos DB.
                var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                var useFileStore = string.Equals(Environment.GetEnvironmentVariable("PLANTSCHEDULER_USE_FILESTORE"), "true", StringComparison.OrdinalIgnoreCase);
                var useInMemory = string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Environment.GetEnvironmentVariable("PLANTSCHEDULER_USE_INMEMORY"), "true", StringComparison.OrdinalIgnoreCase);

                if (useFileStore)
                {
                    return new JsonFileCosmosClient();
                }

                if (useInMemory)
                {
                    return new InMemoryCosmosClient();
                }

                CosmosClient = new CosmosClientAdapter(new CosmosClient(CosmosConstants.EndpointUri, CosmosConstants.PrimaryKey));
                return CosmosClient;

            }
            catch (CosmosException e)
            {
                Console.WriteLine("Failed to initialize database or container with exception: {0}", e);
                throw;
            }
        }

        private ICosmosClient CosmosClient;

    }
}

