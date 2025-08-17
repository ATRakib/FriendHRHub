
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
    public interface IUserService
    {
        Task<IEnumerable<UserProfile>> GetAllUser();
        Task<IEnumerable<UserProfile>> GetAllUser(Expression<Func<UserProfile, bool>> where);
        Task<IEnumerable<UserProfile>> GetAllDoctorUser();
        Task<IEnumerable<UserProfile>> GetAllDoctorUser(Expression<Func<UserProfile, bool>> where);

        Task<UserProfile> GetUser(string id);

        Task<bool> CreateUser(UserProfile user);
        Task<bool> UpdateUser(UserProfile user);

        Task<bool> DeleteUser(string id);

        Task<UserProfile> GetUserByLoginNameAndPassword(UserProfile user);
        Task<UserProfile> GetUserByEmail(string email);
        Task<UserProfile> GetUserByUserName(string userName);

        Task<UserProfile> AuthenticateUser(UserProfile user);
        Task<bool> ForgetPwdExpired(UserProfile user);
        Task<bool> CheckIsExist(UserProfile user);
    }

    public class UserService : BaseService, IUserService
    {
        private double pwdvalidMinute = 20;
        ICacheProvider cacheProvider;
        public UserService(IAppRepository appRepository, ICacheProvider cacheProvider, ILogger<UserService> logger) : base(appRepository, logger)
        {
            this.cacheProvider = cacheProvider;
        }

        public async Task<bool> CheckIsExist(UserProfile user)
        {

            return (await _appRepository.UserRepository.FindAsync(chk => user.UserName != null && chk.UserName == user.UserName && chk.IsDeleted != true)) == null ? false : true;
        }
        public async Task<bool> CreateUser(UserProfile user)
        {
            bool isSuccess = true;
            try
            {
                await _appRepository.UserRepository.AddAsync(user);
                await _appRepository.CommitAsync();
                ServiceUtil<UserProfile>.WriteActionLog(user.Id, ENUMOperation.CREATE, user);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                _logger.LogError("Error in creating user", ex);
            }
            return isSuccess;
        }

        public async Task<bool> UpdateUser(UserProfile user)
        {
            bool isSuccess = true;
            try
            {
                await _appRepository.UserRepository.UpdateAsync(user);
                await _appRepository.CommitAsync();

                ServiceUtil<UserProfile>.WriteActionLog(user.Id, ENUMOperation.UPDATE, user);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                _logger.LogError("Error in updating user", ex);
            }
            return isSuccess;
        }

        public async Task<IEnumerable<UserProfile>> GetAllUser()
        {
            IEnumerable<UserProfile> users = (await _appRepository.UserRepository.GetAllAsync(incl => incl.DefaultRole));

            if (!users.Any<UserProfile>())
                throw new NotFoundResultException("No user found.");

            return users;
        }

        public async Task<IEnumerable<UserProfile>> GetAllUser(Expression<Func<UserProfile, bool>> where)
        {
            IEnumerable<UserProfile> users = (await _appRepository.UserRepository.GetManyAsync(where, null, null, null, null));

            //if (!users.Any<UserProfile>())
            //    throw new NotFoundResultException("No user found.");

            return users;
        }
        public async Task<IEnumerable<UserProfile>> GetAllDoctorUser()
        {
            IEnumerable<UserProfile> doctorUsers = (await _appRepository.UserRepository.GetAllAsync( incl => incl.DefaultRole));

            //if (!doctorUsers.Any<UserProfile>())
            //    throw new NotFoundResultException("No user found.");

            return doctorUsers;
        }
        public async Task<IEnumerable<UserProfile>> GetAllDoctorUser(Expression<Func<UserProfile, bool>> where)
        {
            IEnumerable<UserProfile> doctorUsers = (await _appRepository.UserRepository.GetManyAsync(where, null, null, null));

            //if (!doctorUsers.Any<UserProfile>())
            //    throw new NotFoundResultException("No user found.");

            return doctorUsers;
        }


        public async Task<UserProfile> GetUserByEmail(string email)
        {
            UserProfile user =(await _appRepository.UserRepository.FindAsync(email));

            if (user==default || user==null)
                throw new NotFoundResultException("There is no user with this email:"+ email);

            return user;
        }        
        public async Task<UserProfile> GetUserByUserName(string userName)
        {
            UserProfile user =(await _appRepository.UserRepository.FindAsync(userName));

            if (user==default || user==null)
                throw new NotFoundResultException("There is no user with this email:"+ userName);

            return user;
        }

        public async Task<UserProfile> GetUserByLoginNameAndPassword(UserProfile user)
        {

            UserProfile aUser = (await _appRepository.UserRepository.FindAsync(u => u.UserName == user.UserName && u.Password == user.Password));

            if (user == default || user == null)
                throw new NotFoundResultException("There is no user" );
            return aUser;
        }

        public async Task<UserProfile> AuthenticateUser(UserProfile user)
        {

            UserProfile getUserInfo = new UserProfile();
            try
            {
                //getUserInfo = (await _appRepository.UserRepository.FindAsync(u => u.UserName.ToUpper() == user.UserName.ToUpper()));
                //TODO:
                //1. getuser using username, pwd and isDeleted.
                //2. if no user found show message 'There is no such USer'.
                //3. If user found in step 1 then check isactive.
                //4. if isactive =false then show message 'The User is Inactive'. If user is active then do as current

                var getUserInfos = (await _appRepository.UserRepository.GetAllAsync(u => u.UserName.ToUpper() == user.UserName.ToUpper() && u.IsDeleted != true)); 
                //getUserInfo = (await _appRepository.UserRepository.FindAsync(u => u.UserName.ToUpper() == user.UserName.ToUpper() && u.Password == user.Password));
                if (getUserInfos.Any())
                {
                    getUserInfo = getUserInfos.First();
                    //if (ForgetPwdExpired(getUserInfo))
                    //{
                    //    getUserInfo = null;
                    //}
                }
            }
            catch (Exception e)
            {
                getUserInfo = null;
            }
            return getUserInfo;
        }

        public async Task<bool> ForgetPwdExpired(UserProfile user)
        {
            bool isExpired = false;
            if (user.PwdTimeStamp.HasValue)
            {
                DateTime pwdValidtime = user.PwdTimeStamp.Value.AddMinutes(pwdvalidMinute);
                if (DateTime.UtcNow > pwdValidtime)
                {
                    isExpired = true; // if current time <=pwd validation time pwd not expired
                }
            }
            return isExpired;
        }

        public async Task<UserProfile> GetUser(string id)
        {
            return await _appRepository.UserRepository.FindAsync(id);
        }

        public async Task<bool> DeleteUser(string id)
        {
            bool isSuccess = true;
           
            try
            {
                await _appRepository.UserRepository.Delete(id);
                await _appRepository.CommitAsync();
                ServiceUtil<UserProfile>.WriteActionLog(id, ENUMOperation.DELETE);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                _logger.LogError("Error in deleting user", ex);
            }
            return isSuccess;
        }
    }
}
