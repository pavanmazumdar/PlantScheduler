using Cosmos;
using Microsoft.Azure.Cosmos;
using Newtonsoft.Json;
using PlantInformation;
using PlantInformation.Collections;
using PlantInformation.Constants;
using System;
using System.Net;
using System.Threading.Tasks;

namespace PlantSchedulerConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("Beginning operations...\n");
                Program p = new Program();
                
                await p.InitializeDatabase();

                string wastring = "{\"jan\":1,\"feb\":1,\"mar\":1,\"apr\":2,\"may\":2,\"jun\":3,\"jul\":4,\"aug\":3,\"sep\":2,\"oct\":2,\"nov\":1,\"dec\":1}";
                WaterAfter wa = JsonConvert.DeserializeObject<WaterAfter>(wastring);

                WaterAfter waterAfter = new WaterAfter(1, 1, 1, 2, 2, 3, 4, 3, 2, 2, 1, 1);

                string waterAfterString = JsonConvert.SerializeObject(waterAfter);

                PlantInfoItem item = new PlantInfoItem(
                    partitionKey: "PavanTestUser",
                    name: "testplant",
                    description: "testdesc",
                    landmark: "landmark",
                    lastWaterDate: DateTime.Now,
                    nextWaterDate: DateTime.Now,
                    waterAfter: waterAfter,
                    room: Room.drawing,
                    location: Location.indoor,
                    true) ;

                await p.AddItemsToCosmosContainer(item);

            }
            catch (CosmosException de)
            {
                Exception baseException = de.GetBaseException();
                Console.WriteLine("{0} error occurred: {1}", de.StatusCode, de);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: {0}", e);
            }
            finally
            {
                Console.WriteLine("End of demo, press any key to exit.");
                Console.ReadKey();
            }

        }

        private async Task InitializeDatabase()
        {
            try
            {

                cosmosClient = new CosmosClient(CosmosConstants.EndpointUri, CosmosConstants.PrimaryKey,
                        new CosmosClientOptions() { ApplicationName = "CosmosDBDotnetQuickstart" });

                this.database = await this.cosmosClient.CreateDatabaseIfNotExistsAsync(PlantInfoConstants.DatabaseId);
                Console.WriteLine("Created Database: {0}\n", this.database.Id);

                // Create a new container
                this.container = await this.database.CreateContainerIfNotExistsAsync(PlantInfoConstants.ContainerId, "/partitionKey");
                Console.WriteLine("Created Container: {0}\n", this.container.Id);
            }
            catch(CosmosException e)
            {
                Console.WriteLine("Failed to initialize database or container with exception: {0}", e);
            }
        }

        private async Task AddItemsToCosmosContainer(PlantInfoItem item)
        {
            try
            {
                // Read the item to see if it exists.  
                ItemResponse<PlantInfoItem> response = await this.container.ReadItemAsync<PlantInfoItem>(item.Id,
                    new PartitionKey(item.PartitionKey));
                Console.WriteLine("Item in database with id: {0} already exists\n", response.Resource.Id);
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                // Create an item in the container representing the Andersen family. Note we provide the value of the partition key for this item, which is "Andersen"
                ItemResponse<PlantInfoItem> response = 
                    await this.container.CreateItemAsync<PlantInfoItem>(item, new PartitionKey(item.PartitionKey));

                // Note that after creating the item, we can access the body of the item with the Resource property off the ItemResponse. We can also access the RequestCharge property to see the amount of RUs consumed on this request.
                Console.WriteLine("Created item in database with id: {0} Operation consumed {1} RUs.\n",
                    response.Resource.Id, response.RequestCharge);
            }

        }

        private CosmosClient cosmosClient;

        // The database we will create
        private Database database;

        // The container we will create.
        private Container container;

    }
}
