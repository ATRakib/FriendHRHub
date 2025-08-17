using System;
using System.Collections.Generic;
using System.Text;

namespace FriendHRHub.Application.Exceptions
{
    public class DuplicateEntityException : Exception
    {
        public string ErrorCode { get; private set; }

        public DuplicateEntityException(string message)
          : base(message)
        {
        }

        public DuplicateEntityException(string message, Exception innerException, string errorCode = null)
          : base(message, innerException)
        {
            ErrorCode = errorCode;
        }

        public DuplicateEntityException(string message, string errorCode)
          : base(message)
        {
            ErrorCode = errorCode;
        }

    }
}
