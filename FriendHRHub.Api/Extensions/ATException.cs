namespace FriendHRHub.Api.Extensions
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
