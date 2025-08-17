using FriendHRHub.Infrastructure.Models;
using System;
using System.Collections.Generic;

#nullable disable

namespace FriendHRHub.Infrastructure.Models
{
    public partial class SubModuleItem
    {
        public SubModuleItem()
        {
            InverseBaseItem = new HashSet<SubModuleItem>();
            Notifications = new HashSet<Notification>();
            RoleSubModuleItems = new HashSet<RoleSubModuleItem>();
        }

        public int Id { get; set; }
        public int? SubModuleId { get; set; }
        public string Name { get; set; }
        public string UrlPath { get; set; }
        public short? Ordering { get; set; }
        public bool? IsBaseItem { get; set; }
        public bool? IsActive { get; set; }
        public int? BaseItemId { get; set; }
        public bool? IsFavorite { get; set; }
        public string MobileTitle { get; set; }
        public string MobilePage { get; set; }

        public virtual SubModuleItem BaseItem { get; set; }
        public virtual SubModule SubModule { get; set; }
        public virtual ICollection<SubModuleItem> InverseBaseItem { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
        public virtual ICollection<RoleSubModuleItem> RoleSubModuleItems { get; set; }
    }
}
