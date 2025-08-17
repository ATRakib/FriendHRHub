using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FriendHRHub.Application.Repository
{
    public class ServiceUtil<T> where T : class
    {
        protected static ILogger _logger = (new LoggerFactory()).CreateLogger("ServiceActionLog");
        protected static ILogger _logger2 = (new LoggerFactory()).CreateLogger("ServiceUtil");
        private static ICacheProvider cacheProvider = new CacheProvider();
        public static HttpContext Current => new HttpContextAccessor().HttpContext;

        public static void WriteActionLog(object id, ENUMOperation opt, T entity = null)
        {
            //try
            //{
            //    string xml = null;
            //    if (entity != null)
            //    {
            //        XmlSerializer xsSubmit = GetXmlSerilizer(entity);

            //        using (StringWriter sww = new StringWriter())
            //        using (XmlWriter writer = XmlWriter.Create(sww))
            //        {
            //            xsSubmit.Serialize(writer, entity);
            //            xml = sww.ToString();
            //        }
            //    }

            //    WriteActionLog(ServiceUtil<T>.Current.Session.Get<Int32>("LoggedInUserId"), DateTime.UtcNow, id.ToString(), xml, opt.ToString(), typeof(T).Name);
            //}
            //catch (Exception ex)
            //{
            //    _logger2.LogError("Error in writing action log", ex);
            //}
        }

        public static void WriteActionLog(Int32 Who, DateTime When, String AffectedRecordId, String What, String ActionCRUD, String Entity, int SubModuleItemId = 0)
        {
            //try
            //{
            //    //log4net.GlobalContext.Properties["Who"] = Who;
            //    //log4net.GlobalContext.Properties["When"] = When;
            //    //log4net.GlobalContext.Properties["AffectedRecordId"] = AffectedRecordId;
            //    //log4net.GlobalContext.Properties["What"] = What;
            //    //log4net.GlobalContext.Properties["ActionCRUD"] = ActionCRUD;
            //    //log4net.GlobalContext.Properties["Entity"] = Entity;
            //    ////log4net.GlobalContext.Properties["SubModuleItemId"] = SubModuleItemId;
            //    _logger.LogInformation("");
            //}
            //catch (Exception)
            //{
            //    //
            //}
        }

        private static XmlSerializer GetXmlSerilizer(T entity)
        {
            XmlSerializer xsSubmit = cacheProvider.GetFromCache<XmlSerializer>(typeof(T).Name);

            if (xsSubmit == null)
            {
                XmlAttributeOverrides overrides = new XmlAttributeOverrides();
                XmlAttributes attribs = new XmlAttributes();
                attribs.XmlIgnore = true;
                PropertyInfo[] properties = entity.GetType().GetProperties().Where(p => p.GetMethod.IsVirtual).ToArray();
                if (properties.Length > 0)
                {
                    for (int i = 0; i < properties.Length; i++)
                    {
                        overrides.Add(typeof(T), properties[i].Name, attribs);
                    }
                }

                xsSubmit = new XmlSerializer(entity.GetType(), overrides);
                if (xsSubmit != null)
                {
                    cacheProvider.SetCache<XmlSerializer>(typeof(T).Name, xsSubmit);
                }
            }

            return xsSubmit;
        }

    }
}
