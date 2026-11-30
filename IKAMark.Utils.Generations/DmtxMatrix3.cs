 
using System;

namespace DataMatrixGenerator.NetCore;

internal class DmtxMatrix3
{
    private double[,] _data;

    internal double this[int i, int j]
    {
        get
        {
            return _data[i, j];
        }
        set
        {
            _data[i, j] = value;
        }
    }

    private DmtxMatrix3()
    {
    }

    internal DmtxMatrix3(DmtxMatrix3 src)
    {
        _data = new double[3, 3]
        {
            {
                src[0, 0],
                src[0, 1],
                src[0, 2]
            },
            {
                src[1, 0],
                src[1, 1],
                src[1, 2]
            },
            {
                src[2, 0],
                src[2, 1],
                src[2, 2]
            }
        };
    }

    internal static DmtxMatrix3 Identity()
    {
        return Translate(0.0, 0.0);
    }

    internal static DmtxMatrix3 Translate(double tx, double ty)
    {
        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        double[,] obj = new double[3, 3]
        {
            { 1.0, 0.0, 0.0 },
            { 0.0, 1.0, 0.0 },
            { 0.0, 0.0, 1.0 }
        };
        obj[2, 0] = tx;
        obj[2, 1] = ty;
        dmtxMatrix._data = obj;
        return dmtxMatrix;
    }

    internal static DmtxMatrix3 Rotate(double angle)
    {
        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        dmtxMatrix._data = new double[3, 3]
        {
            {
                Math.Cos(angle),
                Math.Sin(angle),
                0.0
            },
            {
                0.0 - Math.Sin(angle),
                Math.Cos(angle),
                0.0
            },
            { 0.0, 0.0, 1.0 }
        };
        return dmtxMatrix;
    }

    internal static DmtxMatrix3 Scale(double sx, double sy)
    {
        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        dmtxMatrix._data = new double[3, 3]
        {
            { sx, 0.0, 0.0 },
            { 0.0, sy, 0.0 },
            { 0.0, 0.0, 1.0 }
        };
        return dmtxMatrix;
    }

    internal static DmtxMatrix3 Shear(double shx, double shy)
    {
        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        double[,] obj = new double[3, 3]
        {
            { 1.0, 0.0, 0.0 },
            { 0.0, 1.0, 0.0 },
            { 0.0, 0.0, 1.0 }
        };
        obj[0, 1] = shy;
        obj[1, 0] = shx;
        dmtxMatrix._data = obj;
        return dmtxMatrix;
    }

    internal static DmtxMatrix3 LineSkewTop(double b0, double b1, double sz)
    {
        if (b0 < DmtxConstants.DmtxAlmostZero)
        {
            throw new ArgumentException("b0 must be larger than zero in top line skew transformation");
        }

        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        dmtxMatrix._data = new double[3, 3]
        {
            {
                b1 / b0,
                0.0,
                (b1 - b0) / (sz * b0)
            },
            {
                0.0,
                sz / b0,
                0.0
            },
            { 0.0, 0.0, 1.0 }
        };
        return dmtxMatrix;
    }

    internal static DmtxMatrix3 LineSkewTopInv(double b0, double b1, double sz)
    {
        if (b1 < DmtxConstants.DmtxAlmostZero)
        {
            throw new ArgumentException("b1 must be larger than zero in top line skew transformation (inverse)");
        }

        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        dmtxMatrix._data = new double[3, 3]
        {
            {
                b0 / b1,
                0.0,
                (b0 - b1) / (sz * b1)
            },
            {
                0.0,
                b0 / sz,
                0.0
            },
            { 0.0, 0.0, 1.0 }
        };
        return dmtxMatrix;
    }

    internal static DmtxMatrix3 LineSkewSide(double b0, double b1, double sz)
    {
        if (b0 < DmtxConstants.DmtxAlmostZero)
        {
            throw new ArgumentException("b0 must be larger than zero in side line skew transformation (inverse)");
        }

        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        dmtxMatrix._data = new double[3, 3]
        {
            {
                sz / b0,
                0.0,
                0.0
            },
            {
                0.0,
                b1 / b0,
                (b1 - b0) / (sz * b0)
            },
            { 0.0, 0.0, 1.0 }
        };
        return dmtxMatrix;
    }

    internal static DmtxMatrix3 LineSkewSideInv(double b0, double b1, double sz)
    {
        if (b1 < DmtxConstants.DmtxAlmostZero)
        {
            throw new ArgumentException("b1 must be larger than zero in top line skew transformation (inverse)");
        }

        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        dmtxMatrix._data = new double[3, 3]
        {
            {
                b0 / sz,
                0.0,
                0.0
            },
            {
                0.0,
                b0 / b1,
                (b0 - b1) / (sz * b1)
            },
            { 0.0, 0.0, 1.0 }
        };
        return dmtxMatrix;
    }

    public static DmtxMatrix3 operator *(DmtxMatrix3 m1, DmtxMatrix3 m2)
    {
        DmtxMatrix3 dmtxMatrix = new DmtxMatrix3();
        dmtxMatrix._data = new double[3, 3];
        DmtxMatrix3 dmtxMatrix2 = dmtxMatrix;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                for (int k = 0; k < 3; k++)
                {
                    dmtxMatrix2[i, j] += m1[i, k] * m2[k, j];
                }
            }
        }

        return dmtxMatrix2;
    }

    public static DmtxVector2 operator *(DmtxVector2 vector, DmtxMatrix3 matrix)
    {
        double num = Math.Abs(vector.X * matrix[0, 2] + vector.Y * matrix[1, 2] + matrix[2, 2]);
        if (num <= DmtxConstants.DmtxAlmostZero)
        {
            throw new ArgumentException("Multiplication of vector and matrix resulted in invalid result");
        }

        return new DmtxVector2((vector.X * matrix[0, 0] + vector.Y * matrix[1, 0] + matrix[2, 0]) / num, (vector.X * matrix[0, 1] + vector.Y * matrix[1, 1] + matrix[2, 1]) / num);
    }

    public override string ToString()
    {
        return $"{_data[0, 0]}\t{_data[0, 1]}\t{_data[0, 2]}\n{_data[1, 0]}\t{_data[1, 1]}\t{_data[1, 2]}\n{_data[2, 0]}\t{_data[2, 1]}\t{_data[2, 2]}\n";
    }
}
 