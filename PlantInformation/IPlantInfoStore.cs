using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantInformation
{
    public interface IPlantInfoStore
    {
        Task CreatePlantItemAsync(PlantInfoItem item);

        Task UpdatePlantItemAsync(PlantInfoItem item);

        Task DeletePlantItemAsync(PlantInfoItem item);

        Task<IEnumerable<PlantInfoItem>> ListAllPlantsForUserAsync(string userId);

        Task<PlantInfoItem> GetPlantItemAsync(string plantId, string userId);
    }
}
