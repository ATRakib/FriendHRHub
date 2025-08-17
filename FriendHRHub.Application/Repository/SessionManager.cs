using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FriendHRHub.Application.Repository
{
    public static class SessionManager
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            //session.SetString(key, JsonSerializer.Serialize(value));
            session.Set(key, JsonSerializer.Serialize(value));
        }

        public static T Get<T>(this ISession session, string key)
        {
            //var value = session.GetString(key);
            //return value == null ? default : JsonSerializer.Deserialize<T>(value);
            var value = session.Get<T>(key);
            return value;
        }
    }

    public static class UserSession
    {
        //public static UserModel GetUserFromSession(this Microsoft.AspNetCore.Http.ISession _session)
        //{
        //    if (_session.Get<UserModel>("LoggedInUser") != null)
        //    {
        //        return _session.Get<UserModel>("LoggedInUser");
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        //public static void SetUserFromSession(this ISession _session, UserModel user)
        //{
        //    try
        //    {
        //        _session.Set<UserModel>("LoggedInUser", user);
        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //}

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
            //UserModel userModel = GetUserFromSession(_session);
            //return userModel != null ? (string)userModel.FullName : "";
            return "";
        }

        public static void DestroySessionAfterUserLogout(this ISession _session)
        {
            _session.Clear();
        }

        public static bool IsAdmin(this ISession _session)
        {
            var isAdminRole = false;
            //if (GetUserFromSession(_session) != null)
            //{
            //    var defaultRoleId = GetUserFromSession(_session).DefaultRoleId;
            //    if (defaultRoleId == 1)
            //        isAdminRole = true;
            //}
            return isAdminRole;
        }

        public static void SetTimeZoneOffset(this ISession _session, long offset)
        {
            _session.Set<Int32>("TimezoneOffset", (int)offset);
        }

        public static long GetTimeZoneOffset(this ISession _session)
        {
            return (long)_session.Get<Int32>("TimezoneOffset");
        }

        public static void SetModuleClicked(this ISession _session, string id)
        {
            _session.Set<String>("ModuleId", id);
        }

        public static string GetModuleId(this ISession _session)
        {
            return (string)_session.Get<String>("ModuleId");
        }

        public static void SetCurrentUICulture(this ISession _session, string value)
        {
            if (value == "zh")
            {
                _session.Set<String>("CurrentUICulture", "zh-CN");
            }
            else
            {
                _session.Set<String>("CurrentUICulture", "en-US");
            }
        }
        public static string GetCurrentUICulture(this ISession _session)
        {
            return (string)_session.Get<String>("CurrentUICulture");
        }

        public static string GetUserIdFromSession(this ISession _session)
        {
            //UserModel userModel = GetUserFromSession(_session);
            //return userModel != null ? userModel.Id.ToString() : "";
            return "";
        }
    }
}
