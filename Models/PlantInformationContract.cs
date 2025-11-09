using Newtonsoft.Json;
using PlantInformation.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    [JsonObject]
    public class PlantInformationContract
    {
        public PlantInformationContract(string plantName, string description, Room room, Location location, string landmark, IReadOnlyCollection<int> waterAfter, bool isAffectedByRain)
        {
            PlantName = plantName;
            Description = description;
            Room = room;
            Location = location;
            Landmark = landmark;
            WaterAfter = waterAfter;
            IsAffectedByRain = isAffectedByRain;
        }

        [JsonProperty]
        public string PlantName { get; set; }

        [JsonProperty]
        public string Description { get; set; }

        [JsonProperty]
        public Room Room { get; set; }

        [JsonProperty]
        public Location Location { get; set; }

        [JsonProperty]
        public string Landmark { get; set; }

        [JsonProperty]
        public IReadOnlyCollection<int> WaterAfter { get; set; }

        [JsonProperty]
        public bool IsAffectedByRain { get; set; }
        }
    }

