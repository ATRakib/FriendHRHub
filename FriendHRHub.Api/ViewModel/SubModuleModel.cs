using System;
using System.Collections.Generic;



namespace FriendHRHub.Api.ViewModel
{
    public partial class SubModuleModel
    {
        public SubModuleModel()
        {
            SubModuleItems = new HashSet<SubModuleItemModel>();
        }

        public int Id { get; set; }
        public int? ModuleId { get; set; }
        public string Name { get; set; }
        public string ModuleName { get; set; }
        public short? Ordering { get; set; }
        public bool? IsActive { get; set; }

        public virtual ModuleModel Module { get; set; }
        public virtual ICollection<SubModuleItemModel> SubModuleItems { get; set; }
    }
}
