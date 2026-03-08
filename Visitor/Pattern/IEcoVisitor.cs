using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Visitor.EcoSystem;

namespace Visitor.Pattern
{
    public interface IEcoVisitor
    {
        void VisitLake(Lake lake);
        void VisitForest(Forest forest);
        void VisitNature(NatureReserve natureReserve);
    }
}
