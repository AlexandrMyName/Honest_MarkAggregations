 

namespace DataMatrixGenerator.NetCore;

internal class DmtxRegion
{
    internal int JumpToPos { get; set; }

    internal int JumpToNeg { get; set; }

    internal int StepsTotal { get; set; }

    internal DmtxPixelLoc FinalPos { get; set; }

    internal DmtxPixelLoc FinalNeg { get; set; }

    internal DmtxPixelLoc BoundMin { get; set; }

    internal DmtxPixelLoc BoundMax { get; set; }

    internal DmtxPointFlow FlowBegin { get; set; }

    internal int Polarity { get; set; }

    internal int StepR { get; set; }

    internal int StepT { get; set; }

    internal DmtxPixelLoc LocR { get; set; }

    internal DmtxPixelLoc LocT { get; set; }

    internal int LeftKnown { get; set; }

    internal int LeftAngle { get; set; }

    internal DmtxPixelLoc LeftLoc { get; set; }

    internal DmtxBestLine LeftLine { get; set; }

    internal int BottomKnown { get; set; }

    internal int BottomAngle { get; set; }

    internal DmtxPixelLoc BottomLoc { get; set; }

    internal DmtxBestLine BottomLine { get; set; }

    internal int TopKnown { get; set; }

    internal int TopAngle { get; set; }

    internal DmtxPixelLoc TopLoc { get; set; }

    internal int RightKnown { get; set; }

    internal int RightAngle { get; set; }

    internal DmtxPixelLoc RightLoc { get; set; }

    internal int OnColor { get; set; }

    internal int OffColor { get; set; }

    internal DmtxSymbolSize SizeIdx { get; set; }

    internal int SymbolRows { get; set; }

    internal int SymbolCols { get; set; }

    internal int MappingRows { get; set; }

    internal int MappingCols { get; set; }

    internal DmtxMatrix3 Raw2Fit { get; set; }

    internal DmtxMatrix3 Fit2Raw { get; set; }

    internal DmtxRegion()
    {
    }

    internal DmtxRegion(DmtxRegion src)
    {
        BottomAngle = src.BottomAngle;
        BottomKnown = src.BottomKnown;
        BottomLine = src.BottomLine;
        BottomLoc = src.BottomLoc;
        BoundMax = src.BoundMax;
        BoundMin = src.BoundMin;
        FinalNeg = src.FinalNeg;
        FinalPos = src.FinalPos;
        Fit2Raw = new DmtxMatrix3(src.Fit2Raw);
        FlowBegin = src.FlowBegin;
        JumpToNeg = src.JumpToNeg;
        JumpToPos = src.JumpToPos;
        LeftAngle = src.LeftAngle;
        LeftKnown = src.LeftKnown;
        LeftLine = src.LeftLine;
        LeftLoc = src.LeftLoc;
        LocR = src.LocR;
        LocT = src.LocT;
        MappingCols = src.MappingCols;
        MappingRows = src.MappingRows;
        OffColor = src.OffColor;
        OnColor = src.OnColor;
        Polarity = src.Polarity;
        Raw2Fit = new DmtxMatrix3(src.Raw2Fit);
        RightAngle = src.RightAngle;
        RightKnown = src.RightKnown;
        RightLoc = src.RightLoc;
        SizeIdx = src.SizeIdx;
        StepR = src.StepR;
        StepsTotal = src.StepsTotal;
        StepT = src.StepT;
        SymbolCols = src.SymbolCols;
        SymbolRows = src.SymbolRows;
        TopAngle = src.TopAngle;
        TopKnown = src.TopKnown;
        TopLoc = src.TopLoc;
    }
}  