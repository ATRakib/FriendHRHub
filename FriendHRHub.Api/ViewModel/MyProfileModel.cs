using System;
using System.Collections.Generic;
using System.Text;


namespace FriendHRHub.Api.ViewModel
{
    public partial class MyProfileModel
    {
        public MyProfileModel()
        {
           
        }
        public string Id { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string NationalId { get; set; }
        public string UserName { get; set; }
        public string Address { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public string ZipCode { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? DefaultRoleId { get; set; }
        public string Photo { get; set; }
        public DateTime? PwdTimeStamp { get; set; }
        public bool? IsActive { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public string DefaultRoleName { get; set; }
        public double? RatePerHour { get; set; }

        
    }

}
