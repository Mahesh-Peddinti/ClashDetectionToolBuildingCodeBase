using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BIM.Automation.Domain.ValueObjects;

namespace BIM.Automation.Geometry.Algorithms.Routing
{
    public class OrthogonalRouting
    {
        public List<Vector3D> Compute(Vector3D start, Vector3D end)
        {
            return new List<Vector3D>
            {
                start,
                new Vector3D(end.X, start.Y, start.Z),
                end
            };
        }
    }
}
