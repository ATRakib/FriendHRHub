using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FriendHRHub.Api.Helpers
{
    public class SMSHelper
    {
        public static bool SendSMS(AppSettings appSettings, string reciepentNumbers, string message)
        {
            bool flag = false;
            string userName = appSettings.SmsUuserName;// @System.Configuration.ConfigurationManager.AppSettings["sms:userName"];
            string passwordSMS = appSettings.SmsPassword; // @System.Configuration.ConfigurationManager.AppSettings["sms:passwordSMS"];
            string serviceUrl = appSettings.SmsServiceUrl; // @System.Configuration.ConfigurationManager.AppSettings["sms:serviceUrl"];

            WebRequest request = null;
            HttpWebResponse response = null;
            string s = null;
            try
            {
                String msg = System.Uri.EscapeUriString(message);
                String number = System.Uri.EscapeUriString(reciepentNumbers);

                String url = serviceUrl + "?username=" + userName + "&password=" + passwordSMS + "&number=" + number + "&message=" + msg;
                request = WebRequest.Create(url);

                // Send the 'HttpWebRequest' and wait for response.
                response = (HttpWebResponse)request.GetResponse();
                Stream stream = response.GetResponseStream();
                Encoding ec = System.Text.Encoding.GetEncoding("utf-8");
                StreamReader reader = new System.IO.StreamReader(stream, ec);
                s = reader.ReadToEnd();
                Console.WriteLine(s);
                reader.Close();
                stream.Close();

                flag = true;
            }
            catch
            {
            }

            return flag;
        }
    }
}
