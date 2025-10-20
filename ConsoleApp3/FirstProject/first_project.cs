using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.FirstProject
{
    internal class Point3D : ICloneable, IComparable<Point3D>
    {
        #region First_Project
        public double x { set; get; }
        public double y { set; get; }
        public double z { set; get; }
        public Point3D(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        public Point3D() : this(0, 0, 0) { }
        public Point3D(double value) : this(value, value, value) { }
        public override string ToString()
        {
            return $"X : {x} , Y:{y}, Z:{z}";
        }
        public object Clone()
        {
            return new Point3D(this.X, this.Y, this.Z);
        }

        public int CompareTo(Point3D? other)
        {
            int Compare_1 = x.CompareTo(other.x);
            if (Compare_1 != 0)
            {
                return Compare_1;
            }
            return y.CompareTo(other.y);
        }
        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if (ReferenceEquals(p1, p2)) return true;
            if (p1 is null || p2 is null) return false;
            return p1.Equals(p2);
        }

        public static bool operator !=(Point3D p1, Point3D p2)
        {
            return !(p1 == p2);
        }
        #endregion
    }
}
