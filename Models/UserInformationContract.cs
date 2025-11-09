using Newtonsoft.Json;
using System;

namespace Models
{
    [JsonObject]
    public class UserInformationContract
    {
        [JsonProperty]
        public string Name { get; set; }

        [JsonProperty]
        public string Email { get; set; }

        [JsonProperty]
        public string Password { get; set; }

        [JsonProperty]
        public string PhoneNumber { get; set; }

    }
}
