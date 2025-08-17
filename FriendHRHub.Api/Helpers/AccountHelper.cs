using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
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

namespace FriendHRHub.Api.Helpers
{
    public class AccountHelper
    {
        public static string ResetPassword(AppSettings appSettings, ISecurityService securityService, IUserService userService, UserProfile user, out bool isSuccess, out string message)
        {
            //user.UserName = user.MobileNo + "_" + user.FullName.Replace(" ", string.Empty);
            string tempPwd = user.Phone;
            user.Password = user.Phone;
            user.Password = securityService.GenerateHashWithSalt2(user.Password, user.UserName);
            userService.UpdateUser(user);

            EmailUtilityClass emailObj = new EmailUtilityClass();
            var emailSubject = "Password Recovery Confirmation ";// @System.Configuration.ConfigurationManager.AppSettings["mail:PasswordRecovery:Subject"];
            var emailBody = "Dear user, /r/n /r/n your password is:{0} /r/n Thanks! for being with us. /r/n"; // @System.Configuration.ConfigurationManager.AppSettings["mail:PasswordRecovery:Body"];
            emailBody = string.Format(emailBody, tempPwd);
            emailBody = emailBody.Replace("/r/n", "<br>");
            string str = appSettings.SiteUrl; // @System.Configuration.ConfigurationManager.AppSettings["mail:SourceUrl"];
            string str1 = "<a href=" + str + ">Click here</a>";
            var siteUrl = appSettings.SiteUrl; //@System.Configuration.ConfigurationManager.AppSettings["mail:SiteUrl"];
            siteUrl = string.Format(siteUrl, str1);
            siteUrl = siteUrl.Replace("/r/n", "<br>");

            var sender = appSettings.SmtpSender; //@System.Configuration.ConfigurationManager.AppSettings["mail:Sender"];
            sender = sender.Replace("/r/n", "<br>");

            isSuccess = emailObj.SendMailForgetPassWord(appSettings, user.Email, emailSubject, emailBody, siteUrl, sender);
            if (isSuccess == true)
                message = "Email sent to the email address " + user.Email + " successfully!";
            else
                message = "Email could not send!";

            return message;
        }


        public static bool MarketPlaceItemReplyEmail(AppSettings appSettings, ISecurityService securityService, MarketPlaceItemCustomer customer, UserProfile owner, string senderEmail, out bool isSuccess, out string message)
        {
            string tempName = owner.FullName;

            EmailUtilityClass emailObj = new EmailUtilityClass();
            var emailSubject = customer.MessageSubject;
            var emailBody = "Hello " + owner.FullName + ",/r/n /r/n" + customer.MessageBody;
            //emailBody = emailBody + "<img src="+customer.AttachedImageUrl+" /><br />";
            emailBody = string.Format(emailBody, tempName);
            emailBody = emailBody.Replace("/r/n", "<br>");
            
            string str = appSettings.SiteUrl; // @System.Configuration.ConfigurationManager.AppSettings["mail:SourceUrl"];
            string str1 = "<a href=" + str + ">Click here</a>";
            var siteUrl = appSettings.SiteUrl; //@System.Configuration.ConfigurationManager.AppSettings["mail:SiteUrl"];
            siteUrl = string.Format(siteUrl, str1);
            siteUrl = siteUrl.Replace("/r/n", "<br>");

            var sender = senderEmail; //@System.Configuration.ConfigurationManager.AppSettings["mail:Sender"];
            sender = sender.Replace("/r/n", "<br>");

            var adminEmail = owner.Email;

            //isSuccess = emailObj.SendMailForgetPassWord(appSettings, adminEmail, emailSubject, emailBody, siteUrl, sender);
            isSuccess = emailObj.SendEmailCustomerToMarketplaceItemOwner(appSettings, adminEmail, sender, emailSubject, emailBody);

            if (isSuccess == true)
                message = "Email sent to the email address " + adminEmail + " successfully!";
            else
                message = "Email could not send!";

            return isSuccess;
        }

        public static bool AccountDeleteRequestEmail(AppSettings appSettings, UserBaseModel user, out bool isSuccess, out string message)
        {
            EmailUtilityClass emailObj = new EmailUtilityClass();
            var emailSubject = "Request For User Account Delete, Bloomeco";
            var emailBody = "Hello Admin, /r/n";
            emailBody += "User Name: " + user.UserName + " Send a request to delete his/her account." + ",/r/n /r/n";

            emailBody = emailBody.Replace("/r/n", "<br>");

            string str = appSettings.SiteUrl;
            string siteUrl = "site url: <a href=" + str + ">" + str + "</a>";
            emailBody += siteUrl;

            isSuccess = emailObj.SendMail(appSettings, appSettings.DeleteAdmin, appSettings.DeleteAdminCC, emailSubject, emailBody, str);

            if (isSuccess == true)
                message = "Email sent to the email address " + appSettings.DeleteAdmin + "," + appSettings.DeleteAdminCC + " successfully!";
            else
                message = "Email could not send!";

            return isSuccess;
        }

    }
}