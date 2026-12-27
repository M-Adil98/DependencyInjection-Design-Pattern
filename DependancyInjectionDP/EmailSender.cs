using System;
using System.Collections.Generic;
using System.Text;

namespace DependancyInjectionDP
{
    internal class EmailSender : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Email: " + message);
        }
    }
}
