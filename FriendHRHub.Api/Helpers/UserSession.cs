using System;
using System.Collections.Generic;
using System.Web;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FriendHRHub.Api.ViewModel;
using FriendHRHub.Application.Repository;


namespace FriendHRHub.Api.Helpers
{

    public static class UserSession
    {
        public static UserModel GetUserFromSession(this ISession _session)
        {
            if (_session.Get<UserModel>("LoggedInUser") != null)
            {
                return _session.Get<UserModel>("LoggedInUser");
            }
            else
            {
                return null;
            }
        }

        public static void SetUserFromSession(this ISession _session, UserModel user)
        {
            try
            {
                _session.Set<UserModel>("LoggedInUser", user);
            }
            catch (Exception ex)
            {
            }
        }

        public static void SetUserIdToSession(this ISession _session, string userId)
        {
            try
            {
                _session.Set<string>("LoggedInUserId", userId);
            }
            catch (Exception ex)
            {
            }
        }

        public static string GetUserFullNameFromSession(this ISession _session)
        {
            UserModel userModel = GetUserFromSession(_session);
            return userModel != null ? (string)userModel.FullName : "";
        }

        public static void DestroySessionAfterUserLogout(this ISession _session)
        {
            _session.Clear();
        }

        public static bool IsAdmin(this ISession _session)
        {
            var isAdminRole = false;
            if (GetUserFromSession(_session) != null)
            {
                var defaultRoleId = GetUserFromSession(_session).DefaultRoleId;
                if (defaultRoleId == 1)
                    isAdminRole = true;
            }
            return isAdminRole;
        }

        public static void SetTimeZoneOffset(this ISession _session, long offset)
        {
            _session.SetInt32("TimezoneOffset", (int)offset);
        }

        public static long GetTimeZoneOffset(this ISession _session)
        {
            return (long)_session.GetInt32("TimezoneOffset");
        }

        public static void SetModuleClicked(this ISession _session, string id)
        {
            _session.SetString("ModuleId", id);
        }

        public static string GetModuleId(this ISession _session)
        {
            return (string)_session.GetString("ModuleId");
        }

        public static void SetCurrentUICulture(this ISession _session, string value)
        {
            if (value == "zh")
            {
                _session.SetString("CurrentUICulture", "zh-CN");
            }
            else
            {
                _session.SetString("CurrentUICulture", "en-US");
            }
        }
        public static string GetCurrentUICulture(this ISession _session)
        {
            return (string)_session.GetString("CurrentUICulture");
        }        

        public static string GetUserIdFromSession(this ISession _session)
        {
            UserModel userModel = GetUserFromSession(_session);
            return userModel != null ? userModel.Id.ToString() : "";
        }

        //public static string GetEmployeeIdFromSession(this ISession _session)
        //{
        //    UserModel userModel = GetUserFromSession(_session);
        //    return userModel != null && userModel.EmployeeId != null ? userModel.EmployeeId.Value.ToString() : "";
        //}
    }
}