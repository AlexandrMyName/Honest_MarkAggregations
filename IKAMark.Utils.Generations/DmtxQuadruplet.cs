 

namespace DataMatrixGenerator.NetCore;

internal struct DmtxQuadruplet
{
    private byte[] _value;

    internal byte[] Value => _value ?? (_value = new byte[4]);
} 