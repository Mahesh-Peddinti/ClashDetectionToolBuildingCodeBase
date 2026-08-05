using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BIM.Automation.Domain.ValueObjects;

namespace BIM.Automation.Geometry.Algorithms.Spatial
{
    public class Octree
    {
        private readonly BoundingBox _boundary;
        private readonly List<BoundingBox> _objects = new List<BoundingBox>();
        private readonly int _capacity;
        private bool _divided;

        private Octree[] _children;

        public Octree(BoundingBox boundary, int capacity = 8)
        {
            _boundary = boundary;
            _capacity = capacity;
        }

        public bool Insert(BoundingBox box)
        {
            if (!_boundary.Intersects(box))
                return false;

            if (_objects.Count < _capacity)
            {
                _objects.Add(box);
                return true;
            }

            if (!_divided)
                Subdivide();

            foreach (var child in _children)
                if (child.Insert(box))
                    return true;

            return false;
        }

        private void Subdivide()
        {
            _children = new Octree[8];
            _divided = true;
            // Simplified — you can expand with full 3D partition logic
        }
    }
}
