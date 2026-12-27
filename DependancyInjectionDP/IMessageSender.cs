using System;
using System.Collections.Generic;
using System.Text;

namespace DependancyInjectionDP
{
    internal interface IMessageSender
    {
        void SendMessage(string message);
    }
}
