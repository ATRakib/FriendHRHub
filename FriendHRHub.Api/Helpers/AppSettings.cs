using System.Collections.Generic;

namespace FriendHRHub.Api.Helpers
{
    public class AppSettings
    {
        public string Secret { get; set; }

        // refresh token time to live (in days), inactive tokens are
        // automatically deleted from the database after this time
        public int RefreshTokenTTL { get; set; }

        public string EmailFrom { get; set; }
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUser { get; set; }
        public string SmtpPass { get; set; } 
        public string SmtpSender { get; set; }

        public string AdminUser { get; set; }
     
        public string ForgetPasswordMsg { get; set; }
     
        public string CreateUserMsg { get; set; }

        public string SmsUuserName { get; set; }
        public string SmsPassword { get; set; }
        public string SmsServiceUrl { get; set; }

   
        public int AdminRole { get; set; }
        public int SAdminRole { get; set; }
        public int Administrator { get; set; }

        public string SiteUrl { get; set; }
     

        public int defCountryId { get; set; }

        public List<string> UserRole { get; set; }
        public List<string> RegisterRole { get; set; }

        public int BloomecoServiceChargePercentageWithoutPromotionalCode { get; set; }
        public int BloomecoServiceChargePercentageWithPromotionalCode { get; set; }
        public string TaskSubCategoryFrontImageUrl { get; set; }
        public int MarketierCommissionPercentage { get; set; }

        public string DeleteAdmin { get; set; }
        public string DeleteAdminCC { get; set; }


        public string SiteCompanyName { get; set; }
        public string SiteCompanyAddress1 { get; set; }
        public string SiteCompanyAddress2 { get; set; }
        public string SiteContactPhone { get; set; }
        public string SiteContactEmail { get; set; }
    }
}