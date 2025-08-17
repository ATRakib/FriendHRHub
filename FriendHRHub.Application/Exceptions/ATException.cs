using System;
using System.Collections.Generic;
using System.Text;

namespace FriendHRHub.Application.Exceptions
{    
    public class ATException : Exception
    {

        public ATException(string message)
          : base(message)
        {

        }

        public ATException(string message, Exception innerException)
           : base(message, innerException)
        {

        }
    }
}
