using System;
using System.Collections.Generic;



namespace FriendHRHub.Api.ViewModel
{
    public partial class ModulseWithFavositesModel
    {
        public ModulseWithFavositesModel()
        {
            Modules = new HashSet<ModuleModel>();
            Favorites = new HashSet<SubModuleItemModel>();
        }
        public virtual IEnumerable<ModuleModel> Modules { get; set; }
        public virtual IEnumerable<SubModuleItemModel> Favorites { get; set; }
    }

    public partial class ModuleModel
    {
        public ModuleModel()
        {
            SubModules = new HashSet<SubModuleModel>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageName { get; set; }
        public short? Ordering { get; set; }
        public bool? IsActive { get; set; }
        public string DefaultURL { get; set; }

        public virtual ICollection<SubModuleModel> SubModules { get; set; }
    }
}
