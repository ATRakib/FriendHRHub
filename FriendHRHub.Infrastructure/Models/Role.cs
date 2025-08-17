using System;
using System.Collections.Generic;

#nullable disable

namespace FriendHRHub.Infrastructure.Models
{
    public partial class Role
    {
        public Role()
        {
            RoleSubModuleItems = new HashSet<RoleSubModuleItem>();
            UserProfiles = new HashSet<UserProfile>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public virtual ICollection<RoleSubModuleItem> RoleSubModuleItems { get; set; }
        public virtual ICollection<UserProfile> UserProfiles { get; set; }
    }
}
