 
namespace DataMatrixGenerator.NetCore;

internal struct DmtxBestLine
{
    internal int Angle { get; set; }

    internal int HOffset { get; set; }

    internal int Mag { get; set; }

    internal int StepBeg { get; set; }

    internal int StepPos { get; set; }

    internal int StepNeg { get; set; }

    internal int DistSq { get; set; }

    internal double Devn { get; set; }

    internal DmtxPixelLoc LocBeg { get; set; }

    internal DmtxPixelLoc LocPos { get; set; }

    internal DmtxPixelLoc LocNeg { get; set; }
} 