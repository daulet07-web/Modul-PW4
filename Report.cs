using modulPW4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modulPW4
{
    internal class Report : IDocument
    {
        public void Open()
        {
            Console.WriteLine("Report opened.");
        }
    }
}