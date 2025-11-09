using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInformation
{
    public interface IUserInfoStore
    {
        Task CreateUserItem(UserInfoItem item);

        //Task<List<string>> GetUsers();
    }
}
