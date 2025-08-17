using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using FriendHRHub.Api.Extensions;
using FriendHRHub.Api.Helpers;
using FriendHRHub.Api.ViewModel;
using FriendHRHub.Application;
using FriendHRHub.Application.Repository;
using FriendHRHub.Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using UserSession = FriendHRHub.Api.Helpers.UserSession;

namespace FriendHRHub.Api.Controllers
{
    public class AccountController : BaseController
    {
        private IUserService userService;
        private ISecurityService securityService;
        private IRoleService roleService;
        private readonly AppSettings _appSettings;


        public AccountController(IUserService userService,
            ISecurityService securityService,
            IRoleService roleService,
            ILogger<AccountController> logger,
            IOptions<AppSettings> appSettings,
            IMapper mapper) : base(mapper, logger)
        {
            this.userService = userService;
            this.securityService = securityService;
            this.roleService = roleService;
            _appSettings = appSettings.Value;
        }



        [Route("/api/[Controller]/SetTimeZoneOffset")]
        [HttpPost()]
        public async void SetTimeZoneOffset(long timeZoneOffset)
        {
            UserSession.SetTimeZoneOffset(HttpContext.Session, timeZoneOffset);
        }

        [Route("/api/[Controller]/CheckLogin")]
        [HttpPost()]
        public async Task<ActionResult> CheckLogin([FromBody] LoginModel user)
        {
            var message = string.Empty;
            string chk = string.Empty;
            user.Password = await this.securityService.GenerateHashWithSalt(user.Password, user.UserName);
            try
            {
                UserProfile aUser = _mapper.Map<UserProfile>(user);
                aUser = await this.userService.AuthenticateUser(aUser);

                if (aUser.UserName == null)
                {
                    message = "There is no such user.";
                }

                if (aUser.UserName != null && aUser.Password != user.Password)
                {
                    message = "Wrong username or password.";
                    aUser.Password = null;
                }

                if (aUser.IsActive == false)
                {
                    message = "The User is Inactive.";
                }

                if (aUser.Password != null && aUser.IsActive != false)
                {
                    var userModel = _mapper.Map<UserBaseModel>(aUser);
                    var userModel2 = _mapper.Map<UserLoginResponseModel>(aUser);

                    userModel2.JwtToken = GenerateJwtToken(userModel, 2);
                    userModel2.DefaultRoleId = aUser.DefaultRoleId.ToString();

                    aUser.LoginStatus = "0";
                    var updateLoginStatus = await this.userService.UpdateUser(aUser);


                    return Json(new
                    {
                        Data = userModel2,
                        IsSuccess = true
                    });
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                Data = false,
                Message = message
            });
        }


        //[Authorize(ENUMOperation.READ)]
        [Route("/api/[Controller]/refresh-token")]
        [HttpPost()]
        public async Task<ActionResult> RefreshToken([FromBody] UserLoginResponseModel userIn)
        {
            if (userIn == null)
                return Json(new
                {
                    IsSuccess = false
                });

            var token = userIn.JwtToken;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var accountId = jwtToken.Claims.First(x => x.Type == "id").Value;
            var userGroup = int.Parse(jwtToken.Claims.First(x => x.Type == "userGroup").Value);

            // attach account to context on successful jwt validation
            UserLoginResponseModel userBaseModel = null;
            UserBaseModel userModel = null;
            if (userGroup == 1)
            {
                var user = await userService.GetUser(accountId);
                userModel = _mapper.Map<UserBaseModel>(user);
                userBaseModel = _mapper.Map<UserLoginResponseModel>(user);
            }
            else if (userGroup == 2)
            {
                var user = await userService.GetUser(accountId);
                userModel = _mapper.Map<UserBaseModel>(user);
                userBaseModel = _mapper.Map<UserLoginResponseModel>(user);
            }
            userBaseModel.JwtToken = GenerateJwtToken(userModel, 2);



            return Json(new
            {
                Data = userBaseModel,
                IsSuccess = true
            });
        }

