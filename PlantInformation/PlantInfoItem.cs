using Cosmos;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using PlantInformation.Collections;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantInformation
{
    public class PlantInfoItem : CosmosItem
    {
        [JsonConstructor]
        public PlantInfoItem(string partitionKey, string name, string description, string landmark,
            DateTime lastWaterDate, DateTime nextWaterDate, WaterAfter waterAfter, Room room, Location location
            , bool isAffectedByRain) : base(CreateId(name), partitionKey)
        {
            Name = Validator.ThrowIfNullOrWhitespace(name, nameof(name));
            Description = description;
            Landmark = landmark;
            LastWaterDate = lastWaterDate;
            NextWaterDate = nextWaterDate;
            WaterAfter = waterAfter;
            Room = room;
            Location = location;
            IsAffectedByRain = isAffectedByRain;
        }

        [JsonProperty(PropertyName = "name")]
        public string Name { get; }

        [JsonProperty(PropertyName = "desc")]
        public string Description { get; }

        [JsonProperty(PropertyName = "room")]
        [JsonConverter(typeof(StringEnumConverter))]
        public Room Room { get; }

        [JsonProperty(PropertyName = "loc")]
        [JsonConverter(typeof(StringEnumConverter))]
        public Location Location { get; }

        [JsonProperty(PropertyName = "lmrk")]
        public string Landmark { get; }

        [JsonProperty(PropertyName = "lwd")]
        public DateTime LastWaterDate { get; }

        [JsonProperty(PropertyName = "nwd")]
        public DateTime NextWaterDate { get; }

        [JsonProperty(PropertyName = "wa")]
        public WaterAfter WaterAfter { get; }

        [JsonProperty(PropertyName = "abr")]
        public bool IsAffectedByRain { get; }

        private static string CreateId(string name)
        {
            Random random = new Random();
            string suffix = random.Next(1000,9999).ToString();

            return name + '-' + suffix;
        }
    }
}
