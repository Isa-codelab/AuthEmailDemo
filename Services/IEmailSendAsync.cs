using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuthEmailDemo.Services
{
    public interface IEmailSendAsync
    {
        Task SendAsync(string email, string subject, string message);
    }
}