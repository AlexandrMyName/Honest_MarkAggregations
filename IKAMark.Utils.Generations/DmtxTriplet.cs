 

namespace DataMatrixGenerator.NetCore;

internal struct DmtxTriplet
{
    private byte[] _value;

    internal byte[] Value => _value ?? (_value = new byte[3]);
} 