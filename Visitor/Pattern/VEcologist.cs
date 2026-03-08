using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Visitor.EcoSystem;

namespace Visitor.Pattern
{
    public class VEcologist : IEcoVisitor
    {
        public string Result { get; private set; }
        public void VisitForest(Forest forest)
        {
            if (forest.HasWildfires) Result = "Критичний (Пожежа!)";
            else if (forest.TreeCount / forest.Area < 100) Result = "Задовільний (Мала щільність)";
            else Result = "Відмінний";
        }

        public void VisitLake(Lake lake)
        {
            if (lake.PollutionLevel > 0.5) Result = "Небезпечний (Забруднення)";
            else if (lake.Clarity < 0.3) Result = "Поганий (Мутна вода)";
            else Result = "Чистий";
        }

        public void VisitNature(NatureReserve reserve)
        {
            if (reserve.SpeciesCount < 5) Result = "Потребує уваги (Мало видів)";
            else if (!reserve.IsFinanced) Result = "Ризикований (Немає фінансування)";
            else Result = "Стабільний";
        }
    }
}
