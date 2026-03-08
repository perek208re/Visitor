using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Visitor.Pattern;

namespace Visitor.EcoSystem
{
    public class NatureReserve : IEcoElement
    {
        public string Name { get; set; }
        public int SpeciesCount;
        public bool IsFinanced;

        public void Accept(IEcoVisitor visitor)
        {
            visitor.VisitNature(this);
        }
    }
}
