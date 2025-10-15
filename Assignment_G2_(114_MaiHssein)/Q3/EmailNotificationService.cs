using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_G2__114_MaiHssein_.Q3
{
    internal class EmailNotificationService:INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"📧 Sending Email to {recipient}: {message}");
        }
    }
}
