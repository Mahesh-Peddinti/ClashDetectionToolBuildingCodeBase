using Autodesk.Revit.DB;
using BIM.Automation.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BIM.Automation.Shared.Helpers;

namespace BIM.Automation.Geometry.Utilities
{
    public static class GeometryUtils
    {
        public static BoundingBox ToDomainBoundingBox(BoundingBoxXYZ bbox)
        {
            return new BoundingBox(
                new Vector3D(bbox.Min.X, bbox.Min.Y, bbox.Min.Z),
                new Vector3D(bbox.Max.X, bbox.Max.Y, bbox.Max.Z));
        }

        public static bool IsValidSolid(Solid solid)
        {
            return solid != null && solid.Volume > MathHelper.Tolerance;
        }
    }
}
