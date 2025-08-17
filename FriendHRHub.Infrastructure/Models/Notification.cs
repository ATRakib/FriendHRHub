using System;
using System.Collections.Generic;

#nullable disable

namespace FriendHRHub.Infrastructure.Models
{
    public partial class Notification
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string NotificationReceipientId { get; set; }
        public int? SubModuleItemId { get; set; }
        public string DestinationSiteUrl { get; set; }
        public DateTime? CreateDate { get; set; }
        public string ItemId { get; set; }
        public string SenderId { get; set; }

        public virtual UserProfile NotificationReceipient { get; set; }
        public virtual SubModuleItem SubModuleItem { get; set; }
    }
}
