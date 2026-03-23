using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Domain.Exceptions
{
    public sealed class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException()
            : base("Неверный адрес электронной почты или пароль.")
        {
        }

        public InvalidCredentialsException(string message)
            : base(message)
        {
        }
    }
}
