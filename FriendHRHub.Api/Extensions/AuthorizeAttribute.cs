
using FriendHRHub.Api.ViewModel;
using FriendHRHub.Application;
using FriendHRHub.Application.Repository;
using FriendHRHub.Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;

namespace AFriendHRHub.Api.Extensions
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly IList<ENUMOperation> _operations;
        private readonly string _actionPath;
        public AuthorizeAttribute()
        {

        }
        public AuthorizeAttribute(params ENUMOperation[] operations)
        {
            _operations = operations ?? new ENUMOperation[] { };
        }

        public AuthorizeAttribute(string actionPath, params ENUMOperation[] operations)
        {
            _operations = operations ?? new ENUMOperation[] { };
            _actionPath = actionPath;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var account = (UserBaseModel)context.HttpContext.Items["Account"];

            if (account != null)
            {
                if (_operations.Contains(ENUMOperation.AUTHENTICATE)) return;

                var actionDescriptor = (ControllerActionDescriptor)context.ActionDescriptor;
                var url = !string.IsNullOrEmpty(_actionPath) ? _actionPath : "/" + actionDescriptor.ControllerName.ToLower();

                IRoleSubModuleItemService _roleSubModuleItemService = (RoleSubModuleItemService)context.HttpContext.RequestServices.GetService(typeof(IRoleSubModuleItemService));
                RoleSubModuleItem permission = _roleSubModuleItemService.GetRoleSubModuleItemBySubModuleIdandRole(url, account.DefaultRoleId).Result;
                bool hasPermission = false;
                if (_operations.Any() && permission != null)
                {
                    foreach (ENUMOperation opt in _operations)
                    {
                        switch (opt)
                        {
                            case ENUMOperation.CREATE:
                                hasPermission = permission.CreateOperation.Value;
                                break;
                            case ENUMOperation.UPDATE:
                                hasPermission = permission.UpdateOperation.Value;
                                break;
                            case ENUMOperation.READ:
                                hasPermission = permission.ReadOperation.Value;
                                break;
                            case ENUMOperation.DELETE:
                                hasPermission = permission.DeleteOperation.Value;
                                break;
                        }

                        if (!hasPermission)
                        {
                            // role not authorized for the operation
                            context.Result = new JsonResult(new { message = "Unauthorized" }) { StatusCode = StatusCodes.Status401Unauthorized };
                            break;
                        }
                    }
                }
                else
                {
                    context.Result = new JsonResult(new { message = "Unauthorized" }) { StatusCode = StatusCodes.Status401Unauthorized };
                }
            }
            else
            {
                // not logged in 
                context.Result = new JsonResult(new { message = "Unauthorized" }) { StatusCode = StatusCodes.Status401Unauthorized };
            }
        }
    }
}