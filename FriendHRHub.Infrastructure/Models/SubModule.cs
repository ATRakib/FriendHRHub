using System;
using System.Collections.Generic;

#nullable disable

namespace FriendHRHub.Infrastructure.Models
{
    public partial class SubModule
    {
        public SubModule()
        {
            SubModuleItems = new HashSet<SubModuleItem>();
        }

        public int Id { get; set; }
        public int? ModuleId { get; set; }
        public string Name { get; set; }
        public short? Ordering { get; set; }
        public bool? IsActive { get; set; }

        public virtual Module Module { get; set; }
        public virtual ICollection<SubModuleItem> SubModuleItems { get; set; }
    }
}
