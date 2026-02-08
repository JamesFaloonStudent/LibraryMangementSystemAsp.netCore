namespace jf_assigment_1.Models.Exceptions
{
    public class MissingFieldsException : Exception
    {
        public MissingFieldsException() { }

        public MissingFieldsException(string message) : base(message) { }

        public MissingFieldsException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
