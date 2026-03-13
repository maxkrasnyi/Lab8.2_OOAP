using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8._2_OOAP
{
    public class Tester : Colleague
    {
        public Tester(IMediator mediator) : base(mediator) { }

        public override void Receive(string message, Action<string> logMessage)
        {
            if (logMessage != null)
            {
                logMessage($"Тестувальник отримує програмний модуль: {message}");
            }
        }
    }
}
