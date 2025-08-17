using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace FriendHRHub.Api.Helpers
{
    public class EmailUtilityClass
    {
        public string EmailAddress { get; set; }
        public bool SendMail(AppSettings appSettings, string to, string cc, string subject, string body, string siteUrl)
        {
            bool mailStatus = false;

            MailMessage m = new MailMessage();
            SmtpClient sc = new SmtpClient()
            {
                Host = appSettings.SmtpHost,
                Port = appSettings.SmtpPort,
                Credentials = new System.Net.NetworkCredential(appSettings.SmtpUser, appSettings.SmtpPass)
            };

            sc.EnableSsl = true;
            sc.UseDefaultCredentials = false;
            sc.Credentials = new System.Net.NetworkCredential(appSettings.SmtpUser, appSettings.SmtpPass);
            sc.DeliveryMethod = SmtpDeliveryMethod.Network;
            m.Subject = subject;
            m.IsBodyHtml = true;
            m.Body = body;
            m.Sender = new MailAddress(appSettings.SmtpSender);
            m.From = new MailAddress(appSettings.SmtpSender);

            if (cc != null)
            {
                var ccList = cc?.Split(',').ToList();
                foreach (var mbcc in ccList)
                {
                    m.CC.Add(mbcc);
                }
            }
            try
            {
                m.To.Add(to); //to
                sc.Send(m);
                mailStatus = true;
            }
            catch (Exception e)
            {
                mailStatus = false;
            }
            return mailStatus;
        }
        public bool SendMailForgetPassWord(AppSettings appSettings, string to, string subject, string body, string siteUrl, string sender)
        {
            bool mailStatus = false;

            MailMessage m = new MailMessage();
            SmtpClient sc = new SmtpClient()
            {
                Host = appSettings.SmtpHost,
                Port = appSettings.SmtpPort,
                Credentials = new System.Net.NetworkCredential(appSettings.SmtpUser, appSettings.SmtpPass)
            };
            
            sc.EnableSsl = true;
            sc.UseDefaultCredentials = false;
            sc.Credentials = new System.Net.NetworkCredential(appSettings.SmtpUser, appSettings.SmtpPass);
            sc.DeliveryMethod = SmtpDeliveryMethod.Network;
            m.Subject = subject;
            m.IsBodyHtml = true;
            m.Body = body + "<br>" + "<br>" + siteUrl + "<br>" + sender;
            m.Sender = new MailAddress(appSettings.SmtpSender);
            m.From = new MailAddress(appSettings.SmtpSender);

            try
            {
                m.To.Add(to); //to
                sc.Send(m);
                mailStatus = true;
            }
            catch (Exception ex)
            {
                mailStatus = false;
            }
            return mailStatus;
        }

        public bool SendSubscriberToAdmin(AppSettings appSettings, string to, string subject, string body)
        {
            bool mailStatus = false;

            MailMessage m = new MailMessage();
            SmtpClient sc = new SmtpClient()
            {
                Host = appSettings.SmtpHost,
                Port = appSettings.SmtpPort,
                Credentials = new System.Net.NetworkCredential(appSettings.SmtpUser, appSettings.SmtpPass)
            };
            m.Subject = subject;
            m.IsBodyHtml = true;
            m.Body = body + "<br>" + "<br>";
            m.Sender = new MailAddress(appSettings.SmtpSender);
            m.From = new MailAddress(appSettings.SmtpSender);

            try
            {
                m.To.Add(to); //to
                sc.Send(m);
                mailStatus = true;
            }
            catch (Exception ex)
            {
                mailStatus = false;
            }
            return mailStatus;
        }

        public bool SendEmailCustomerToMarketplaceItemOwner(AppSettings appSettings, string to, string from, string subject, string body)
        {
            bool mailStatus = false;

            MailMessage m = new MailMessage();
            SmtpClient sc = new SmtpClient()
            {
                Host = appSettings.SmtpHost,
                Port = appSettings.SmtpPort,
                Credentials = new System.Net.NetworkCredential(appSettings.SmtpUser, appSettings.SmtpPass)
            };
            m.Subject = subject;
            m.IsBodyHtml = true;
            m.Body = body + "<br>" + "<br>";
            m.Sender = new MailAddress(to);
            m.From = new MailAddress(from);

            try
            {
                m.To.Add(to); //to
                sc.Send(m);
                mailStatus = true;
            }
            catch (Exception ex)
            {
                mailStatus = false;
            }
            return mailStatus;
        }
    }
}
