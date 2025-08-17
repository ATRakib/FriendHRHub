using System;
using System.Collections.Generic;
using System.Text;

namespace FriendHRHub.Application.Exceptions
{
    public class InvalidArgumentException : Exception
    {
        public string ErrorCode { get; private set; }

        public InvalidArgumentException(string message)
        : base(message)
        {

        }

        public InvalidArgumentException(string message, Exception innerException, string errorCode = null)
        : base(message, innerException)
        {
            ErrorCode = errorCode;
        }

        public InvalidArgumentException(string message, string errorCode)
        : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
