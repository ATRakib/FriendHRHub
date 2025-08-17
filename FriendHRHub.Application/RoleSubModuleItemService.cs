
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using FriendHRHub.Infrastructure.Models;
using FriendHRHub.Application.Repository;
using FriendHRHub.Application.Exceptions;



namespace FriendHRHub.Application
{
    public interface IRoleSubModuleItemService
    {
        Task<IEnumerable<RoleSubModuleItem>> GetAllRoleSubModuleItem();
        Task<IEnumerable<RoleSubModuleItem>> GetAllRoleSubModuleItem(Expression<Func<RoleSubModuleItem, bool>> where);
        Task<RoleSubModuleItem> GetRoleSubModuleItemBySubModuleIdandRole(string url, int? roleId);

        Task<IEnumerable<RoleSubModuleItem>> GetRoleSubModuleItemByRole(int id);
        Task<RoleSubModuleItem> GetRoleSubModuleItem(int id);

        Task<RoleSubModuleItem> AddRoleSubModuleItem(RoleSubModuleItem roleSubModuleItem);
        Task<RoleSubModuleItem> UpdateRoleSubModuleItem(RoleSubModuleItem roleSubModuleItem);

        Task<bool> DeleteRoleSubModuleItem(int id);
    }

    public class RoleSubModuleItemService : BaseService, IRoleSubModuleItemService
    {
        public RoleSubModuleItemService(IAppRepository appRepository, ILogger<RoleSubModuleItemService> logger) : base(appRepository, logger)
        {
            
        }

        public async Task<RoleSubModuleItem> GetRoleSubModuleItemBySubModuleIdandRole(string url, int? roleId)
        {
            var getSubModuleItem = await _appRepository.SubModuleItemRepository.FindAsync(sub => sub.UrlPath == url);
            if (getSubModuleItem != null)
                return await _appRepository.RoleSubModuleItemRepository.FindAsync(item => item.RoleId == roleId && item.SubModuleItemId == getSubModuleItem.Id);
            return null;
        }

        public async Task<RoleSubModuleItem> AddRoleSubModuleItem(RoleSubModuleItem roleSubModuleItem)
        {
            await _appRepository.RoleSubModuleItemRepository.AddAsync(roleSubModuleItem);
            await _appRepository.CommitAsync();

            return roleSubModuleItem;
        }

        public async Task<RoleSubModuleItem> UpdateRoleSubModuleItem(RoleSubModuleItem roleSubModuleItem)
        {
            await _appRepository.RoleSubModuleItemRepository.UpdateAsync(roleSubModuleItem);
            await _appRepository.CommitAsync();

            return roleSubModuleItem;
        }

        public async Task<IEnumerable<RoleSubModuleItem>> GetAllRoleSubModuleItem()
        {
            IEnumerable<RoleSubModuleItem> records = (await _appRepository.RoleSubModuleItemRepository.GetAllAsync());

            if (!records.Any<RoleSubModuleItem>())
                throw new NotFoundResultException("No roleSubModuleItem found.");

            return records;
        }
        
        public async Task<IEnumerable<RoleSubModuleItem>> GetAllRoleSubModuleItem(Expression<Func<RoleSubModuleItem, bool>> where)
        {
            IEnumerable<RoleSubModuleItem> records = (await _appRepository.RoleSubModuleItemRepository.GetManyAsync(where, null, null, null, incl => incl.Role,incl=>incl.SubModuleItem));

            if (!records.Any<RoleSubModuleItem>())
                throw new NotFoundResultException("No roleSubModuleItem found.");

            return records;
        }

        public async Task<RoleSubModuleItem> GetRoleSubModuleItem(int id)
        {
            RoleSubModuleItem roleSubModuleItem =(await _appRepository.RoleSubModuleItemRepository.FindAsync(id));

            //if (roleSubModuleItem==default || roleSubModuleItem==null)
            //    throw new NotFoundResultException("There is no roleSubModuleItem with this id:"+id);

            return roleSubModuleItem;
        }    
        
        public async Task<IEnumerable<RoleSubModuleItem>> GetRoleSubModuleItemByRole(int id)
        {

            var roleSubModuleItem = (await _appRepository.RoleSubModuleItemRepository.GetManyAsync(role => role.RoleId == id));
            return roleSubModuleItem;
        }

        public async Task<bool> DeleteRoleSubModuleItem(int id)
        {
            bool isSuccess = true;
            try
            {
                await _appRepository.RoleSubModuleItemRepository.Delete(id);
                await _appRepository.CommitAsync();
                ServiceUtil<RoleSubModuleItem>.WriteActionLog(id, ENUMOperation.DELETE);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                _logger.LogError("Error in deleting", ex);
            }
            return isSuccess;
        }
    }
}
