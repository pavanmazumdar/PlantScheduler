using Cosmos;
using Microsoft.AspNetCore.Mvc;
using Models;
using PlantInformation;
using PlantInformation.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserInformation;

namespace PlantSchedulerAPI.Controllers
{
    [ApiController]
    public class PlantController : ControllerBase
    {
        [HttpPut]
        [Route("api/v1/plants/{userId}/{plantName}")]
        public async Task CreatePlant(string userId, string plantName, [FromBody] PlantInformationContract plantContract)
        {
            // Validate user exists

            PlantInfoStore = new PlantInfoStore(new CosmosClientFactory());

            if (plantName != plantContract.PlantName)
            {
                throw new ArgumentException("Plant name in the path query does not match one in body");
            }

            if (plantContract.WaterAfter == null || plantContract.WaterAfter.Count != 12)
            {
                plantContract.WaterAfter = new List<int>() { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
                //throw new ArgumentException("please enter 12 values for all months");
            }

            var plantInfoItem = new PlantInfoItem(
                userId,
                plantName,
                plantContract.Description,
                plantContract.Landmark,
                DateTime.Today,
                DateTime.Today,
                GetWaterAfterObject(plantContract.WaterAfter),
                plantContract.Room,
                plantContract.Location,
                plantContract.IsAffectedByRain);

            Response.Headers.Add("Access-Control-Allow-Origin", "*");

            await PlantInfoStore.CreatePlantItemAsync(plantInfoItem).ConfigureAwait(false);
        }


        [HttpGet]
        [Route("api/v1/plants/{userId}/{plantname}")]
        public async Task<PlantInfoItem> GetPlantAsync(string userId, string plantName)
        {
            PlantInfoStore = new PlantInfoStore(new CosmosClientFactory());
            var plantInfoItem = await PlantInfoStore.GetPlantItemAsync(plantName, userId);

            Response.Headers.Add("Access-Control-Allow-Origin", "*");
            //var result = new PlantInformationContract(plantInfoItem.)
            return plantInfoItem;
        }

        [HttpGet]
        [Route("api/v1/plants/{userId}")]
        public async Task GetTodayPlants(string userId)
        {
            Response.Headers.Add("Access-Control-Allow-Origin", "*");

            PlantInfoStore = new PlantInfoStore(new CosmosClientFactory());

            var sqlQuery = "Select * from c where c.nwd <= GetCurrentDateTime()";
            // How to run query using cosmos client?

        }


        [HttpGet]
        [Route("api/v1/plants/{userId}/all")]
        public async Task<List<string>> GetAllPlants(string userId)
        {
            Response.Headers.Add("Access-Control-Allow-Origin", "*");

            PlantInfoStore = new PlantInfoStore(new CosmosClientFactory());
            var plants = await PlantInfoStore.ListAllPlantsForUserAsync(userId).ConfigureAwait(false);

            List<string> result = new List<string>();
            foreach(var item in plants)
            {
                result.Add(item.Name);
            }

            return result;
        }


        private IPlantInfoStore PlantInfoStore { get; set; }

        private WaterAfter GetWaterAfterObject(IReadOnlyCollection<int> waterAfter)
        {
            return new WaterAfter(
    waterAfter.ElementAt(0),
    waterAfter.ElementAt(1),
    waterAfter.ElementAt(2),
    waterAfter.ElementAt(3),
    waterAfter.ElementAt(4),
    waterAfter.ElementAt(5),
    waterAfter.ElementAt(6),
    waterAfter.ElementAt(7),
    waterAfter.ElementAt(8),
    waterAfter.ElementAt(9),
    waterAfter.ElementAt(10),
    waterAfter.ElementAt(11));
        }

    }
}
