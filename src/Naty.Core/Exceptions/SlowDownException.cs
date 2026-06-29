using System;

namespace Naty.Core.Exceptions
{
    internal class SlowDownException : Exception
    {
        public SlowDownException(string message): base(message) { }        
    }
}
