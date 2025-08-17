using System;
using System.Collections.Generic;

#nullable disable

namespace FriendHRHub.Api.ViewModel
{
    public partial class MarketPlaceItemCustomer
    {
        public int Id { get; set; }
        public int MarketPlaceItemId { get; set; }
        public string CustomerId { get; set; }
        public string MessageBody { get; set; }
        public string MessageSubject { get; set; }
        public DateTime? DateOfSending { get; set; }
        public string AttachedImageUrl { get; set; }


    }
}
