using System;
using System.Net.Http;

namespace Naty.Core.Exceptions
{
    internal class NatyHttpRequestException : HttpRequestException
    {
        public NatyHttpRequestException()
        {
        }

        public NatyHttpRequestException(string message) : base(message)
        {
        }

        public NatyHttpRequestException(string message, Exception inner) : base(message, inner)
        {
        }

        public NatyHttpRequestException(HttpRequestMessage request, Exception inner ) : 
            base($"[{request.Method.Method}] - {request.RequestUri}: {inner.Message}")
        {

        }
    }
}
