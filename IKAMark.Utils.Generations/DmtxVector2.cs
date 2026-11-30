 
using System;

namespace DataMatrixGenerator.NetCore;

internal class DmtxVector2
{
    internal double X { get; set; }

    internal double Y { get; set; }

    internal DmtxVector2()
    {
        X = 0.0;
        Y = 0.0;
    }

    internal DmtxVector2(double x, double y)
    {
        X = x;
        Y = y;
    }

    public static DmtxVector2 operator +(DmtxVector2 v1, DmtxVector2 v2)
    {
        DmtxVector2 dmtxVector = new DmtxVector2(v1.X, v1.Y);
        dmtxVector.X += v2.X;
        dmtxVector.Y += v2.Y;
        return dmtxVector;
    }

    public static DmtxVector2 operator -(DmtxVector2 v1, DmtxVector2 v2)
    {
        DmtxVector2 dmtxVector = new DmtxVector2(v1.X, v1.Y);
        dmtxVector.X -= v2.X;
        dmtxVector.Y -= v2.Y;
        return dmtxVector;
    }

    public static DmtxVector2 operator *(DmtxVector2 v1, double factor)
    {
        return new DmtxVector2(v1.X * factor, v1.Y * factor);
    }

    internal double Cross(DmtxVector2 v2)
    {
        return X * v2.Y - Y * v2.X;
    }

    internal double Norm()
    {
        double num = Mag();
        if (num <= DmtxConstants.DmtxAlmostZero)
        {
            return -1.0;
        }

        X /= num;
        Y /= num;
        return num;
    }

    internal double Dot(DmtxVector2 v2)
    {
        return Math.Sqrt(X * v2.X + Y * v2.Y);
    }

    internal double Mag()
    {
        return Math.Sqrt(X * X + Y * Y);
    }

    internal double DistanceFromRay2(DmtxRay2 ray)
    {
        if (Math.Abs(1.0 - ray.V.Mag()) > DmtxConstants.DmtxAlmostZero)
        {
            throw new ArgumentException("DistanceFromRay2: The ray's V vector must be a unit vector");
        }

        return ray.V.Cross(this - ray.P);
    }

    internal double DistanceAlongRay2(DmtxRay2 ray)
    {
        if (Math.Abs(1.0 - ray.V.Mag()) > DmtxConstants.DmtxAlmostZero)
        {
            throw new ArgumentException("DistanceAlongRay2: The ray's V vector must be a unit vector");
        }

        return (this - ray.P).Dot(ray.V);
    }

    internal bool Intersect(DmtxRay2 p0, DmtxRay2 p1)
    {
        double num = p1.V.Cross(p0.V);
        if (Math.Abs(num) < DmtxConstants.DmtxAlmostZero)
        {
            return false;
        }

        double num2 = p1.V.Cross(p1.P - p0.P);
        return PointAlongRay2(p0, num2 / num);
    }

    internal bool PointAlongRay2(DmtxRay2 ray, double t)
    {
        if (Math.Abs(1.0 - ray.V.Mag()) > DmtxConstants.DmtxAlmostZero)
        {
            throw new ArgumentException("PointAlongRay: The ray's V vector must be a unit vector");
        }

        DmtxVector2 dmtxVector = new DmtxVector2(ray.V.X * t, ray.V.Y * t);
        X = ray.P.X + dmtxVector.X;
        Y = ray.P.Y + dmtxVector.Y;
        return true;
    }
} 