using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BIM.Automation.Domain.ValueObjects;

namespace BIM.Automation.Geometry.Algorithms.Spatial
{
    public class KDTree
    {
        private class Node
        {
            public Vector3D Point;
            public Node Left;
            public Node Right;
        }

        private Node _root;

        public void Insert(Vector3D point)
        {
            _root = InsertRec(_root, point, 0);
        }

        private Node InsertRec(Node node, Vector3D point, int depth)
        {
            if (node == null)
                return new Node { Point = point };

            int axis = depth % 3;

            if ((axis == 0 && point.X < node.Point.X) ||
                (axis == 1 && point.Y < node.Point.Y) ||
                (axis == 2 && point.Z < node.Point.Z))
            {
                node.Left = InsertRec(node.Left, point, depth + 1);
            }
            else
            {
                node.Right = InsertRec(node.Right, point, depth + 1);
            }

            return node;
        }
    }
}
