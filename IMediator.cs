using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8._2_OOAP
{
    public interface IMediator
    {
        void Send(string message, Colleague sender);
    }
}
