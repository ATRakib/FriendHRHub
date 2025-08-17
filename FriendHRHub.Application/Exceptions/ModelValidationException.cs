
using System;
using System.ComponentModel.DataAnnotations;

namespace FriendHRHub.Application.Exceptions
{
    public class ModelValidationException : Exception
    {
        public ValidationResult ValidationResult { get; private set; }

        public ModelValidationException(string message, ValidationResult result, string errorCode = null) : base(message)
        {
            ValidationResult = result;
        }
    }
}
