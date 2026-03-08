using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Visitor.Pattern;

namespace Visitor.EcoSystem
{
    public class Lake : IEcoElement
    {
        public string Name { get; set; }
        public double Clarity; 
        public double PollutionLevel;

        public void Accept(IEcoVisitor visitor)
        {
            visitor.VisitLake(this);
        }
    }
}
