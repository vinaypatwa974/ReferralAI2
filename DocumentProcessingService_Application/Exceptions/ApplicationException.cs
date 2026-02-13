using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Application.Exceptions
{
    public abstract class ApplicationException : Exception
    {
        public string ErrorCode { get; }

        protected ApplicationException(string errorCode, string message)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }

    public sealed class RetryableException : ApplicationException
    {
        public RetryableException(string errorCode, string message)
            : base(errorCode, message)
        {
        }
    }

    public sealed class PermanentException : ApplicationException
    {
        public PermanentException(string errorCode, string message)
            : base(errorCode, message)
        {
        }
    }
}
