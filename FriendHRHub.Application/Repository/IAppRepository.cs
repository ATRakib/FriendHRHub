
using FriendHRHub.Infrastructure.Models;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace FriendHRHub.Application.Repository
{
    public interface IAppRepository : IUnitOfWork
    {
        
        IRepository<UserProfile> UserRepository { get; }
        IRepository<Role> RoleRepository { get; }
        IRepository<RoleSubModuleItem> RoleSubModuleItemRepository { get; }

        IRepository<SubModule> SubModuleRepository { get; }
        IRepository<SubModuleItem> SubModuleItemRepository { get; }


    }
}
