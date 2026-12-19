using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.Exceptions
{
    public class ValidationExceptionException : Exception
    {
        public ValidationExceptionException(string message)
        : base(message)
        {
        }
    }
}
