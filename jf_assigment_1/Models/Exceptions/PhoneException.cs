namespace jf_assigment_1.Models.Exceptions
{
    public class PhoneException : Exception
    {
        public PhoneException() { }

        public PhoneException(string message) : base(message) { }

        public PhoneException(string message, Exception innerException)
            : base(message, innerException) { }

    }
}
