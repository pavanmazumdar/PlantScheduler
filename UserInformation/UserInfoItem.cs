using Cosmos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInformation
{
    public class UserInfoItem : CosmosItem
    {
        public UserInfoItem(string id, string partitionKey, string name, string userId, string email,
            string password, string phonenumber)
            : base(id, partitionKey)
        {
            Name = name;
            UserId = userId;
            Email = email;
            Password = password;
            PhoneNumber = phonenumber;
        }

        [JsonProperty(PropertyName = "name")]
        private string Name { get; }

        [JsonProperty(PropertyName = "uid")]
        private string UserId { get; }

        [JsonProperty(PropertyName = "email")]
        private string Email { get; }

        [JsonProperty(PropertyName = "pwd")]
        private string Password { get; }

        [JsonProperty(PropertyName = "phno")]
        private string PhoneNumber { get; }


    }
}
