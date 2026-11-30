 
#region сборка DataMatrix.NetCore, Version=0.4.2.0, Culture=neutral, PublicKeyToken=null
// C:\Users\a.afonin\.nuget\packages\datamatrix.netcore\0.4.2\lib\net5.0\DataMatrix.NetCore.dll
// Decompiled with ICSharpCode.Decompiler 8.1.1.7464
#endregion

namespace DataMatrixGenerator.NetCore;

internal class DmtxRay2
{
    private DmtxVector2 _p;

    private DmtxVector2 _v;

    internal DmtxVector2 P
    {
        get
        {
            return _p ?? (_p = new DmtxVector2());
        }
        set
        {
            _p = value;
        }
    }

    internal DmtxVector2 V
    {
        get
        {
            return _v ?? (_v = new DmtxVector2());
        }
        set
        {
            _v = value;
        }
    }

    internal double TMin { get; set; }

    internal double TMax { get; set; }
}
 