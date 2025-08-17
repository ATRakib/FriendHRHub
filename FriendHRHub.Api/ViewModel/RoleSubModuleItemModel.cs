using System;
using System.Collections.Generic;



namespace FriendHRHub.Api.ViewModel
{
    public partial class RoleSubModuleItemModel
    {
        public int Id { get; set; }
        public int? RoleId { get; set; }
        public int? SubModuleItemId { get; set; }
        public bool? CreateOperation { get; set; }
        public bool? ReadOperation { get; set; }
        public bool? UpdateOperation { get; set; }
        public bool? DeleteOperation { get; set; }

        public virtual RoleModel Role { get; set; }
        public virtual SubModuleItemModel SubModuleItem { get; set; }
    }
}