        private string GenerateJwtToken(UserBaseModel account, int userGroup = 2)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                    new Claim("id", account.Id.ToString()),
                    new Claim("userGroup", userGroup.ToString()),
                }),
                Expires = DateTime.UtcNow.AddMinutes(600),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            HttpContext.Items["Account"] = account;

            return tokenHandler.WriteToken(token);
        }

        [HttpPost]
        [Route("api/[controller]/Forgotpassword")]
        public async Task<ResponseModel<ForgetPasswordModel>> Forgotpassword([FromBody] ForgetPasswordModel login)
        {
            var email = login.Email;
            var mobileNo = login.MobileNo;
            var isSuccess = true;
            string message = "";
            var messageSendStatus = false;

            UserProfile user = new UserProfile();

            if (!string.IsNullOrEmpty(login.Email) && !string.IsNullOrEmpty(login.MobileNo))
            {
                user = userService.GetAllUser(x => x.Phone == login.MobileNo && x.Email == login.Email).Result.FirstOrDefault(); //TODO: add isDeleted =False
            }
            else if (string.IsNullOrEmpty(login.Email) && !string.IsNullOrEmpty(login.MobileNo))
            {
                user = userService.GetAllUser(x => x.Phone == login.MobileNo).Result.FirstOrDefault();//TODO: add isDeleted =False
            }
            else if (!string.IsNullOrEmpty(login.Email) && string.IsNullOrEmpty(login.MobileNo))
            {
                user = userService.GetAllUser(x => x.Email == login.Email).Result.FirstOrDefault();//TODO: add isDeleted =False
            }
            //var user = userService.GetAllUser(x => x.Phone == login.MobileNo || x.Email == login.Email).Result.FirstOrDefault();

            if (user != null)
            {
                email = user.Email;
                mobileNo = user.Phone;
                if (!string.IsNullOrEmpty(mobileNo))
                {
                    try
                    {
                        // send mail
                        message = AccountHelper.ResetPassword(_appSettings, securityService, userService, user, out messageSendStatus, out message);

                        // send sms
                        var forgetpwMsg = _appSettings.ForgetPasswordMsg;
                        forgetpwMsg = string.Format(forgetpwMsg, mobileNo);
                        //if (SMSHelper.SendSMS(_appSettings, mobileNo, forgetpwMsg))
                        //{
                        //    message = message + " " + "Message sent successfully!";
                        //}

                    }
                    catch (Exception ex)
                    {
                        message += "Not Sent. Error Found\n";
                    }
                }
                else
                {
                    message += "Invalid Mobile!\n";
                }

            }
            else
            {
                throw new NotFoundResultException("User not found with this email or mobile no.");
            }


            return new ResponseModel<ForgetPasswordModel>
            {
                Data = null,
                IsSuccess = isSuccess,
                Message = message
            };
        }

        //[Authorize(ENUMOperation.READ)]
        [Route("/api/[Controller]/Userlogout")]
        [HttpGet]
        public async Task<bool> Userlogout()
        {
            try
            {
                var LoggedUser = (UserBaseModel)HttpContext.Items["Account"];
                var aUser = await this.userService.GetUser(LoggedUser.Id);
                aUser.LoginStatus = "3";
                var updateLoginStatus = await this.userService.UpdateUser(aUser);

            }
            catch (Exception ex)
            {

            }
            return true;
        }

        [Route("/api/[Controller]/UserDelete")]
        [HttpGet]
        public async Task<ResponseModel<string>> UserDelete()
        {
            string message = "";
            var messageSendStatus = false;
            bool isSuccess = false;
            try
            {
                var LoggedUser = (UserBaseModel)HttpContext.Items["Account"];
                var aUser = await this.userService.GetUser(LoggedUser.Id);

                // send mail
                isSuccess = AccountHelper.AccountDeleteRequestEmail(_appSettings, LoggedUser, out messageSendStatus, out message);
                if (isSuccess)
                {
                    //aUser.IsActive = false;
                    //aUser.IsDeleted = true;
                    //bool updateStatus = await this.userService.UpdateUser(aUser);
                    message = "Your deletion request has been submitted. Please allow 72 hours for full deletion to be completed.";
                }
                else
                {
                    message = "Faild to send account delete request.";
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return new ResponseModel<string>
            {
                Data = "",
                IsSuccess = isSuccess,
                Message = message,
            };
        }


    }
}
