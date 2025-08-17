using System;
using System.Collections.Generic;

#nullable disable

namespace FriendHRHub.Infrastructure.Models
{
    public partial class RoleSubModuleItem
    {
        public int Id { get; set; }
        public int? RoleId { get; set; }
        public int? SubModuleItemId { get; set; }
        public bool? CreateOperation { get; set; }
        public bool? ReadOperation { get; set; }
        public bool? UpdateOperation { get; set; }
        public bool? DeleteOperation { get; set; }

        public virtual Role Role { get; set; }
        public virtual SubModuleItem SubModuleItem { get; set; }
    }
}
