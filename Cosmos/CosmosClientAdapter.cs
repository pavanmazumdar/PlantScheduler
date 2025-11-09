using Microsoft.Azure.Cosmos;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Cosmos
{
    public class CosmosClientAdapter : ICosmosClient
    {
        public CosmosClientAdapter(CosmosClient commosClient)
        {
            CosmosClient = commosClient;
        }

        public async Task Initialize(string databaseId, string containerId)
        {
            Validator.ThrowIfNullOrWhitespace(databaseId, nameof(databaseId));
            Validator.ThrowIfNullOrWhitespace(containerId, nameof(containerId));
            // Create if not exists a new database
            Database = await CosmosClient.CreateDatabaseIfNotExistsAsync(databaseId);
            Console.WriteLine("Created Database: {0}\n", Database.Id);

            // Create if not exists a new container
            Container = await Database.CreateContainerIfNotExistsAsync(containerId, PartitionKeyString);
            Console.WriteLine("Created Container: {0}\n", Container.Id);

        }

        public async Task DeleteItemAsync(string id, string partitionKey)
        {
            if (Database == null || Container == null)
            {
                throw new ArgumentNullException("Database or Container returned null." +
                    " Please call Initialize method before calling client operation");
            }

            try
            {
                // Read the item to see if it exists.  
                var response = await Container.DeleteItemStreamAsync(id,
                    new PartitionKey(partitionKey));
                Console.WriteLine("Item in database with id: {0} deleted\n", id);
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                // Note that after creating the item, we can access the body of the item with the Resource property off the ItemResponse.
                // We can also access the RequestCharge property to see the amount of RUs consumed on this request.
                Console.WriteLine("Item in database with id: {0} already deleted\n", id);
            }
        }

        public async Task CreateItemAsync<T>(string id, string partitionKey, T item)
        {
            if (Database == null || Container == null)
            {
                throw new ArgumentNullException("Database or Container returned null." +
                    " Please call Initialize method before calling client operation");
            }

            try
            {
                // Read the item to see if it exists.  
                ItemResponse<T> response = await Container.ReadItemAsync<T>(id,
                    new PartitionKey(partitionKey));
                Console.WriteLine("Item in database with id: {0} already exists\n", id);
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                ItemResponse<T> response =
                    await Container.CreateItemAsync<T>(item, new PartitionKey(partitionKey));

                // Note that after creating the item, we can access the body of the item with the Resource property off the ItemResponse.
                // We can also access the RequestCharge property to see the amount of RUs consumed on this request.
                Console.WriteLine("Created item in database with id: {0} Operation consumed {1} RUs.\n",
                    id, response.RequestCharge);
            }
        }

        public async Task ReplaceItemAsync<T>(string id, string partitionKey, T item)
        {
            if (Database == null || Container == null)
            {
                throw new ArgumentNullException("Database or Container returned null." +
                    " Please call Initialize method before calling client operation");
            }

            try
            {
                // Read the item to see if it exists.  
                var response = await Container.ReadItemStreamAsync(id, new PartitionKey(partitionKey));

                if (response.StatusCode == HttpStatusCode.OK)
                {

                    ItemResponse<T> itemResponse =
                        await Container.ReplaceItemAsync<T>(item, id, new PartitionKey(partitionKey));
                }

                Console.WriteLine("Updated item in database with id: {0}\n", id);
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {

                // Note that after creating the item, we can access the body of the item with the Resource property off the ItemResponse.
                // We can also access the RequestCharge property to see the amount of RUs consumed on this request.
                Console.WriteLine("No item exists in database with id: {0}", id);
            }
        }

        public async Task<T> ListItemAsync<T>(string id, string partitionKey)
        {
            if (Database == null || Container == null)
            {
                throw new ArgumentNullException("Database or Container returned null." +
                    " Please call Initialize method before calling client operation");
            }

            try
            {
                // Read the item to see if it exists.  
                ItemResponse<T> response = await Container.ReadItemAsync<T>(id, new PartitionKey(partitionKey));

                Console.WriteLine("Read item in database with id: {0}\n", id);

                // Return the resource (the deserialized item) rather than the SDK response wrapper
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {

                // Note that after creating the item, we can access the body of the item with the Resource property off the ItemResponse.
                // We can also access the RequestCharge property to see the amount of RUs consumed on this request.
                Console.WriteLine("No item exists in database with id: {0}", id);
                throw;
            }
        }

        public async Task<List<T>> ListAllItemsAsync<T>(string partitionKey)
        {
            // SQL query to retrieve all elements from the container
            string query = "SELECT * FROM c";

            // Execute the query and get the results as a list of dynamic objects
            List<T> results = new List<T>();
            FeedIterator<T> resultSetIterator = Container.GetItemQueryIterator<T>(query);
            while (resultSetIterator.HasMoreResults)
            {
                FeedResponse<T> response = await resultSetIterator.ReadNextAsync();
                results.AddRange(response);
            }

            return results;
        }

        private const string PartitionKeyString = "/partitionKey";

        private CosmosClient CosmosClient;

        // The database we will create
        private Database Database;

        // The container we will create.
        private Container Container;
    }


}
