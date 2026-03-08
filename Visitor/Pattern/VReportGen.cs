using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Visitor.EcoSystem;

namespace Visitor.Pattern
{
    public class VReportGen : IEcoVisitor
    {
        private StringBuilder sb = new StringBuilder();
        public string GetFullReport() => sb.ToString();
        public void VisitForest(Forest forest) =>
            sb.AppendLine($"[Ліс: {forest.Name}] Площа: {forest.Area} га, Дерев: {forest.TreeCount}.");
        public void VisitLake(Lake lake) =>
            sb.AppendLine($"[Озеро: {lake.Name}] Прозорість: {lake.Clarity * 100}%, Забруднення: {lake.PollutionLevel}.");
        public void VisitNature(NatureReserve reserve) =>
            sb.AppendLine($"[Заповідник: {reserve.Name}] Видів під захистом: {reserve.SpeciesCount}.");
    }
}
