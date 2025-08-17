using System;
using System.Collections.Generic;



namespace FriendHRHub.Api.ViewModel
{
    public partial class SubModuleItemModel
    {
        public SubModuleItemModel()
        {
            InverseBaseItem = new HashSet<SubModuleItemModel>();
            RoleSubModuleItems = new HashSet<RoleSubModuleItemModel>();
        }

        public int Id { get; set; }
        public int? SubModuleId { get; set; }
        public int? ModuleId { get; set; }
        public string Name { get; set; }
        public string SubModuleName { get; set; }
        public string ModuleName { get; set; }
        public string BaseItemName { get; set; }
        public string UrlPath { get; set; }
        public short? Ordering { get; set; }
        public bool? IsBaseItem { get; set; }
        public bool? IsActive { get; set; }
        public int? BaseItemId { get; set; }
        public bool? IsFavorite { get; set; }
        public string MobileTitle { get; set; }
        public string MobilePage { get; set; }

        public virtual SubModuleItemModel BaseItem { get; set; }
        public virtual SubModuleModel SubModule { get; set; }
        public virtual ICollection<SubModuleItemModel> InverseBaseItem { get; set; }
        public virtual ICollection<RoleSubModuleItemModel> RoleSubModuleItems { get; set; }
    }
}
