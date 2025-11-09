using Cosmos;
using Microsoft.AspNetCore.Mvc;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserInformation;

namespace PlantSchedulerAPI.Controllers
{
    [ApiController]
    [Route("api/v1/users")]
    public class UserController : ControllerBase
    {
        [HttpPut]
        [Route("{userId}")]
        public async Task CreateUserAccount(string userId, [FromBody] UserInformationContract userContract)
        {
            // Validate Unique UserId
            // Validate password and email?

            UserInfoStore = new UserInfoStore(new CosmosClientFactory());

            var userInfoItem = new UserInfoItem(userId, userId, userContract.Name, userId,
                userContract.Email, userContract.Password, userContract.PhoneNumber);

            Response.Headers.Add("Access-Control-Allow-Origin", "*");

            Response.Headers.Add("Access-Control-Allow-Credentials", "true");

            await UserInfoStore.CreateUserItem(userInfoItem).ConfigureAwait(false);
        }

        //[HttpGet]
        //public async Task GetUsers()
        //{
        //    // Validate Unique UserId
        //    // Validate password and email?

        //    UserInfoStore = new UserInfoStore(new CosmosClientFactory());

        //    var userInfoItem = new UserInfoItem(userId, userId, userContract.Name, userId,
        //        userContract.Email, userContract.Password, userContract.PhoneNumber);

        //    await UserInfoStore.CreateUserItem(userInfoItem).ConfigureAwait(false);
        //}

        private IUserInfoStore UserInfoStore { get; set; }

    }
}
