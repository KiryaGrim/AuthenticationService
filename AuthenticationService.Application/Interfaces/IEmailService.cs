using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendResetPasswordEmailAsync(string to, string resetLink);
        Task SendConfirmEmailAsync(string to, string confirmLink);
    }
}
