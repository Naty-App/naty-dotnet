namespace Naty.Core.Exceptions
{
    internal class NatyValidationException : NatyHttpRequestException
    {
        public NatyValidationException(string message) : base(message) { }
    }
}
