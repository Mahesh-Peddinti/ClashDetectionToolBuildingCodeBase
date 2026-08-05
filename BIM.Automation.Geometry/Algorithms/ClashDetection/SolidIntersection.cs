using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using BIM.Automation.Shared.Constants;

namespace BIM.Automation.Geometry.Algorithms.ClashDetection
{
    public static class SolidIntersection
    {
        public static bool HasIntersection(Solid a, Solid b, out double volume)
        {
            volume = 0;

            if (a == null || b == null)
                return false;

            try
            {
                Solid intersect = BooleanOperationsUtils.ExecuteBooleanOperation(
                    a,
                    b,
                    BooleanOperationsType.Intersect);

                if (intersect != null && intersect.Volume > GlobalConstants.MinimumClashVolume)
                {
                    volume = intersect.Volume;
                    return true;
                }
            }
            catch
            {
                // invalid geometry cases
            }

            return false;
        }
    }
}
