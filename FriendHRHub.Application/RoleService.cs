using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

using Microsoft.Extensions.Logging;

using Microsoft.Extensions.Caching.Memory;
using FriendHRHub.Infrastructure.Models;
using FriendHRHub.Application;
using FriendHRHub.Application.Repository;
using FriendHRHub.Application.Exceptions;

namespace FriendHRHub.Application
{
    public interface IRoleService
    {
        Task<IEnumerable<Role>> GetAllRole();
        Task<IEnumerable<Role>> GetAllRole(Expression<Func<Role, bool>> where);

        Task<Role> GetRole(int id);

        Task<bool> CreateRole(Role role);
        Task<bool> UpdateRole(Role role);
        Task<bool> DeleteRole(int id);
        Task<bool> CheckIsExist(Role role);
    }

    public class RoleService : BaseService, IRoleService
    {

        ICacheProvider cacheProvider;
        public RoleService(IAppRepository appRepository, ICacheProvider cacheProvider, ILogger<RoleService> logger) : base(appRepository, logger)
        {
            this.cacheProvider = cacheProvider;
        }
        public async Task<bool> CreateRole(Role role)
        {
            bool isSuccess = true;
            try
            {
                await _appRepository.RoleRepository.AddAsync(role);
                await _appRepository.CommitAsync();
                ServiceUtil<Role>.WriteActionLog(role.Id, ENUMOperation.CREATE, role);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                _logger.LogError("Error in creating role", ex);
            }
            return isSuccess;
        }


        public async Task<bool> CheckIsExist(Role role)
        {

            return (await _appRepository.RoleRepository.FindAsync(chk => role.Name != null && chk.Name == role.Name)) == null ? false : true;
        }

        public async Task<bool> UpdateRole(Role role)
        {
            bool isSuccess = true;
            try
            {
                await _appRepository.RoleRepository.UpdateAsync(role);
                await _appRepository.CommitAsync();

                ServiceUtil<Role>.WriteActionLog(role.Id, ENUMOperation.UPDATE, role);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                _logger.LogError("Error in updating role", ex);
            }
            return isSuccess;
        }

        public async Task<IEnumerable<Role>> GetAllRole()
        {
            IEnumerable<Role> records = (await _appRepository.RoleRepository.GetAllAsync());

            if (!records.Any<Role>())
                throw new NotFoundResultException("No role found.");

            return records;
        }
        
        public async Task<IEnumerable<Role>> GetAllRole(Expression<Func<Role, bool>> where)
        {
            IEnumerable<Role> records = (await _appRepository.RoleRepository.GetManyAsync(where));

            //if (!records.Any<Role>())
            //    throw new NotFoundResultException("No role found.");

            return records;
        }

        public async Task<Role> GetRole(int id)
        {
            Role role = (await _appRepository.RoleRepository.FindAsync(id));

            if (role == default || role == null)
                throw new NotFoundResultException("There is no role with this id:" + id);

            return role;
        }

        public async Task<bool> DeleteRole(int id)
        {
            bool isSuccess = true;
            try
            {
                await _appRepository.RoleRepository.Delete(id);
                await _appRepository.CommitAsync();
                ServiceUtil<Role>.WriteActionLog(id, ENUMOperation.DELETE);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                _logger.LogError("Error in deleting role", ex);
            }
            return isSuccess;
        }
    }
}
