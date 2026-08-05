using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;

namespace BIM.Automation.Geometry.Kernels
{
    public class BRepKernel
    {
        public List<Solid> ExtractSolids(Element element)
        {
            var solids = new List<Solid>();

            var geo = element.get_Geometry(new Options());

            foreach (var obj in geo)
            {
                if (obj is Solid solid && solid.Volume > 0)
                    solids.Add(solid);
            }

            return solids;
        }
    }
}
