 

using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;

namespace DataMatrixGenerator.NetCore;

internal class DmtxDecode
{
    private int _edgeMin;

    private int _edgeMax;

    private int _scanGap;

    private double _squareDevn;

    private DmtxSymbolSize _sizeIdxExpected;

    private int _edgeThresh;

    private int _xMin;

    private int _yMin;

    private int _xMax;

    private int _yMax;

    private int _scale;

    private byte[] _cache;

    private DmtxImage _image;

    private DmtxScanGrid _grid;

    internal int EdgeMin
    {
        get
        {
            return _edgeMin;
        }
        set
        {
            _edgeMin = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int EdgeMax
    {
        get
        {
            return _edgeMax;
        }
        set
        {
            _edgeMax = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int ScanGap
    {
        get
        {
            return _scanGap;
        }
        set
        {
            _scanGap = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int SquareDevn
    {
        get
        {
            return (int)(Math.Acos(_squareDevn) * 180.0 / Math.PI);
        }
        set
        {
            _squareDevn = Math.Cos((double)value * (Math.PI / 180.0));
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal DmtxSymbolSize SizeIdxExpected
    {
        get
        {
            return _sizeIdxExpected;
        }
        set
        {
            _sizeIdxExpected = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int EdgeThresh
    {
        get
        {
            return _edgeThresh;
        }
        set
        {
            _edgeThresh = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int XMin
    {
        get
        {
            return _xMin;
        }
        set
        {
            _xMin = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int XMax
    {
        get
        {
            return _xMax;
        }
        set
        {
            _xMax = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int YMin
    {
        get
        {
            return _yMin;
        }
        set
        {
            _yMin = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int YMax
    {
        get
        {
            return _yMax;
        }
        set
        {
            _yMax = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal int Scale
    {
        get
        {
            return _scale;
        }
        set
        {
            _scale = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal byte[] Cache
    {
        get
        {
            return _cache;
        }
        set
        {
            _cache = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal DmtxImage Image
    {
        get
        {
            return _image;
        }
        set
        {
            _image = value;
            ValidateSettingsAndInitScanGrid();
        }
    }

    internal DmtxScanGrid Grid
    {
        get
        {
            return _grid;
        }
        set
        {
            _grid = value;
        }
    }

    internal int Height => _image.Height / _scale;

    internal int Width => _image.Width / _scale;

    internal DmtxDecode(DmtxImage img, int scale)
    {
        int num = img.Width / scale;
        int num2 = img.Height / scale;
        _edgeMin = DmtxConstants.DmtxUndefined;
        _edgeMax = DmtxConstants.DmtxUndefined;
        _scanGap = 1;
        _squareDevn = Math.Cos(Math.PI * 5.0 / 18.0);
        _sizeIdxExpected = DmtxSymbolSize.DmtxSymbolShapeAuto;
        _edgeThresh = 10;
        _xMin = 0;
        _xMax = num - 1;
        _yMin = 0;
        _yMax = num2 - 1;
        _scale = scale;
        _cache = new byte[num * num2];
        _image = img;
        ValidateSettingsAndInitScanGrid();
    }

    private void ValidateSettingsAndInitScanGrid()
    {
        if (_squareDevn <= 0.0 || _squareDevn >= 1.0)
        {
            throw new ArgumentException("Invalid decode settings!");
        }

        if (_scanGap < 1)
        {
            throw new ArgumentException("Invalid decode settings!");
        }

        if (_edgeThresh < 1 || _edgeThresh > 100)
        {
            throw new ArgumentException("Invalid decode settings!");
        }

        _grid = new DmtxScanGrid(this);
    }

    internal int GetCacheIndex(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            throw new ArgumentException("Error: x and/or y outside cache size");
        }

        return y * Width + x;
    }

    private bool GetPixelValue(int x, int y, int channel, ref int value)
    {
        int x2 = x * _scale;
        int y2 = y * _scale;
        return _image.GetPixelValue(x2, y2, channel, ref value);
    }

    internal void CacheFillQuad(DmtxPixelLoc p0, DmtxPixelLoc p1, DmtxPixelLoc p2, DmtxPixelLoc p3)
    {
        DmtxBresLine[] array = new DmtxBresLine[4];
        DmtxPixelLoc dmtxPixelLoc = default(DmtxPixelLoc);
        dmtxPixelLoc.X = 0;
        dmtxPixelLoc.Y = 0;
        DmtxPixelLoc locInside = dmtxPixelLoc;
        array[0] = new DmtxBresLine(p0, p1, locInside);
        array[1] = new DmtxBresLine(p1, p2, locInside);
        array[2] = new DmtxBresLine(p2, p3, locInside);
        array[3] = new DmtxBresLine(p3, p0, locInside);
        int yMax = _yMax;
        int x = 0;
        yMax = DmtxCommon.Min(yMax, p0.Y);
        x = DmtxCommon.Max(x, p0.Y);
        yMax = DmtxCommon.Min(yMax, p1.Y);
        x = DmtxCommon.Max(x, p1.Y);
        yMax = DmtxCommon.Min(yMax, p2.Y);
        x = DmtxCommon.Max(x, p2.Y);
        yMax = DmtxCommon.Min(yMax, p3.Y);
        x = DmtxCommon.Max(x, p3.Y);
        int num = x - yMax + 1;
        int[] array2 = new int[num];
        int[] array3 = new int[num];
        for (int i = 0; i < num; i++)
        {
            array2[i] = _xMax;
        }

        for (int i = 0; i < 4; i++)
        {
            while (array[i].Loc.X != array[i].Loc1.X || array[i].Loc.Y != array[i].Loc1.Y)
            {
                int num2 = array[i].Loc.Y - yMax;
                array2[num2] = DmtxCommon.Min(array2[num2], array[i].Loc.X);
                array3[num2] = DmtxCommon.Max(array3[num2], array[i].Loc.X);
                array[i].Step(1, 0);
            }
        }

        for (int j = yMax; j < x && j < _yMax; j++)
        {
            int num2 = j - yMax;
            for (int k = array2[num2]; k < array3[num2] && k < _xMax; k++)
            {
                if (k >= 0 && j >= 0)
                {
                    try
                    {
                        int cacheIndex = GetCacheIndex(k, j);
                        _cache[cacheIndex] |= 128;
                    }
                    catch
                    {
                    }
                }
            }
        }
    }

    internal DmtxMessage MosaicRegion(DmtxRegion reg, int fix)
    {
        int plane = reg.FlowBegin.Plane;
        reg.FlowBegin.Plane = 0;
        DmtxMessage dmtxMessage = MatrixRegion(reg, fix);
        reg.FlowBegin.Plane = 1;
        DmtxMessage dmtxMessage2 = MatrixRegion(reg, fix);
        reg.FlowBegin.Plane = 2;
        DmtxMessage dmtxMessage3 = MatrixRegion(reg, fix);
        reg.FlowBegin.Plane = plane;
        DmtxMessage dmtxMessage4 = new DmtxMessage(reg.SizeIdx, DmtxFormat.Mosaic);
        List<byte> list = new List<byte>();
        for (int i = 0; i < dmtxMessage3.OutputSize && dmtxMessage3.Output[i] != 0; i++)
        {
            list.Add(dmtxMessage3.Output[i]);
        }

        for (int j = 0; j < dmtxMessage2.OutputSize && dmtxMessage2.Output[j] != 0; j++)
        {
            list.Add(dmtxMessage2.Output[j]);
        }

        for (int k = 0; k < dmtxMessage.OutputSize && dmtxMessage.Output[k] != 0; k++)
        {
            list.Add(dmtxMessage.Output[k]);
        }

        list.Add(0);
        dmtxMessage4.Output = list.ToArray();
        return dmtxMessage4;
    }

    internal DmtxMessage MatrixRegion(DmtxRegion reg, int fix)
    {
        DmtxMessage dmtxMessage = new DmtxMessage(reg.SizeIdx, DmtxFormat.Matrix);
        DmtxVector2 dmtxVector = new DmtxVector2();
        DmtxVector2 dmtxVector2 = new DmtxVector2();
        DmtxVector2 dmtxVector3 = new DmtxVector2();
        DmtxVector2 dmtxVector4 = new DmtxVector2();
        DmtxPixelLoc p = default(DmtxPixelLoc);
        DmtxPixelLoc p2 = default(DmtxPixelLoc);
        DmtxPixelLoc p3 = default(DmtxPixelLoc);
        DmtxPixelLoc p4 = default(DmtxPixelLoc);
        if (!PopulateArrayFromMatrix(reg, dmtxMessage))
        {
            throw new Exception("Populating Array from matrix failed!");
        }

        ModulePlacementEcc200(dmtxMessage.Array, dmtxMessage.Code, reg.SizeIdx, DmtxConstants.DmtxModuleOnRed | DmtxConstants.DmtxModuleOnGreen | DmtxConstants.DmtxModuleOnBlue);
        if (!DmtxCommon.DecodeCheckErrors(dmtxMessage.Code, 0, reg.SizeIdx, fix))
        {
            return null;
        }

        DmtxVector2 dmtxVector5 = dmtxVector;
        DmtxVector2 dmtxVector6 = dmtxVector3;
        DmtxVector2 dmtxVector7 = dmtxVector;
        double num2 = (dmtxVector2.Y = -0.1);
        double num4 = (dmtxVector7.Y = num2);
        double x = (dmtxVector6.X = num4);
        dmtxVector5.X = x;
        DmtxVector2 dmtxVector8 = dmtxVector2;
        DmtxVector2 dmtxVector9 = dmtxVector4;
        DmtxVector2 dmtxVector10 = dmtxVector3;
        num2 = (dmtxVector4.Y = 1.1);
        num4 = (dmtxVector10.Y = num2);
        x = (dmtxVector9.X = num4);
        dmtxVector8.X = x;
        dmtxVector *= reg.Fit2Raw;
        dmtxVector2 *= reg.Fit2Raw;
        dmtxVector3 *= reg.Fit2Raw;
        dmtxVector4 *= reg.Fit2Raw;
        p.X = (int)(0.5 + dmtxVector.X);
        p.Y = (int)(0.5 + dmtxVector.Y);
        p3.X = (int)(0.5 + dmtxVector3.X);
        p3.Y = (int)(0.5 + dmtxVector3.Y);
        p2.X = (int)(0.5 + dmtxVector2.X);
        p2.Y = (int)(0.5 + dmtxVector2.Y);
        p4.X = (int)(0.5 + dmtxVector4.X);
        p4.Y = (int)(0.5 + dmtxVector4.Y);
        CacheFillQuad(p, p2, p4, p3);
        dmtxMessage.DecodeDataStream(reg.SizeIdx, null);
        return dmtxMessage;
    }

    private bool PopulateArrayFromMatrix(DmtxRegion reg, DmtxMessage msg)
    {
        int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribHorizDataRegions, reg.SizeIdx);
        int symbolAttribute2 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribVertDataRegions, reg.SizeIdx);
        int symbolAttribute3 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribDataRegionCols, reg.SizeIdx);
        int symbolAttribute4 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribDataRegionRows, reg.SizeIdx);
        int num = 2 * (symbolAttribute4 + symbolAttribute3 + 2);
        if (num <= 0)
        {
            throw new ArgumentException("PopulateArrayFromMatrix error: Weight Factor must be greater 0");
        }

        for (int i = 0; i < symbolAttribute2; i++)
        {
            int yOrigin = i * (symbolAttribute4 + 2) + 1;
            for (int j = 0; j < symbolAttribute; j++)
            {
                int[,] array = new int[24, 24];
                int xOrigin = j * (symbolAttribute3 + 2) + 1;
                for (int k = 0; k < 24; k++)
                {
                    for (int l = 0; l < 24; l++)
                    {
                        array[k, l] = 0;
                    }
                }

                TallyModuleJumps(reg, array, xOrigin, yOrigin, symbolAttribute3, symbolAttribute4, DmtxDirection.DmtxDirUp);
                TallyModuleJumps(reg, array, xOrigin, yOrigin, symbolAttribute3, symbolAttribute4, DmtxDirection.DmtxDirLeft);
                TallyModuleJumps(reg, array, xOrigin, yOrigin, symbolAttribute3, symbolAttribute4, DmtxDirection.DmtxDirDown);
                TallyModuleJumps(reg, array, xOrigin, yOrigin, symbolAttribute3, symbolAttribute4, DmtxDirection.DmtxDirRight);
                for (int m = 0; m < symbolAttribute4; m++)
                {
                    for (int n = 0; n < symbolAttribute3; n++)
                    {
                        int num2 = i * symbolAttribute4 + m;
                        num2 = symbolAttribute2 * symbolAttribute4 - num2 - 1;
                        int num3 = j * symbolAttribute3 + n;
                        int num4 = num2 * symbolAttribute * symbolAttribute3 + num3;
                        if ((double)array[m, n] / (double)num >= 0.5)
                        {
                            msg.Array[num4] = (byte)DmtxConstants.DmtxModuleOnRGB;
                        }
                        else
                        {
                            msg.Array[num4] = (byte)DmtxConstants.DmtxModuleOff;
                        }

                        msg.Array[num4] |= (byte)DmtxConstants.DmtxModuleAssigned;
                    }
                }
            }
        }

        return true;
    }

    private void TallyModuleJumps(DmtxRegion reg, int[,] tally, int xOrigin, int yOrigin, int mapWidth, int mapHeight, DmtxDirection dir)
    {
        if (dir != DmtxDirection.DmtxDirUp && dir != DmtxDirection.DmtxDirLeft && dir != DmtxDirection.DmtxDirDown && dir != DmtxDirection.DmtxDirRight)
        {
            throw new ArgumentException("Only orthogonal directions are allowed in tally module jumps!");
        }

        int num = ((dir == DmtxDirection.DmtxDirUp || dir == DmtxDirection.DmtxDirRight) ? 1 : (-1));
        bool flag = false;
        int num2;
        int num3;
        int num4;
        int num5;
        int num6;
        if ((dir & DmtxDirection.DmtxDirHorizontal) != 0)
        {
            flag = true;
            num2 = mapWidth;
            num3 = yOrigin;
            num4 = yOrigin + mapHeight;
            num5 = ((num == 1) ? (xOrigin - 1) : (xOrigin + mapWidth));
            num6 = ((num == 1) ? (xOrigin + mapWidth) : (xOrigin - 1));
        }
        else
        {
            num2 = mapHeight;
            num3 = xOrigin;
            num4 = xOrigin + mapWidth;
            num5 = ((num == 1) ? (yOrigin - 1) : (yOrigin + mapHeight));
            num6 = ((num == 1) ? (yOrigin + mapHeight) : (yOrigin - 1));
        }

        bool flag2 = reg.OffColor > reg.OnColor;
        int num7 = Math.Abs((int)(0.4 * (double)(reg.OffColor - reg.OnColor) + 0.5));
        if (num7 < 0)
        {
            throw new Exception("Negative jump threshold is not allowed in tally module jumps");
        }

        for (int i = num3; i < num4; i++)
        {
            int num8 = num5;
            int num9 = (flag ? ReadModuleColor(reg, i, num8, reg.SizeIdx, reg.FlowBegin.Plane) : ReadModuleColor(reg, num8, i, reg.SizeIdx, reg.FlowBegin.Plane));
            int num10 = (flag2 ? (reg.OffColor - num9) : (num9 - reg.OffColor));
            int num11 = ((num == 1 || (i & 1) == 0) ? DmtxConstants.DmtxModuleOnRGB : DmtxConstants.DmtxModuleOff);
            int num12 = num2;
            while ((num8 += num) != num6)
            {
                int num13 = num10;
                int num14 = num11;
                num9 = (flag ? ReadModuleColor(reg, i, num8, reg.SizeIdx, reg.FlowBegin.Plane) : ReadModuleColor(reg, num8, i, reg.SizeIdx, reg.FlowBegin.Plane));
                num10 = (flag2 ? (reg.OffColor - num9) : (num9 - reg.OffColor));
                if (num14 == DmtxConstants.DmtxModuleOnRGB)
                {
                    num11 = ((num10 < num13 - num7) ? DmtxConstants.DmtxModuleOff : DmtxConstants.DmtxModuleOnRGB);
                }
                else if (num14 == DmtxConstants.DmtxModuleOff)
                {
                    num11 = ((num10 > num13 + num7) ? DmtxConstants.DmtxModuleOnRGB : DmtxConstants.DmtxModuleOff);
                }

                int num15;
                int num16;
                if (flag)
                {
                    num15 = i - yOrigin;
                    num16 = num8 - xOrigin;
                }
                else
                {
                    num15 = num8 - yOrigin;
                    num16 = i - xOrigin;
                }

                if (num15 >= 24 || num16 >= 24)
                {
                    throw new Exception("Tally module mump failed, index out of range!");
                }

                if (num11 == DmtxConstants.DmtxModuleOnRGB)
                {
                    tally[num15, num16] += 2 * num12;
                }

                num12--;
            }

            if (num12 != 0)
            {
                throw new Exception("Tally module jump failed, weight <> 0!");
            }
        }
    }

    private int ReadModuleColor(DmtxRegion reg, int symbolRow, int symbolCol, DmtxSymbolSize sizeIdx, int colorPlane)
    {
        double[] array = new double[5] { 0.5, 0.4, 0.5, 0.6, 0.5 };
        double[] array2 = new double[5] { 0.5, 0.5, 0.4, 0.5, 0.6 };
        DmtxVector2 dmtxVector = new DmtxVector2();
        int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolRows, sizeIdx);
        int symbolAttribute2 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolCols, sizeIdx);
        int num;
        int value = (num = 0);
        for (int i = 0; i < 5; i++)
        {
            dmtxVector.X = 1.0 / (double)symbolAttribute2 * ((double)symbolCol + array[i]);
            dmtxVector.Y = 1.0 / (double)symbolAttribute * ((double)symbolRow + array2[i]);
            dmtxVector *= reg.Fit2Raw;
            GetPixelValue((int)(dmtxVector.X + 0.5), (int)(dmtxVector.Y + 0.5), colorPlane, ref value);
            num += value;
        }

        return num / 5;
    }

    internal static int ModulePlacementEcc200(byte[] modules, byte[] codewords, DmtxSymbolSize sizeIdx, int moduleOnColor)
    {
        if ((moduleOnColor & (DmtxConstants.DmtxModuleOnRed | DmtxConstants.DmtxModuleOnGreen | DmtxConstants.DmtxModuleOnBlue)) == 0)
        {
            throw new Exception("Error with module placement ECC 200");
        }

        int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixRows, sizeIdx);
        int symbolAttribute2 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixCols, sizeIdx);
        int result = 0;
        int num = 4;
        int num2 = 0;
        do
        {
            if (num == symbolAttribute && num2 == 0)
            {
                PatternShapeSpecial1(modules, symbolAttribute, symbolAttribute2, codewords, result++, moduleOnColor);
            }
            else if (num == symbolAttribute - 2 && num2 == 0 && symbolAttribute2 % 4 != 0)
            {
                PatternShapeSpecial2(modules, symbolAttribute, symbolAttribute2, codewords, result++, moduleOnColor);
            }
            else if (num == symbolAttribute - 2 && num2 == 0 && symbolAttribute2 % 8 == 4)
            {
                PatternShapeSpecial3(modules, symbolAttribute, symbolAttribute2, codewords, result++, moduleOnColor);
            }
            else if (num == symbolAttribute + 4 && num2 == 2 && symbolAttribute2 % 8 == 0)
            {
                PatternShapeSpecial4(modules, symbolAttribute, symbolAttribute2, codewords, result++, moduleOnColor);
            }

            do
            {
                if (num < symbolAttribute && num2 >= 0 && (modules[num * symbolAttribute2 + num2] & DmtxConstants.DmtxModuleVisited) == 0)
                {
                    PatternShapeStandard(modules, symbolAttribute, symbolAttribute2, num, num2, codewords, result++, moduleOnColor);
                }

                num -= 2;
                num2 += 2;
            }
            while (num >= 0 && num2 < symbolAttribute2);
            num++;
            num2 += 3;
            do
            {
                if (num >= 0 && num2 < symbolAttribute2 && (modules[num * symbolAttribute2 + num2] & DmtxConstants.DmtxModuleVisited) == 0)
                {
                    PatternShapeStandard(modules, symbolAttribute, symbolAttribute2, num, num2, codewords, result++, moduleOnColor);
                }

                num += 2;
                num2 -= 2;
            }
            while (num < symbolAttribute && num2 >= 0);
            num += 3;
            num2++;
        }
        while (num < symbolAttribute || num2 < symbolAttribute2);
        if ((modules[symbolAttribute * symbolAttribute2 - 1] & DmtxConstants.DmtxModuleVisited) == 0)
        {
            modules[symbolAttribute * symbolAttribute2 - 1] |= (byte)moduleOnColor;
            modules[symbolAttribute * symbolAttribute2 - symbolAttribute2 - 2] |= (byte)moduleOnColor;
        }

        return result;
    }

    internal static void PatternShapeStandard(byte[] modules, int mappingRows, int mappingCols, int row, int col, byte[] codeword, int codeWordIndex, int moduleOnColor)
    {
        PlaceModule(modules, mappingRows, mappingCols, row - 2, col - 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit1, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, row - 2, col - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit2, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, row - 1, col - 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit3, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, row - 1, col - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit4, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, row - 1, col, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit5, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, row, col - 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit6, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, row, col - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit7, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, row, col, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit8, moduleOnColor);
    }

    internal static void PatternShapeSpecial1(byte[] modules, int mappingRows, int mappingCols, byte[] codeword, int codeWordIndex, int moduleOnColor)
    {
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 1, 0, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit1, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 1, 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit2, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 1, 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit3, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit4, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit5, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 1, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit6, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 2, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit7, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 3, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit8, moduleOnColor);
    }

    internal static void PatternShapeSpecial2(byte[] modules, int mappingRows, int mappingCols, byte[] codeword, int codeWordIndex, int moduleOnColor)
    {
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 3, 0, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit1, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 2, 0, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit2, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 1, 0, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit3, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 4, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit4, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 3, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit5, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit6, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit7, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 1, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit8, moduleOnColor);
    }

    internal static void PatternShapeSpecial3(byte[] modules, int mappingRows, int mappingCols, byte[] codeword, int codeWordIndex, int moduleOnColor)
    {
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 3, 0, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit1, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 2, 0, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit2, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 1, 0, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit3, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit4, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit5, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 1, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit6, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 2, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit7, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 3, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit8, moduleOnColor);
    }

    internal static void PatternShapeSpecial4(byte[] modules, int mappingRows, int mappingCols, byte[] codeword, int codeWordIndex, int moduleOnColor)
    {
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 1, 0, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit1, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, mappingRows - 1, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit2, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 3, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit3, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit4, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 0, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit5, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 1, mappingCols - 3, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit6, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 1, mappingCols - 2, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit7, moduleOnColor);
        PlaceModule(modules, mappingRows, mappingCols, 1, mappingCols - 1, codeword, codeWordIndex, DmtxMaskBit.DmtxMaskBit8, moduleOnColor);
    }

    internal static void PlaceModule(byte[] modules, int mappingRows, int mappingCols, int row, int col, byte[] codeword, int codeWordIndex, DmtxMaskBit mask, int moduleOnColor)
    {
        if (row < 0)
        {
            row += mappingRows;
            col += 4 - (mappingRows + 4) % 8;
        }

        if (col < 0)
        {
            col += mappingCols;
            row += 4 - (mappingCols + 4) % 8;
        }

        if ((modules[row * mappingCols + col] & DmtxConstants.DmtxModuleAssigned) != 0)
        {
            if ((modules[row * mappingCols + col] & moduleOnColor) != 0)
            {
                codeword[codeWordIndex] |= (byte)mask;
            }
            else
            {
                codeword[codeWordIndex] &= (byte)((DmtxMaskBit)255 ^ mask);
            }
        }
        else
        {
            if ((codeword[codeWordIndex] & (byte)mask) != 0)
            {
                modules[row * mappingCols + col] |= (byte)moduleOnColor;
            }

            modules[row * mappingCols + col] |= (byte)DmtxConstants.DmtxModuleAssigned;
        }

        modules[row * mappingCols + col] |= (byte)DmtxConstants.DmtxModuleVisited;
    }

    internal DmtxRegion RegionFindNext(TimeSpan timeout)
    {
        DmtxPixelLoc loc = default(DmtxPixelLoc);
        DateTime now = DateTime.Now;
        while (_grid.PopGridLocation(ref loc) != DmtxRange.DmtxRangeEnd)
        {
            DmtxRegion dmtxRegion = RegionScanPixel(loc.X, loc.Y);
            if (dmtxRegion != null)
            {
                return dmtxRegion;
            }

            if (DateTime.Now - now > timeout)
            {
                break;
            }
        }

        return null;
    }

    private DmtxRegion RegionScanPixel(int x, int y)
    {
        DmtxRegion dmtxRegion = new DmtxRegion();
        DmtxPixelLoc dmtxPixelLoc = default(DmtxPixelLoc);
        dmtxPixelLoc.X = x;
        dmtxPixelLoc.Y = y;
        DmtxPixelLoc loc = dmtxPixelLoc;
        int num = DecodeGetCache(loc.X, loc.Y);
        if (num == -1)
        {
            return null;
        }

        if (_cache[num] != 0)
        {
            return null;
        }

        DmtxPointFlow dmtxPointFlow = MatrixRegionSeekEdge(loc);
        if (dmtxPointFlow.Mag < (int)((double)_edgeThresh * 7.65 + 0.5))
        {
            return null;
        }

        if (!MatrixRegionOrientation(dmtxRegion, dmtxPointFlow))
        {
            return null;
        }

        if (!RegionUpdateXfrms(dmtxRegion))
        {
            return null;
        }

        if (!MatrixRegionAlignCalibEdge(dmtxRegion, DmtxEdge.DmtxEdgeTop))
        {
            return null;
        }

        if (!RegionUpdateXfrms(dmtxRegion))
        {
            return null;
        }

        if (!MatrixRegionAlignCalibEdge(dmtxRegion, DmtxEdge.DmtxEdgeRight))
        {
            return null;
        }

        if (!RegionUpdateXfrms(dmtxRegion))
        {
            return null;
        }

        if (!MatrixRegionFindSize(dmtxRegion))
        {
            return null;
        }

        return new DmtxRegion(dmtxRegion);
    }

    private int DecodeGetCache(int x, int y)
    {
        int width = Width;
        int height = Height;
        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            return DmtxConstants.DmtxUndefined;
        }

        return y * width + x;
    }

    private DmtxPointFlow MatrixRegionSeekEdge(DmtxPixelLoc loc)
    {
        DmtxPointFlow[] array = new DmtxPointFlow[3];
        int channelCount = _image.ChannelCount;
        int num = 0;
        for (int i = 0; i < channelCount; i++)
        {
            array[i] = GetPointFlow(i, loc, DmtxConstants.DmtxNeighborNone);
            if (i > 0 && array[i].Mag > array[num].Mag)
            {
                num = i;
            }
        }

        if (array[num].Mag < 10)
        {
            return DmtxConstants.DmtxBlankEdge;
        }

        DmtxPointFlow dmtxPointFlow = array[num];
        DmtxPointFlow dmtxPointFlow2 = FindStrongestNeighbor(dmtxPointFlow, 1);
        DmtxPointFlow dmtxPointFlow3 = FindStrongestNeighbor(dmtxPointFlow, -1);
        if (dmtxPointFlow2.Mag != 0 && dmtxPointFlow3.Mag != 0)
        {
            DmtxPointFlow dmtxPointFlow4 = FindStrongestNeighbor(dmtxPointFlow2, -1);
            DmtxPointFlow dmtxPointFlow5 = FindStrongestNeighbor(dmtxPointFlow3, 1);
            if (dmtxPointFlow2.Arrive == (dmtxPointFlow4.Arrive + 4) % 8 && dmtxPointFlow3.Arrive == (dmtxPointFlow5.Arrive + 4) % 8)
            {
                dmtxPointFlow.Arrive = DmtxConstants.DmtxNeighborNone;
                return dmtxPointFlow;
            }
        }

        return DmtxConstants.DmtxBlankEdge;
    }

    private DmtxPointFlow FindStrongestNeighbor(DmtxPointFlow center, int sign)
    {
        DmtxPixelLoc loc = default(DmtxPixelLoc);
        DmtxPointFlow[] array = new DmtxPointFlow[8];
        int num = ((sign < 0) ? center.Depart : ((center.Depart + 4) % 8));
        int num2 = 0;
        int num3 = DmtxConstants.DmtxUndefined;
        for (int i = 0; i < 8; i++)
        {
            loc.X = center.Loc.X + DmtxConstants.DmtxPatternX[i];
            loc.Y = center.Loc.Y + DmtxConstants.DmtxPatternY[i];
            int num4 = DecodeGetCache(loc.X, loc.Y);
            if (num4 == DmtxConstants.DmtxUndefined)
            {
                continue;
            }

            if ((_cache[num4] & 0x80u) != 0)
            {
                if (++num2 > 2)
                {
                    return DmtxConstants.DmtxBlankEdge;
                }

                continue;
            }

            int num5 = Math.Abs(num - i);
            if (num5 > 4)
            {
                num5 = 8 - num5;
            }

            if (num5 <= 1)
            {
                array[i] = GetPointFlow(center.Plane, loc, i);
                if (num3 == DmtxConstants.DmtxUndefined || array[i].Mag > array[num3].Mag || (array[i].Mag == array[num3].Mag && ((uint)i & (true ? 1u : 0u)) != 0))
                {
                    num3 = i;
                }
            }
        }

        if (num3 != DmtxConstants.DmtxUndefined)
        {
            return array[num3];
        }

        return DmtxConstants.DmtxBlankEdge;
    }

    private DmtxPointFlow GetPointFlow(int colorPlane, DmtxPixelLoc loc, int arrive)
    {
        int[] array = new int[8] { 0, 1, 2, 1, 0, -1, -2, -1 };
        int[] array2 = new int[4];
        int[] array3 = new int[8];
        DmtxPointFlow dmtxPointFlow = new DmtxPointFlow();
        for (int i = 0; i < 8; i++)
        {
            int x = loc.X + DmtxConstants.DmtxPatternX[i];
            int y = loc.Y + DmtxConstants.DmtxPatternY[i];
            if (!GetPixelValue(x, y, colorPlane, ref array3[i]))
            {
                return DmtxConstants.DmtxBlankEdge;
            }
        }

        int num = 0;
        for (int j = 0; j < 4; j++)
        {
            for (int i = 0; i < 8; i++)
            {
                int num2 = (i - j + 8) % 8;
                if (array[num2] != 0)
                {
                    int num3 = array3[i];
                    switch (array[num2])
                    {
                        case 2:
                            array2[j] += 2 * num3;
                            break;
                        case 1:
                            array2[j] += num3;
                            break;
                        case -2:
                            array2[j] -= 2 * num3;
                            break;
                        case -1:
                            array2[j] -= num3;
                            break;
                    }
                }
            }

            if (j != 0 && Math.Abs(array2[j]) > Math.Abs(array2[num]))
            {
                num = j;
            }
        }

        dmtxPointFlow.Plane = colorPlane;
        dmtxPointFlow.Arrive = arrive;
        dmtxPointFlow.Depart = ((array2[num] > 0) ? (num + 4) : num);
        dmtxPointFlow.Mag = Math.Abs(array2[num]);
        dmtxPointFlow.Loc = loc;
        return dmtxPointFlow;
    }

    private bool MatrixRegionFindSize(DmtxRegion reg)
    {
        DmtxSymbolSize dmtxSymbolSize = DmtxSymbolSize.DmtxSymbolShapeAuto;
        int num = 0;
        int offColor;
        int onColor = (offColor = 0);
        DmtxSymbolSize dmtxSymbolSize2;
        DmtxSymbolSize dmtxSymbolSize3;
        if (_sizeIdxExpected == DmtxSymbolSize.DmtxSymbolShapeAuto)
        {
            dmtxSymbolSize2 = DmtxSymbolSize.DmtxSymbol10x10;
            dmtxSymbolSize3 = (DmtxSymbolSize)(DmtxConstants.DmtxSymbolSquareCount + DmtxConstants.DmtxSymbolRectCount);
        }
        else if (_sizeIdxExpected == DmtxSymbolSize.DmtxSymbolSquareAuto)
        {
            dmtxSymbolSize2 = DmtxSymbolSize.DmtxSymbol10x10;
            dmtxSymbolSize3 = (DmtxSymbolSize)DmtxConstants.DmtxSymbolSquareCount;
        }
        else if (_sizeIdxExpected == DmtxSymbolSize.DmtxSymbolRectAuto)
        {
            dmtxSymbolSize2 = (DmtxSymbolSize)DmtxConstants.DmtxSymbolSquareCount;
            dmtxSymbolSize3 = (DmtxSymbolSize)(DmtxConstants.DmtxSymbolSquareCount + DmtxConstants.DmtxSymbolRectCount);
        }
        else
        {
            dmtxSymbolSize2 = _sizeIdxExpected;
            dmtxSymbolSize3 = _sizeIdxExpected + 1;
        }

        for (DmtxSymbolSize dmtxSymbolSize4 = dmtxSymbolSize2; dmtxSymbolSize4 < dmtxSymbolSize3; dmtxSymbolSize4++)
        {
            int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolRows, dmtxSymbolSize4);
            int symbolAttribute2 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolCols, dmtxSymbolSize4);
            int num2;
            int num3 = (num2 = 0);
            int symbolRow = symbolAttribute - 1;
            int i;
            for (i = 0; i < symbolAttribute2; i++)
            {
                int num4 = ReadModuleColor(reg, symbolRow, i, dmtxSymbolSize4, reg.FlowBegin.Plane);
                if (((uint)i & (true ? 1u : 0u)) != 0)
                {
                    num2 += num4;
                }
                else
                {
                    num3 += num4;
                }
            }

            i = symbolAttribute2 - 1;
            for (symbolRow = 0; symbolRow < symbolAttribute; symbolRow++)
            {
                int num4 = ReadModuleColor(reg, symbolRow, i, dmtxSymbolSize4, reg.FlowBegin.Plane);
                if (((uint)symbolRow & (true ? 1u : 0u)) != 0)
                {
                    num2 += num4;
                }
                else
                {
                    num3 += num4;
                }
            }

            num3 = num3 * 2 / (symbolAttribute + symbolAttribute2);
            num2 = num2 * 2 / (symbolAttribute + symbolAttribute2);
            int num5 = Math.Abs(num3 - num2);
            if (num5 >= 20 && num5 > num)
            {
                num = num5;
                dmtxSymbolSize = dmtxSymbolSize4;
                onColor = num3;
                offColor = num2;
            }
        }

        if (dmtxSymbolSize == DmtxSymbolSize.DmtxSymbolShapeAuto || num < 20)
        {
            return false;
        }

        reg.SizeIdx = dmtxSymbolSize;
        reg.OnColor = onColor;
        reg.OffColor = offColor;
        reg.SymbolRows = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolRows, reg.SizeIdx);
        reg.SymbolCols = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolCols, reg.SizeIdx);
        reg.MappingRows = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixRows, reg.SizeIdx);
        reg.MappingCols = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixCols, reg.SizeIdx);
        int num6 = CountJumpTally(reg, 0, reg.SymbolRows - 1, DmtxDirection.DmtxDirRight);
        int num7 = Math.Abs(1 + num6 - reg.SymbolCols);
        if (num6 < 0 || num7 > 2)
        {
            return false;
        }

        num6 = CountJumpTally(reg, reg.SymbolCols - 1, 0, DmtxDirection.DmtxDirUp);
        num7 = Math.Abs(1 + num6 - reg.SymbolRows);
        if (num6 < 0 || num7 > 2)
        {
            return false;
        }

        num7 = CountJumpTally(reg, 0, 0, DmtxDirection.DmtxDirRight);
        if (num6 < 0 || num7 > 2)
        {
            return false;
        }

        num7 = CountJumpTally(reg, 0, 0, DmtxDirection.DmtxDirUp);
        if (num7 < 0 || num7 > 2)
        {
            return false;
        }

        num7 = CountJumpTally(reg, 0, -1, DmtxDirection.DmtxDirRight);
        if (num7 < 0 || num7 > 2)
        {
            return false;
        }

        num7 = CountJumpTally(reg, -1, 0, DmtxDirection.DmtxDirUp);
        if (num7 < 0 || num7 > 2)
        {
            return false;
        }

        num7 = CountJumpTally(reg, 0, reg.SymbolRows, DmtxDirection.DmtxDirRight);
        if (num7 < 0 || num7 > 2)
        {
            return false;
        }

        num7 = CountJumpTally(reg, reg.SymbolCols, 0, DmtxDirection.DmtxDirUp);
        if (num7 < 0 || num7 > 2)
        {
            return false;
        }

        return true;
    }

    private int CountJumpTally(DmtxRegion reg, int xStart, int yStart, DmtxDirection dir)
    {
        int num = 0;
        int num2 = 0;
        int num3 = DmtxConstants.DmtxModuleOn;
        int num4 = 0;
        if (xStart != 0 && yStart != 0)
        {
            throw new Exception("CountJumpTally failed, xStart or yStart must be zero!");
        }

        if (dir == DmtxDirection.DmtxDirRight)
        {
            num = 1;
        }
        else
        {
            num2 = 1;
        }

        if (xStart == -1 || xStart == reg.SymbolCols || yStart == -1 || yStart == reg.SymbolRows)
        {
            num3 = DmtxConstants.DmtxModuleOff;
        }

        bool flag = reg.OffColor > reg.OnColor;
        int num5 = Math.Abs((int)(0.4 * (double)(reg.OnColor - reg.OffColor) + 0.5));
        int num6 = ReadModuleColor(reg, yStart, xStart, reg.SizeIdx, reg.FlowBegin.Plane);
        int num7 = (flag ? (reg.OffColor - num6) : (num6 - reg.OffColor));
        int num8 = xStart + num;
        for (int i = yStart + num2; (dir == DmtxDirection.DmtxDirRight && num8 < reg.SymbolCols) || (dir == DmtxDirection.DmtxDirUp && i < reg.SymbolRows); i += num2)
        {
            int num9 = num7;
            num6 = ReadModuleColor(reg, i, num8, reg.SizeIdx, reg.FlowBegin.Plane);
            num7 = (flag ? (reg.OffColor - num6) : (num6 - reg.OffColor));
            if (num3 == DmtxConstants.DmtxModuleOff)
            {
                if (num7 > num9 + num5)
                {
                    num4++;
                    num3 = DmtxConstants.DmtxModuleOn;
                }
            }
            else if (num7 < num9 - num5)
            {
                num4++;
                num3 = DmtxConstants.DmtxModuleOff;
            }

            num8 += num;
        }

        return num4;
    }

    private bool MatrixRegionOrientation(DmtxRegion reg, DmtxPointFlow begin)
    {
        DmtxSymbolSize dmtxSymbolSize = ((_sizeIdxExpected != DmtxSymbolSize.DmtxSymbolSquareAuto && (_sizeIdxExpected < DmtxSymbolSize.DmtxSymbol10x10 || _sizeIdxExpected > DmtxSymbolSize.DmtxSymbol144x144)) ? ((_sizeIdxExpected != DmtxSymbolSize.DmtxSymbolRectAuto && (_sizeIdxExpected < DmtxSymbolSize.DmtxSymbol8x18 || _sizeIdxExpected > DmtxSymbolSize.DmtxSymbol16x48)) ? DmtxSymbolSize.DmtxSymbolShapeAuto : DmtxSymbolSize.DmtxSymbolRectAuto) : DmtxSymbolSize.DmtxSymbolSquareAuto);
        int maxDiagonal = ((_edgeMax == DmtxConstants.DmtxUndefined) ? DmtxConstants.DmtxUndefined : ((dmtxSymbolSize != DmtxSymbolSize.DmtxSymbolRectAuto) ? ((int)(1.56 * (double)_edgeMax + 0.5)) : ((int)(1.23 * (double)_edgeMax + 0.5))));
        if (!TrailBlazeContinuous(reg, begin, maxDiagonal) || reg.StepsTotal < 40)
        {
            TrailClear(reg, 64);
            return false;
        }

        if (_edgeMin != DmtxConstants.DmtxUndefined)
        {
            int scale = _scale;
            int num = ((dmtxSymbolSize != DmtxSymbolSize.DmtxSymbolSquareAuto) ? (2 * _edgeMin * _edgeMin / (scale * scale)) : (_edgeMin * _edgeMin / (scale * scale)));
            if ((reg.BoundMax.X - reg.BoundMin.X) * (reg.BoundMax.Y - reg.BoundMin.Y) < num)
            {
                TrailClear(reg, 64);
                return false;
            }
        }

        DmtxBestLine line = FindBestSolidLine(reg, 0, 0, 1, DmtxConstants.DmtxUndefined);
        if (line.Mag < 5)
        {
            TrailClear(reg, 64);
            return false;
        }

        FindTravelLimits(reg, ref line);
        if (line.DistSq < 100 || line.Devn * 10.0 >= Math.Sqrt(line.DistSq))
        {
            TrailClear(reg, 64);
            return false;
        }

        if (line.StepPos < line.StepNeg)
        {
            throw new Exception("Error calculating matrix region orientation");
        }

        DmtxBestLine dmtxBestLine = FindBestSolidLine(reg, FollowSeek(reg, line.StepPos + 5).Step, line.StepNeg, 1, line.Angle);
        DmtxBestLine dmtxBestLine2 = FindBestSolidLine(reg, FollowSeek(reg, line.StepNeg - 5).Step, line.StepPos, -1, line.Angle);
        if (DmtxCommon.Max(dmtxBestLine.Mag, dmtxBestLine2.Mag) < 5)
        {
            return false;
        }

        if (dmtxBestLine.Mag > dmtxBestLine2.Mag)
        {
            DmtxBestLine line2 = dmtxBestLine;
            FindTravelLimits(reg, ref line2);
            if (line2.DistSq < 100 || line2.Devn * 10.0 >= Math.Sqrt(line2.DistSq))
            {
                return false;
            }

            if ((line.LocPos.X - line.LocNeg.X) * (line2.LocPos.Y - line2.LocNeg.Y) - (line.LocPos.Y - line.LocNeg.Y) * (line2.LocPos.X - line2.LocNeg.X) > 0)
            {
                reg.Polarity = 1;
                reg.LocR = line2.LocPos;
                reg.StepR = line2.StepPos;
                reg.LocT = line.LocNeg;
                reg.StepT = line.StepNeg;
                reg.LeftLoc = line.LocBeg;
                reg.LeftAngle = line.Angle;
                reg.BottomLoc = line2.LocBeg;
                reg.BottomAngle = line2.Angle;
                reg.LeftLine = line;
                reg.BottomLine = line2;
            }
            else
            {
                reg.Polarity = -1;
                reg.LocR = line.LocNeg;
                reg.StepR = line.StepNeg;
                reg.LocT = line2.LocPos;
                reg.StepT = line2.StepPos;
                reg.LeftLoc = line2.LocBeg;
                reg.LeftAngle = line2.Angle;
                reg.BottomLoc = line.LocBeg;
                reg.BottomAngle = line.Angle;
                reg.LeftLine = line2;
                reg.BottomLine = line;
            }
        }
        else
        {
            DmtxBestLine line2 = dmtxBestLine2;
            FindTravelLimits(reg, ref line2);
            if (line2.DistSq < 100 || line2.Devn / Math.Sqrt(line2.DistSq) >= 0.1)
            {
                return false;
            }

            if ((line.LocNeg.X - line.LocPos.X) * (line2.LocNeg.Y - line2.LocPos.Y) - (line.LocNeg.Y - line.LocPos.Y) * (line2.LocNeg.X - line2.LocPos.X) > 0)
            {
                reg.Polarity = -1;
                reg.LocR = line2.LocNeg;
                reg.StepR = line2.StepNeg;
                reg.LocT = line.LocPos;
                reg.StepT = line.StepPos;
                reg.LeftLoc = line.LocBeg;
                reg.LeftAngle = line.Angle;
                reg.BottomLoc = line2.LocBeg;
                reg.BottomAngle = line2.Angle;
                reg.LeftLine = line;
                reg.BottomLine = line2;
            }
            else
            {
                reg.Polarity = 1;
                reg.LocR = line.LocPos;
                reg.StepR = line.StepPos;
                reg.LocT = line2.LocNeg;
                reg.StepT = line2.StepNeg;
                reg.LeftLoc = line2.LocBeg;
                reg.LeftAngle = line2.Angle;
                reg.BottomLoc = line.LocBeg;
                reg.BottomAngle = line.Angle;
                reg.LeftLine = line2;
                reg.BottomLine = line;
            }
        }

        int leftKnown = (reg.BottomKnown = 1);
        reg.LeftKnown = leftKnown;
        return true;
    }

    private DmtxBestLine FindBestSolidLine(DmtxRegion reg, int step0, int step1, int streamDir, int houghAvoid)
    {
        int[,] array = new int[3, DmtxConstants.DmtxHoughRes];
        char[] array2 = new char[DmtxConstants.DmtxHoughRes];
        int num = 0;
        int num2 = 0;
        DmtxBestLine result = default(DmtxBestLine);
        int num3 = 0;
        int num4 = 0;
        if (step0 != 0)
        {
            if (step0 > 0)
            {
                num = 1;
                num2 = (step1 - step0 + reg.StepsTotal) % reg.StepsTotal;
            }
            else
            {
                num = -1;
                num2 = (step0 - step1 + reg.StepsTotal) % reg.StepsTotal;
            }

            if (num2 == 0)
            {
                num2 = reg.StepsTotal;
            }
        }
        else if (step1 != 0)
        {
            num = ((step1 > 0) ? 1 : (-1));
            num2 = Math.Abs(step1);
        }
        else if (step1 == 0)
        {
            num = 1;
            num2 = reg.StepsTotal;
        }

        if (num != streamDir)
        {
            throw new Exception("Sign must equal stream direction!");
        }

        DmtxFollow followBeg = FollowSeek(reg, step0);
        DmtxPixelLoc loc = followBeg.Loc;
        int num6 = (result.StepNeg = step0);
        int stepBeg = (result.StepPos = num6);
        result.StepBeg = stepBeg;
        result.LocBeg = followBeg.Loc;
        result.LocPos = followBeg.Loc;
        result.LocNeg = followBeg.Loc;
        for (int i = 0; i < DmtxConstants.DmtxHoughRes; i++)
        {
            if (houghAvoid == DmtxConstants.DmtxUndefined)
            {
                array2[i] = '\u0001';
                continue;
            }

            int num8 = (houghAvoid + DmtxConstants.DmtxHoughRes / 6) % DmtxConstants.DmtxHoughRes;
            int num9 = (houghAvoid - DmtxConstants.DmtxHoughRes / 6 + DmtxConstants.DmtxHoughRes) % DmtxConstants.DmtxHoughRes;
            if (num8 > num9)
            {
                array2[i] = ((i > num8 || i < num9) ? '\u0001' : '\0');
            }
            else
            {
                array2[i] = ((i > num8 && i < num9) ? '\u0001' : '\0');
            }
        }

        for (int j = 0; j < num2; j++)
        {
            int num10 = followBeg.Loc.X - loc.X;
            int num11 = followBeg.Loc.Y - loc.Y;
            for (int i = 0; i < DmtxConstants.DmtxHoughRes; i++)
            {
                if (array2[i] == '\0')
                {
                    continue;
                }

                int num12 = DmtxConstants.rHvX[i] * num11 - DmtxConstants.rHvY[i] * num10;
                if (num12 >= -384 && num12 <= 384)
                {
                    int num13 = ((num12 > 128) ? 2 : ((num12 >= -128) ? 1 : 0));
                    array[num13, i]++;
                    if (array[num13, i] > array[num4, num3])
                    {
                        num3 = i;
                        num4 = num13;
                    }
                }
            }

            followBeg = FollowStep(reg, followBeg, num);
        }

        result.Angle = num3;
        result.HOffset = num4;
        result.Mag = array[num4, num3];
        return result;
    }

    private DmtxFollow FollowSeek(DmtxRegion reg, int seek)
    {
        DmtxFollow dmtxFollow = default(DmtxFollow);
        dmtxFollow.Loc = reg.FlowBegin.Loc;
        dmtxFollow.Step = 0;
        dmtxFollow.Ptr = _cache;
        DmtxFollow dmtxFollow2 = dmtxFollow;
        dmtxFollow2.PtrIndex = DecodeGetCache(dmtxFollow2.Loc.X, dmtxFollow2.Loc.Y);
        int num = ((seek > 0) ? 1 : (-1));
        for (int i = 0; i != seek; i += num)
        {
            dmtxFollow2 = FollowStep(reg, dmtxFollow2, num);
            if (Math.Abs(dmtxFollow2.Step) > reg.StepsTotal)
            {
                throw new Exception("Follow step count larger total step count!");
            }
        }

        return dmtxFollow2;
    }

    private bool TrailBlazeContinuous(DmtxRegion reg, DmtxPointFlow flowBegin, int maxDiagonal)
    {
        DmtxPixelLoc loc;
        DmtxPixelLoc boundMin = (loc = flowBegin.Loc);
        int num = DecodeGetCache(flowBegin.Loc.X, flowBegin.Loc.Y);
        _cache[num] = 192;
        reg.FlowBegin = flowBegin;
        int num2;
        int num3 = (num2 = 0);
        for (int num4 = 1; num4 >= -1; num4 -= 2)
        {
            DmtxPointFlow dmtxPointFlow = flowBegin;
            int num5 = num;
            int num6 = 0;
            while (maxDiagonal == DmtxConstants.DmtxUndefined || (loc.X - boundMin.X <= maxDiagonal && loc.Y - boundMin.Y <= maxDiagonal))
            {
                DmtxPointFlow dmtxPointFlow2 = FindStrongestNeighbor(dmtxPointFlow, num4);
                if (dmtxPointFlow2.Mag < 50)
                {
                    break;
                }

                int num7 = DecodeGetCache(dmtxPointFlow2.Loc.X, dmtxPointFlow2.Loc.Y);
                if ((_cache[num7] & 0x80u) != 0)
                {
                    throw new Exception("Error creating Trail Blaze");
                }

                _cache[num5] |= ((num4 < 0) ? ((byte)dmtxPointFlow2.Arrive) : ((byte)(dmtxPointFlow2.Arrive << 3)));
                _cache[num7] = ((num4 < 0) ? ((byte)((dmtxPointFlow2.Arrive + 4) % 8 << 3)) : ((byte)((dmtxPointFlow2.Arrive + 4) % 8)));
                _cache[num7] |= 192;
                if (num4 > 0)
                {
                    num3++;
                }
                else
                {
                    num2++;
                }

                num5 = num7;
                dmtxPointFlow = dmtxPointFlow2;
                if (dmtxPointFlow.Loc.X > loc.X)
                {
                    loc.X = dmtxPointFlow.Loc.X;
                }
                else if (dmtxPointFlow.Loc.X < boundMin.X)
                {
                    boundMin.X = dmtxPointFlow.Loc.X;
                }

                if (dmtxPointFlow.Loc.Y > loc.Y)
                {
                    loc.Y = dmtxPointFlow.Loc.Y;
                }
                else if (dmtxPointFlow.Loc.Y < boundMin.Y)
                {
                    boundMin.Y = dmtxPointFlow.Loc.Y;
                }

                num6++;
            }

            if (num4 > 0)
            {
                reg.FinalPos = dmtxPointFlow.Loc;
                reg.JumpToNeg = num6;
            }
            else
            {
                reg.FinalNeg = dmtxPointFlow.Loc;
                reg.JumpToPos = num6;
            }
        }

        reg.StepsTotal = reg.JumpToPos + reg.JumpToNeg;
        reg.BoundMin = boundMin;
        reg.BoundMax = loc;
        int num8 = TrailClear(reg, 128);
        if (num3 + num2 != num8 - 1)
        {
            throw new Exception("Error cleaning after trail blaze continuous");
        }

        if (maxDiagonal != DmtxConstants.DmtxUndefined && (loc.X - boundMin.X > maxDiagonal || loc.Y - boundMin.Y > maxDiagonal))
        {
            return false;
        }

        return true;
    }

    private int TrailClear(DmtxRegion reg, int clearMask)
    {
        if ((clearMask | 0xFF) != 255)
        {
            throw new Exception("TrailClear mask is invalid!");
        }

        int num = 0;
        DmtxFollow followBeg = FollowSeek(reg, 0);
        while (Math.Abs(followBeg.Step) <= reg.StepsTotal)
        {
            if ((followBeg.CurrentPtr & clearMask) == 0)
            {
                throw new Exception("Error performing TrailClear");
            }

            followBeg.CurrentPtr &= (byte)(clearMask ^ 0xFF);
            followBeg = FollowStep(reg, followBeg, 1);
            num++;
        }

        return num;
    }

    private DmtxFollow FollowStep(DmtxRegion reg, DmtxFollow followBeg, int sign)
    {
        DmtxFollow result = default(DmtxFollow);
        if (Math.Abs(sign) != 1)
        {
            throw new Exception("Invalid parameter 'sign', can only be -1 or +1");
        }

        int num = reg.StepsTotal + 1;
        int num2 = ((sign <= 0) ? ((num - followBeg.Step % num) % num) : ((num + followBeg.Step % num) % num));
        if (sign > 0 && num2 == reg.JumpToNeg)
        {
            result.Loc = reg.FinalNeg;
        }
        else if (sign < 0 && num2 == reg.JumpToPos)
        {
            result.Loc = reg.FinalPos;
        }
        else
        {
            int num3 = ((sign < 0) ? (followBeg.Neighbor & 7) : ((followBeg.Neighbor & 0x38) >> 3));
            result.Loc = new DmtxPixelLoc
            {
                X = followBeg.Loc.X + DmtxConstants.DmtxPatternX[num3],
                Y = followBeg.Loc.Y + DmtxConstants.DmtxPatternY[num3]
            };
        }

        result.Step = followBeg.Step + sign;
        result.Ptr = _cache;
        result.PtrIndex = DecodeGetCache(result.Loc.X, result.Loc.Y);
        return result;
    }

    private void FindTravelLimits(DmtxRegion reg, ref DmtxBestLine line)
    {
        DmtxFollow followBeg;
        DmtxFollow followBeg2 = (followBeg = FollowSeek(reg, line.StepBeg));
        DmtxPixelLoc loc = followBeg2.Loc;
        int num = DmtxConstants.rHvX[line.Angle];
        int num2 = DmtxConstants.rHvY[line.Angle];
        int num3 = 0;
        DmtxPixelLoc loc2;
        DmtxPixelLoc b = (loc2 = followBeg2.Loc);
        int value;
        int value2 = (value = 0);
        int num7;
        int num6;
        int num5;
        int num4;
        int num8 = (num7 = (num6 = (num5 = (num4 = 0))));
        int num12;
        int num11;
        int num10;
        int num9;
        int num13 = (num12 = (num11 = (num10 = (num9 = 0))));
        for (int i = 0; i < reg.StepsTotal / 2; i++)
        {
            bool num14 = i < 10 || Math.Abs(num8) < Math.Abs(value2);
            bool flag = i < 10 || Math.Abs(num13) < Math.Abs(value);
            if (num14)
            {
                int num15 = followBeg2.Loc.X - loc.X;
                int num16 = followBeg2.Loc.Y - loc.Y;
                value2 = num * num15 + num2 * num16;
                num8 = num * num16 - num2 * num15;
                if (num8 >= -768 && num8 <= 768)
                {
                    int num17 = DistanceSquared(followBeg2.Loc, loc2);
                    if (num17 > num3)
                    {
                        b = followBeg2.Loc;
                        num3 = num17;
                        line.StepPos = followBeg2.Step;
                        line.LocPos = followBeg2.Loc;
                        num5 = num7;
                        num4 = num6;
                    }
                }
                else
                {
                    num7 = DmtxCommon.Min(num7, num8);
                    num6 = DmtxCommon.Max(num6, num8);
                }
            }
            else if (!flag)
            {
                break;
            }

            if (flag)
            {
                int num15 = followBeg.Loc.X - loc.X;
                int num16 = followBeg.Loc.Y - loc.Y;
                value = num * num15 + num2 * num16;
                num13 = num * num16 - num2 * num15;
                if (num13 >= -768 && num13 < 768)
                {
                    int num17 = DistanceSquared(followBeg.Loc, b);
                    if (num17 > num3)
                    {
                        loc2 = followBeg.Loc;
                        num3 = num17;
                        line.StepNeg = followBeg.Step;
                        line.LocNeg = followBeg.Loc;
                        num10 = num12;
                        num9 = num11;
                    }
                }
                else
                {
                    num12 = DmtxCommon.Min(num12, num13);
                    num11 = DmtxCommon.Max(num11, num13);
                }
            }

            followBeg2 = FollowStep(reg, followBeg2, 1);
            followBeg = FollowStep(reg, followBeg, -1);
        }

        line.Devn = DmtxCommon.Max(num4 - num5, num9 - num10) / 256;
        line.DistSq = num3;
    }

    private int DistanceSquared(DmtxPixelLoc a, DmtxPixelLoc b)
    {
        int num = a.X - b.X;
        int num2 = a.Y - b.Y;
        return num * num + num2 * num2;
    }

    private bool RegionUpdateXfrms(DmtxRegion reg)
    {
        DmtxRay2 dmtxRay = new DmtxRay2();
        DmtxRay2 dmtxRay2 = new DmtxRay2();
        DmtxRay2 dmtxRay3 = new DmtxRay2();
        DmtxRay2 dmtxRay4 = new DmtxRay2();
        DmtxVector2 dmtxVector = new DmtxVector2();
        DmtxVector2 dmtxVector2 = new DmtxVector2();
        DmtxVector2 dmtxVector3 = new DmtxVector2();
        DmtxVector2 dmtxVector4 = new DmtxVector2();
        if (reg.LeftKnown == 0 || reg.BottomKnown == 0)
        {
            throw new ArgumentException("Error updating Xfrms!");
        }

        dmtxRay.P.X = reg.LeftLoc.X;
        dmtxRay.P.Y = reg.LeftLoc.Y;
        double num = (double)reg.LeftAngle * (Math.PI / (double)DmtxConstants.DmtxHoughRes);
        dmtxRay.V.X = Math.Cos(num);
        dmtxRay.V.Y = Math.Sin(num);
        dmtxRay.TMin = 0.0;
        dmtxRay.TMax = dmtxRay.V.Norm();
        dmtxRay2.P.X = reg.BottomLoc.X;
        dmtxRay2.P.Y = reg.BottomLoc.Y;
        num = (double)reg.BottomAngle * (Math.PI / (double)DmtxConstants.DmtxHoughRes);
        dmtxRay2.V.X = Math.Cos(num);
        dmtxRay2.V.Y = Math.Sin(num);
        dmtxRay2.TMin = 0.0;
        dmtxRay2.TMax = dmtxRay2.V.Norm();
        if (reg.TopKnown != 0)
        {
            dmtxRay3.P.X = reg.TopLoc.X;
            dmtxRay3.P.Y = reg.TopLoc.Y;
            num = (double)reg.TopAngle * (Math.PI / (double)DmtxConstants.DmtxHoughRes);
            dmtxRay3.V.X = Math.Cos(num);
            dmtxRay3.V.Y = Math.Sin(num);
            dmtxRay3.TMin = 0.0;
            dmtxRay3.TMax = dmtxRay3.V.Norm();
        }
        else
        {
            dmtxRay3.P.X = reg.LocT.X;
            dmtxRay3.P.Y = reg.LocT.Y;
            num = (double)reg.BottomAngle * (Math.PI / (double)DmtxConstants.DmtxHoughRes);
            dmtxRay3.V.X = Math.Cos(num);
            dmtxRay3.V.Y = Math.Sin(num);
            dmtxRay3.TMin = 0.0;
            dmtxRay3.TMax = dmtxRay2.TMax;
        }

        if (reg.RightKnown != 0)
        {
            dmtxRay4.P.X = reg.RightLoc.X;
            dmtxRay4.P.Y = reg.RightLoc.Y;
            num = (double)reg.RightAngle * (Math.PI / (double)DmtxConstants.DmtxHoughRes);
            dmtxRay4.V.X = Math.Cos(num);
            dmtxRay4.V.Y = Math.Sin(num);
            dmtxRay4.TMin = 0.0;
            dmtxRay4.TMax = dmtxRay4.V.Norm();
        }
        else
        {
            dmtxRay4.P.X = reg.LocR.X;
            dmtxRay4.P.Y = reg.LocR.Y;
            num = (double)reg.LeftAngle * (Math.PI / (double)DmtxConstants.DmtxHoughRes);
            dmtxRay4.V.X = Math.Cos(num);
            dmtxRay4.V.Y = Math.Sin(num);
            dmtxRay4.TMin = 0.0;
            dmtxRay4.TMax = dmtxRay.TMax;
        }

        if (!dmtxVector.Intersect(dmtxRay, dmtxRay2))
        {
            return false;
        }

        if (!dmtxVector2.Intersect(dmtxRay2, dmtxRay4))
        {
            return false;
        }

        if (!dmtxVector3.Intersect(dmtxRay4, dmtxRay3))
        {
            return false;
        }

        if (!dmtxVector4.Intersect(dmtxRay3, dmtxRay))
        {
            return false;
        }

        if (!RegionUpdateCorners(reg, dmtxVector, dmtxVector2, dmtxVector3, dmtxVector4))
        {
            return false;
        }

        return true;
    }

    private bool RegionUpdateCorners(DmtxRegion reg, DmtxVector2 p00, DmtxVector2 p10, DmtxVector2 p11, DmtxVector2 p01)
    {
        double num = Width - 1;
        double num2 = Height - 1;
        if (p00.X < 0.0 || p00.Y < 0.0 || p00.X > num || p00.Y > num2 || p01.X < 0.0 || p01.Y < 0.0 || p01.X > num || p01.Y > num2 || p10.X < 0.0 || p10.Y < 0.0 || p10.X > num || p10.Y > num2)
        {
            return false;
        }

        DmtxVector2 dmtxVector = p01 - p00;
        DmtxVector2 dmtxVector2 = p10 - p00;
        DmtxVector2 dmtxVector3 = p11 - p01;
        DmtxVector2 dmtxVector4 = p11 - p10;
        double num3 = dmtxVector.Mag();
        double num4 = dmtxVector2.Mag();
        double num5 = dmtxVector3.Mag();
        double num6 = dmtxVector4.Mag();
        if (num3 <= 8.0 || num4 <= 8.0 || num5 <= 8.0 || num6 <= 8.0)
        {
            return false;
        }

        double num7 = num3 / num6;
        if (num7 <= 0.5 || num7 >= 2.0)
        {
            return false;
        }

        num7 = num4 / num5;
        if (num7 <= 0.5 || num7 >= 2.0)
        {
            return false;
        }

        if (dmtxVector2.Cross(dmtxVector4) <= 0.0 || dmtxVector.Cross(dmtxVector3) >= 0.0)
        {
            return false;
        }

        if (DmtxCommon.RightAngleTrueness(p00, p10, p11, Math.PI / 2.0) <= _squareDevn)
        {
            return false;
        }

        if (DmtxCommon.RightAngleTrueness(p10, p11, p01, Math.PI / 2.0) <= _squareDevn)
        {
            return false;
        }

        double num8 = -1.0 * p00.X;
        double num9 = -1.0 * p00.Y;
        DmtxMatrix3 dmtxMatrix = DmtxMatrix3.Translate(num8, num9);
        double num10 = Math.Atan2(dmtxVector.X, dmtxVector.Y);
        DmtxMatrix3 dmtxMatrix2 = DmtxMatrix3.Rotate(num10);
        DmtxMatrix3 dmtxMatrix3 = dmtxMatrix * dmtxMatrix2;
        DmtxVector2 dmtxVector5 = p10 * dmtxMatrix3;
        double num11 = (0.0 - dmtxVector5.Y) / dmtxVector5.X;
        DmtxMatrix3 dmtxMatrix4 = DmtxMatrix3.Shear(0.0, num11);
        dmtxMatrix3 *= dmtxMatrix4;
        double num12 = 1.0 / dmtxVector5.X;
        DmtxMatrix3 dmtxMatrix5 = DmtxMatrix3.Scale(num12, 1.0);
        dmtxMatrix3 *= dmtxMatrix5;
        dmtxVector5 = p11 * dmtxMatrix3;
        double num13 = 1.0 / dmtxVector5.Y;
        DmtxMatrix3 dmtxMatrix6 = DmtxMatrix3.Scale(1.0, num13);
        dmtxMatrix3 *= dmtxMatrix6;
        dmtxVector5 = p11 * dmtxMatrix3;
        double x = dmtxVector5.X;
        DmtxMatrix3 dmtxMatrix7 = DmtxMatrix3.LineSkewSide(1.0, x, 1.0);
        dmtxMatrix3 *= dmtxMatrix7;
        dmtxVector5 = p01 * dmtxMatrix3;
        double y = dmtxVector5.Y;
        DmtxMatrix3 dmtxMatrix8 = DmtxMatrix3.LineSkewTop(y, 1.0, 1.0);
        reg.Raw2Fit = dmtxMatrix3 * dmtxMatrix8;
        dmtxMatrix8 = DmtxMatrix3.LineSkewTopInv(y, 1.0, 1.0);
        dmtxMatrix7 = DmtxMatrix3.LineSkewSideInv(1.0, x, 1.0);
        dmtxMatrix3 = dmtxMatrix8 * dmtxMatrix7;
        DmtxMatrix3 dmtxMatrix9 = DmtxMatrix3.Scale(1.0 / num12, 1.0 / num13);
        dmtxMatrix3 *= dmtxMatrix9;
        dmtxMatrix4 = DmtxMatrix3.Shear(0.0, 0.0 - num11);
        dmtxMatrix3 *= dmtxMatrix4;
        dmtxMatrix2 = DmtxMatrix3.Rotate(0.0 - num10);
        dmtxMatrix3 *= dmtxMatrix2;
        dmtxMatrix = DmtxMatrix3.Translate(0.0 - num8, 0.0 - num9);
        reg.Fit2Raw = dmtxMatrix3 * dmtxMatrix;
        return true;
    }

    private bool MatrixRegionAlignCalibEdge(DmtxRegion reg, DmtxEdge edgeLoc)
    {
        DmtxVector2 dmtxVector = new DmtxVector2();
        DmtxPixelLoc loc = default(DmtxPixelLoc);
        DmtxPixelLoc locInside = default(DmtxPixelLoc);
        dmtxVector.X = 0.0;
        dmtxVector.Y = 0.0;
        dmtxVector *= reg.Fit2Raw;
        locInside.X = (int)(dmtxVector.X + 0.5);
        locInside.Y = (int)(dmtxVector.Y + 0.5);
        DmtxSymbolSize dmtxSymbolSize = ((_sizeIdxExpected != DmtxSymbolSize.DmtxSymbolSquareAuto && (_sizeIdxExpected < DmtxSymbolSize.DmtxSymbol10x10 || _sizeIdxExpected > DmtxSymbolSize.DmtxSymbol144x144)) ? ((_sizeIdxExpected != DmtxSymbolSize.DmtxSymbolRectAuto && (_sizeIdxExpected < DmtxSymbolSize.DmtxSymbol8x18 || _sizeIdxExpected > DmtxSymbolSize.DmtxSymbol16x48)) ? DmtxSymbolSize.DmtxSymbolShapeAuto : DmtxSymbolSize.DmtxSymbolRectAuto) : DmtxSymbolSize.DmtxSymbolSquareAuto);
        int num;
        int angle;
        DmtxFollow dmtxFollow;
        if (edgeLoc == DmtxEdge.DmtxEdgeTop)
        {
            num = reg.Polarity * -1;
            angle = reg.LeftLine.Angle;
            dmtxFollow = FollowSeekLoc(reg.LocT);
            dmtxVector.X = 0.8;
            dmtxVector.Y = ((dmtxSymbolSize == DmtxSymbolSize.DmtxSymbolRectAuto) ? 0.2 : 0.6);
        }
        else
        {
            num = reg.Polarity;
            angle = reg.BottomLine.Angle;
            dmtxFollow = FollowSeekLoc(reg.LocR);
            dmtxVector.X = ((dmtxSymbolSize == DmtxSymbolSize.DmtxSymbolSquareAuto) ? 0.7 : 0.9);
            dmtxVector.Y = 0.8;
        }

        dmtxVector *= reg.Fit2Raw;
        loc.X = (int)(dmtxVector.X + 0.5);
        loc.Y = (int)(dmtxVector.Y + 0.5);
        DmtxPixelLoc loc2 = dmtxFollow.Loc;
        DmtxBresLine line = new DmtxBresLine(loc2, loc, locInside);
        int tripSteps = TrailBlazeGapped(reg, line, num);
        DmtxBestLine dmtxBestLine = FindBestSolidLine2(loc2, tripSteps, num, angle);
        if (edgeLoc == DmtxEdge.DmtxEdgeTop)
        {
            reg.TopKnown = 1;
            reg.TopAngle = dmtxBestLine.Angle;
            reg.TopLoc = dmtxBestLine.LocBeg;
        }
        else
        {
            reg.RightKnown = 1;
            reg.RightAngle = dmtxBestLine.Angle;
            reg.RightLoc = dmtxBestLine.LocBeg;
        }

        return true;
    }

    private int TrailBlazeGapped(DmtxRegion reg, DmtxBresLine line, int streamDir)
    {
        int travel = 0;
        int outward = 0;
        int[] array = new int[9] { 0, 1, 2, 7, 8, 3, 6, 5, 4 };
        DmtxPixelLoc loc = line.Loc;
        DmtxPointFlow dmtxPointFlow = GetPointFlow(reg.FlowBegin.Plane, loc, DmtxConstants.DmtxNeighborNone);
        int num = line.XDelta * line.XDelta + line.YDelta * line.YDelta;
        int num2 = 0;
        bool flag = true;
        DmtxPixelLoc dmtxPixelLoc = loc;
        int num3 = DecodeGetCache(loc.X, loc.Y);
        if (num3 == -1)
        {
            return 0;
        }

        _cache[num3] = 0;
        int num10;
        do
        {
            if (flag)
            {
                DmtxPointFlow dmtxPointFlow2 = FindStrongestNeighbor(dmtxPointFlow, streamDir);
                if (dmtxPointFlow2.Mag == DmtxConstants.DmtxUndefined)
                {
                    break;
                }

                new DmtxBresLine(line).GetStep(dmtxPointFlow2.Loc, ref travel, ref outward);
                if (dmtxPointFlow2.Mag < 50 || outward < 0 || (outward == 0 && travel < 0))
                {
                    flag = false;
                }
                else
                {
                    line.Step(travel, outward);
                    dmtxPointFlow = dmtxPointFlow2;
                }
            }

            if (!flag)
            {
                line.Step(1, 0);
                dmtxPointFlow = GetPointFlow(reg.FlowBegin.Plane, line.Loc, DmtxConstants.DmtxNeighborNone);
                if (dmtxPointFlow.Mag > 50)
                {
                    flag = true;
                }
            }

            DmtxPixelLoc loc2 = line.Loc;
            int num4 = DecodeGetCache(loc2.X, loc2.Y);
            if (num4 == -1)
            {
                break;
            }

            int num5 = loc2.X - dmtxPixelLoc.X;
            int num6 = loc2.Y - dmtxPixelLoc.Y;
            if (Math.Abs(num5) > 1 || Math.Abs(num6) > 1)
            {
                throw new Exception("Invalid step directions!");
            }

            int num7 = array[3 * num6 + num5 + 4];
            if (num7 == 8)
            {
                throw new Exception("Invalid step direction!");
            }

            if (streamDir < 0)
            {
                _cache[num3] |= (byte)(0x40 | num7);
                _cache[num4] = (byte)((num7 + 4) % 8 << 3);
            }
            else
            {
                _cache[num3] |= (byte)(0x40 | (num7 << 3));
                _cache[num4] = (byte)((num7 + 4) % 8);
            }

            int num8 = line.Loc.X - loc.X;
            int num9 = line.Loc.Y - loc.Y;
            num10 = num8 * num8 + num9 * num9;
            dmtxPixelLoc = line.Loc;
            num3 = num4;
            num2++;
        }
        while (num10 < num);
        return num2;
    }

    private DmtxBestLine FindBestSolidLine2(DmtxPixelLoc loc0, int tripSteps, int sign, int houghAvoid)
    {
        int[,] array = new int[3, DmtxConstants.DmtxHoughRes];
        char[] array2 = new char[DmtxConstants.DmtxHoughRes];
        DmtxBestLine result = default(DmtxBestLine);
        int num = 0;
        int num2 = 0;
        DmtxFollow followBeg = FollowSeekLoc(loc0);
        DmtxPixelLoc dmtxPixelLoc = (result.LocNeg = followBeg.Loc);
        DmtxPixelLoc dmtxPixelLoc3 = (result.LocPos = dmtxPixelLoc);
        DmtxPixelLoc dmtxPixelLoc5 = (result.LocBeg = dmtxPixelLoc3);
        DmtxPixelLoc dmtxPixelLoc6 = dmtxPixelLoc5;
        int num4 = (result.StepNeg = 0);
        int stepBeg = (result.StepPos = num4);
        result.StepBeg = stepBeg;
        for (int i = 0; i < DmtxConstants.DmtxHoughRes; i++)
        {
            if (houghAvoid == DmtxConstants.DmtxUndefined)
            {
                array2[i] = '\u0001';
                continue;
            }

            int num6 = (houghAvoid + DmtxConstants.DmtxHoughRes / 6) % DmtxConstants.DmtxHoughRes;
            int num7 = (houghAvoid - DmtxConstants.DmtxHoughRes / 6 + DmtxConstants.DmtxHoughRes) % DmtxConstants.DmtxHoughRes;
            if (num6 > num7)
            {
                array2[i] = ((i > num6 || i < num7) ? '\u0001' : '\0');
            }
            else
            {
                array2[i] = ((i > num6 && i < num7) ? '\u0001' : '\0');
            }
        }

        for (int j = 0; j < tripSteps; j++)
        {
            int num8 = followBeg.Loc.X - dmtxPixelLoc6.X;
            int num9 = followBeg.Loc.Y - dmtxPixelLoc6.Y;
            for (int i = 0; i < DmtxConstants.DmtxHoughRes; i++)
            {
                if (array2[i] == '\0')
                {
                    continue;
                }

                int num10 = DmtxConstants.rHvX[i] * num9 - DmtxConstants.rHvY[i] * num8;
                if (num10 >= -384 && num10 <= 384)
                {
                    int num11 = ((num10 > 128) ? 2 : ((num10 >= -128) ? 1 : 0));
                    array[num11, i]++;
                    if (array[num11, i] > array[num2, num])
                    {
                        num = i;
                        num2 = num11;
                    }
                }
            }

            followBeg = FollowStep2(followBeg, sign);
        }

        result.Angle = num;
        result.HOffset = num2;
        result.Mag = array[num2, num];
        return result;
    }

    private DmtxFollow FollowStep2(DmtxFollow followBeg, int sign)
    {
        DmtxFollow result = default(DmtxFollow);
        if (Math.Abs(sign) != 1)
        {
            throw new Exception("Invalid parameter 'sign', can only be -1 or +1");
        }

        if ((followBeg.Neighbor & 0x40) == 0)
        {
            throw new Exception("Invalid value for neighbor!");
        }

        int num = ((sign < 0) ? (followBeg.Neighbor & 7) : ((followBeg.Neighbor & 0x38) >> 3));
        result.Loc = new DmtxPixelLoc
        {
            X = followBeg.Loc.X + DmtxConstants.DmtxPatternX[num],
            Y = followBeg.Loc.Y + DmtxConstants.DmtxPatternY[num]
        };
        result.Step = followBeg.Step + sign;
        result.Ptr = _cache;
        result.PtrIndex = DecodeGetCache(result.Loc.X, result.Loc.Y);
        return result;
    }

    private DmtxFollow FollowSeekLoc(DmtxPixelLoc loc)
    {
        DmtxFollow dmtxFollow = default(DmtxFollow);
        dmtxFollow.Loc = loc;
        dmtxFollow.Step = 0;
        dmtxFollow.Ptr = _cache;
        DmtxFollow result = dmtxFollow;
        result.PtrIndex = DecodeGetCache(result.Loc.X, result.Loc.Y);
        return result;
    }
} 