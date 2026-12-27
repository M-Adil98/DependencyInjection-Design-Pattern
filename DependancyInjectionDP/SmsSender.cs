using System;
using System.Collections.Generic;
using System.Text;

namespace DependancyInjectionDP
{
    internal class SmsSender : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("SMS: " + message);
        }
    }
}
