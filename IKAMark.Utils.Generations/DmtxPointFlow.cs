  

namespace DataMatrixGenerator.NetCore;

internal class DmtxPointFlow
{
    internal int Plane { get; set; }

    internal int Arrive { get; set; }

    internal int Depart { get; set; }

    internal int Mag { get; set; }

    internal DmtxPixelLoc Loc { get; set; }
} 