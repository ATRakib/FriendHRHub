
using FriendHRHub.Infrastructure;
using FriendHRHub.Infrastructure.Models;


namespace FriendHRHub.Application.Repository
{
    public class AppRepository : UnitOfWork, IAppRepository
    {
        
        private IRepository<UserProfile> _userRepository;
        private IRepository<Role> _roleRepository;
        private IRepository<RoleSubModuleItem> _rolesubmoduleitemRepository;
        private IRepository<SubModule> _submoduleRepository;
        private IRepository<SubModuleItem> _submoduleitemRepository;



        public AppRepository(AppDBContext context) : base(context)
        {
        }
        
        public IRepository<UserProfile> UserRepository { get { return _userRepository = _userRepository ?? new GenericRepository<UserProfile>(Context); } }
        public IRepository<Role> RoleRepository { get { return _roleRepository = _roleRepository ?? new GenericRepository<Role>(Context); } }
       
        public IRepository<RoleSubModuleItem> RoleSubModuleItemRepository { get { return _rolesubmoduleitemRepository = _rolesubmoduleitemRepository ?? new GenericRepository<RoleSubModuleItem>(Context); } }
        public IRepository<SubModule> SubModuleRepository { get { return _submoduleRepository = _submoduleRepository ?? new GenericRepository<SubModule>(Context); } }
        public IRepository<SubModuleItem> SubModuleItemRepository { get { return _submoduleitemRepository = _submoduleitemRepository ?? new GenericRepository<SubModuleItem>(Context); } }

    }
}
