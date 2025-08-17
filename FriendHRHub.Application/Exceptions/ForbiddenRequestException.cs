using System;
using System.Collections.Generic;
using System.Text;

namespace FriendHRHub.Application.Exceptions
{
     public class ForbiddenRequestException : Exception
    {
        public string ErrorCode { get; private set; }

        public ForbiddenRequestException(string message)
          : base(message)
        {

        }

        public ForbiddenRequestException(string message, string errorCode)
         : base(message)
        {
            ErrorCode = errorCode;
        }

        public ForbiddenRequestException(string message, Exception innerException, string errorCode = null)
             : base(message, innerException)
        {
            ErrorCode = errorCode;
        }

    }
}
