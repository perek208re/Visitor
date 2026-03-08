using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Visitor.EcoSystem;

namespace Visitor.Pattern
{
    public interface IEcoElement
    {
        string Name { get; }
        void Accept(IEcoVisitor visitor);
    }
}
