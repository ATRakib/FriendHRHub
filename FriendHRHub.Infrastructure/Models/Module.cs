using System;
using System.Collections.Generic;

#nullable disable

namespace FriendHRHub.Infrastructure.Models
{
    public partial class Module
    {
        public Module()
        {
            SubModules = new HashSet<SubModule>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageName { get; set; }
        public short? Ordering { get; set; }
        public bool? IsActive { get; set; }
        public string DefaultURL { get; set; }

        public virtual ICollection<SubModule> SubModules { get; set; }
    }
}
