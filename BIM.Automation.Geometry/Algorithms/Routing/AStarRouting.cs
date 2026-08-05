using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BIM.Automation.Domain.ValueObjects;

namespace BIM.Automation.Geometry.Algorithms.Routing
{
    public class AStarRouting
    {
        public List<Vector3D> Compute(Vector3D start, Vector3D end)
        {
            // Simplified A* (extend with grid/graph later)
            return new List<Vector3D> { start, end };
        }
    }
}
