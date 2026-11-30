 

namespace DataMatrixGenerator.NetCore;

internal struct DmtxFollow
{

    private int _ptrIndex;

    internal int PtrIndex
    {
        set
        {
            _ptrIndex = value;
        }
    }

    internal byte CurrentPtr
    {
        get
        {
            return Ptr[_ptrIndex];
        }
        set
        {
            Ptr[_ptrIndex] = value;
        }
    }

    internal byte[] Ptr { get; set; }

    internal byte Neighbor
    {
        get
        {
            return Ptr[_ptrIndex];
        }
        set
        {
            Ptr[_ptrIndex] = value;
        }
    }

    internal int Step { get; set; }

    internal DmtxPixelLoc Loc { get; set; }
} 