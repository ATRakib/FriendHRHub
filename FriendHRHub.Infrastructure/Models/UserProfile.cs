using System;
using System.Collections.Generic;

#nullable disable

namespace FriendHRHub.Infrastructure.Models
{
    public partial class UserProfile
    {
        public UserProfile()
        {
           
            Notifications = new HashSet<Notification>();
            
        }

        public string Id { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string NationalId { get; set; }
        public string UserName { get; set; }
        public string Address { get; set; }
        public int? CountryId { get; set; }
        public string Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? DefaultRoleId { get; set; }
        public DateTime? PwdTimeStamp { get; set; }
        public int? CityId { get; set; }
        public string ZipCode { get; set; }
        public string Photo { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public double? RatePerHour { get; set; }
        public string PromotionalCode { get; set; }
        public string LoginStatus { get; set; }

 
        public virtual Role DefaultRole { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
       
    }
}
