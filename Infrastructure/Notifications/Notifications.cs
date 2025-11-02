using MiniStoreWorkshopAntiPatterns.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Notifications
{
    public class ConsoleEmailSender: IEmailSender
    {
        public void Send(string to, string subject, string body) 
            => Console.WriteLine($"[EMAIL] To:{to} Subj:{subject} Body:{body}");
    }

    public class ConsoleSmsSender:ISmsSender
    {
        public void Send(string phone, string message) =>
            Console.WriteLine($"[SMS] To:{phone} Msg:{message}");
    }
}
