using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Visitor.Pattern;

namespace Visitor.EcoSystem
{
    public class Forest : IEcoElement
    {
        public string Name { get; set; }
        public int TreeCount;
        public double Area;
        public bool HasWildfires;

        public void Accept(IEcoVisitor visitor)
        {
            visitor.VisitForest(this);
        }
    }
}
