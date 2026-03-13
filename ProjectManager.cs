using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8._2_OOAP
{
    public class ProjectManager : IMediator
    {
        public Customer ProjectCustomer { get; set; }
        public Programmer ProjectProgrammer { get; set; }
        public Tester ProjectTester { get; set; }

        public Action<string> LogMessage { get; set; }

        public void Send(string message, Colleague sender)
        {
            if (sender == ProjectCustomer)
            {
                if (LogMessage != null)
                    LogMessage($"[Менеджер]: Замовник надіслав запит: {message}. Передаю завдання Програмісту.");

                ProjectProgrammer.Receive("Необхідно реалізувати новий програмний модуль", LogMessage);
            }
            else if (sender == ProjectProgrammer)
            {
                if (LogMessage != null)
                    LogMessage($"[Менеджер]: Програміст повідомляє: {message}. Передаю завдання Тестувальнику.");

                ProjectTester.Receive("Модуль готовий, почніть перевірку якості", LogMessage);
            }
            else if (sender == ProjectTester)
            {
                if (message.Contains("баг"))
                {
                    if (LogMessage != null)
                        LogMessage($"[Менеджер]: Тестувальник виявив недолік. Повертаю код на доопрацювання Програмісту.");

                    ProjectProgrammer.Receive("Знайдено баг, необхідно виправити помилки", LogMessage);
                }
            }
        }
    }
}
