 

using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace DataMatrixGenerator.NetCore;

internal class DmtxEncode
{
    private int _method;

    private DmtxScheme _scheme;

    private DmtxSymbolSize _sizeIdxRequest;

    private int _marginSize;

    private int _moduleSize;

    private DmtxPackOrder _pixelPacking;

    private DmtxFlip _imageFlip;

    private int _rowPadBytes;

    private DmtxMessage _message;

    private DmtxImage _image;

    private DmtxRegion _region;

    private bool[,] _rawData;

    internal int Method
    {
        get
        {
            return _method;
        }
        set
        {
            _method = value;
        }
    }

    internal DmtxScheme Scheme
    {
        get
        {
            return _scheme;
        }
        set
        {
            _scheme = value;
        }
    }

    internal DmtxSymbolSize SizeIdxRequest
    {
        get
        {
            return _sizeIdxRequest;
        }
        set
        {
            _sizeIdxRequest = value;
        }
    }

    internal int MarginSize
    {
        get
        {
            return _marginSize;
        }
        set
        {
            _marginSize = value;
        }
    }

    internal int ModuleSize
    {
        get
        {
            return _moduleSize;
        }
        set
        {
            _moduleSize = value;
        }
    }

    internal DmtxPackOrder PixelPacking
    {
        get
        {
            return _pixelPacking;
        }
        set
        {
            _pixelPacking = value;
        }
    }

    internal DmtxFlip ImageFlip
    {
        get
        {
            return _imageFlip;
        }
        set
        {
            _imageFlip = value;
        }
    }

    internal int RowPadBytes
    {
        get
        {
            return _rowPadBytes;
        }
        set
        {
            _rowPadBytes = value;
        }
    }

    internal DmtxMessage Message
    {
        get
        {
            return _message;
        }
        set
        {
            _message = value;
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
        }
    }

    internal DmtxRegion Region
    {
        get
        {
            return _region;
        }
        set
        {
            _region = value;
        }
    }

    public bool[,] RawData
    {
        get
        {
            return _rawData;
        }
        set
        {
            _rawData = value;
        }
    }

    internal DmtxEncode()
    {
        _scheme = DmtxScheme.DmtxSchemeAscii;
        _sizeIdxRequest = DmtxSymbolSize.DmtxSymbolSquareAuto;
        _marginSize = 10;
        _moduleSize = 5;
        _pixelPacking = DmtxPackOrder.DmtxPack24bppRGB;
        _imageFlip = DmtxFlip.DmtxFlipNone;
        _rowPadBytes = 0;
    }

    private DmtxEncode(DmtxEncode src)
    {
        _scheme = src._scheme;
        _sizeIdxRequest = src._sizeIdxRequest;
        _marginSize = src._marginSize;
        _moduleSize = src._moduleSize;
        _pixelPacking = src._pixelPacking;
        _imageFlip = src._imageFlip;
        _rowPadBytes = src._rowPadBytes;
        _image = src._image;
        _message = src._message;
        _method = src._method;
        _region = src._region;
    }

    internal bool EncodeDataMatrixRaw(byte[] inputString)
    {
        return EncodeDataMatrix(null, null, inputString, encodeRaw: true);
    }

    internal bool EncodeDataMatrix(Color? foreColor, Color? backColor, byte[] inputString)
    {
        return EncodeDataMatrix(foreColor, backColor, inputString, encodeRaw: false);
    }

    internal bool EncodeDataMatrix(Color? foreColor, Color? backColor, byte[] inputString, bool encodeRaw)
    {
        byte[] array = new byte[4096];
        DmtxSymbolSize sizeIdx = _sizeIdxRequest;
        int dataWordCount = EncodeDataCodewords(array, inputString, ref sizeIdx);
        if (dataWordCount <= 0)
        {
            return false;
        }

        if (sizeIdx == DmtxSymbolSize.DmtxSymbolSquareAuto || sizeIdx == DmtxSymbolSize.DmtxSymbolRectAuto)
        {
            throw new Exception("Invalid symbol size for encoding!");
        }

        int padCount = AddPadChars(array, ref dataWordCount, DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, sizeIdx));
        _region = new DmtxRegion();
        _region.SizeIdx = sizeIdx;
        _region.SymbolRows = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolRows, sizeIdx);
        _region.SymbolCols = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolCols, sizeIdx);
        _region.MappingRows = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixRows, sizeIdx);
        _region.MappingCols = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixCols, sizeIdx);
        _message = new DmtxMessage(sizeIdx, DmtxFormat.Matrix)
        {
            PadCount = padCount
        };
        for (int i = 0; i < dataWordCount; i++)
        {
            _message.Code[i] = array[i];
        }

        DmtxCommon.GenReedSolEcc(_message, _region.SizeIdx);
        DmtxDecode.ModulePlacementEcc200(_message.Array, _message.Code, _region.SizeIdx, DmtxConstants.DmtxModuleOnRGB);
        int num = 2 * _marginSize + _region.SymbolCols * _moduleSize;
        int num2 = 2 * _marginSize + _region.SymbolRows * _moduleSize;
        int bitsPerPixel = DmtxCommon.GetBitsPerPixel(_pixelPacking);
        if (bitsPerPixel == DmtxConstants.DmtxUndefined)
        {
            return false;
        }

        if (bitsPerPixel % 8 != 0)
        {
            throw new Exception("Invalid color depth for encoding!");
        }

        byte[] pxl = new byte[num * num2 * (bitsPerPixel / 8) + _rowPadBytes];
        _image = new DmtxImage(pxl, num, num2, _pixelPacking)
        {
            ImageFlip = _imageFlip,
            RowPadBytes = _rowPadBytes
        };
        if (encodeRaw)
        {
            PrintPatternRaw();
        }
        else
        {
            PrintPattern(foreColor, backColor);
        }

        return true;
    }

    internal bool EncodeDataMosaic(byte[] inputString)
    {
        int[] array = new int[3];
        List<byte[]> list = new List<byte[]>(3);
        for (int i = 0; i < 3; i++)
        {
            list.Add(new byte[4096]);
        }

        DmtxSymbolSize sizeIdxRequest;
        DmtxSymbolSize sizeIdx = (sizeIdxRequest = _sizeIdxRequest);
        if (EncodeDataCodewords(list[0], inputString, ref sizeIdx) <= 0)
        {
            return false;
        }

        int dataWords = (array[1] = (array[0] = (inputString.Length + 2) / 3));
        array[2] = inputString.Length - (array[0] + array[1]);
        DmtxSymbolSize dmtxSymbolSize = FindCorrectSymbolSize(dataWords, sizeIdxRequest);
        if (dmtxSymbolSize == DmtxSymbolSize.DmtxSymbolShapeAuto)
        {
            return false;
        }

        DmtxSymbolSize dmtxSymbolSize2 = sizeIdxRequest switch
        {
            DmtxSymbolSize.DmtxSymbolSquareAuto => DmtxSymbolSize.DmtxSymbol144x144,
            DmtxSymbolSize.DmtxSymbolRectAuto => DmtxSymbolSize.DmtxSymbol16x48,
            _ => dmtxSymbolSize,
        };
        byte[] array2 = new byte[array[0]];
        for (int j = 0; j < array[0]; j++)
        {
            array2[j] = inputString[j];
        }

        byte[] array3 = new byte[array[1]];
        for (int k = array[0]; k < array[0] + array[1]; k++)
        {
            array3[k - array[0]] = inputString[k];
        }

        byte[] array4 = new byte[array[2]];
        for (int l = array[0] + array[1]; l < inputString.Length; l++)
        {
            array4[l - array[0] - array[1]] = inputString[l];
        }

        DmtxSymbolSize dmtxSymbolSize3;
        for (dmtxSymbolSize3 = dmtxSymbolSize; dmtxSymbolSize3 <= dmtxSymbolSize2; dmtxSymbolSize3++)
        {
            sizeIdx = dmtxSymbolSize3;
            EncodeDataCodewords(list[0], array2, ref sizeIdx);
            if (sizeIdx != dmtxSymbolSize3)
            {
                continue;
            }

            sizeIdx = dmtxSymbolSize3;
            EncodeDataCodewords(list[1], array3, ref sizeIdx);
            if (sizeIdx == dmtxSymbolSize3)
            {
                sizeIdx = dmtxSymbolSize3;
                EncodeDataCodewords(list[2], array4, ref sizeIdx);
                if (sizeIdx == dmtxSymbolSize3)
                {
                    break;
                }
            }
        }

        _sizeIdxRequest = dmtxSymbolSize3;
        DmtxEncode dmtxEncode = new DmtxEncode(this);
        DmtxEncode dmtxEncode2 = new DmtxEncode(this);
        EncodeDataMatrix(null, null, array2);
        dmtxEncode.EncodeDataMatrix(null, null, array3);
        dmtxEncode2.EncodeDataMatrix(null, null, array4);
        int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixRows, dmtxSymbolSize3);
        int symbolAttribute2 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixCols, dmtxSymbolSize3);
        for (int m = 0; m < _region.MappingCols * _region.MappingRows; m++)
        {
            _message.Array[m] = 0;
        }

        DmtxDecode.ModulePlacementEcc200(_message.Array, _message.Code, _region.SizeIdx, DmtxConstants.DmtxModuleOnRed);
        for (int n = 0; n < symbolAttribute; n++)
        {
            for (int num = 0; num < symbolAttribute2; num++)
            {
                _message.Array[n * symbolAttribute2 + num] &= (byte)(0xFF ^ (DmtxConstants.DmtxModuleAssigned | DmtxConstants.DmtxModuleVisited));
            }
        }

        DmtxDecode.ModulePlacementEcc200(_message.Array, dmtxEncode.Message.Code, _region.SizeIdx, DmtxConstants.DmtxModuleOnGreen);
        for (int n = 0; n < symbolAttribute; n++)
        {
            for (int num = 0; num < symbolAttribute2; num++)
            {
                _message.Array[n * symbolAttribute2 + num] &= (byte)(0xFF ^ (DmtxConstants.DmtxModuleAssigned | DmtxConstants.DmtxModuleVisited));
            }
        }

        DmtxDecode.ModulePlacementEcc200(_message.Array, dmtxEncode2.Message.Code, _region.SizeIdx, DmtxConstants.DmtxModuleOnBlue);
        PrintPattern(null, null);
        return true;
    }

    private void PrintPatternRaw()
    {
        _rawData = new bool[_region.SymbolCols, _region.SymbolRows];
        for (int i = 0; i < _region.SymbolRows; i++)
        {
            for (int j = 0; j < _region.SymbolCols; j++)
            {
                int num = _message.SymbolModuleStatus(_region.SizeIdx, i, j);
                _rawData[j, _region.SymbolRows - i - 1] = (num & DmtxConstants.DmtxModuleOnBlue) != 0;
            }
        }
    }

    private void PrintPattern(Color? foreColor, Color? backColor)
    {
        int[] array = new int[3];
        double num = _marginSize;
        DmtxMatrix3 dmtxMatrix = DmtxMatrix3.Translate(num, num);
        DmtxMatrix3 dmtxMatrix2 = DmtxMatrix3.Scale(_moduleSize, _moduleSize) * dmtxMatrix;
        int rowSizeBytes = _image.RowSizeBytes;
        int height = _image.Height;
        for (int i = 0; i < rowSizeBytes * height - 2; i += 3)
        {
            _image.Pxl[i] = (backColor.HasValue ? backColor.Value.R : byte.MaxValue);
            _image.Pxl[i + 1] = (backColor.HasValue ? backColor.Value.G : byte.MaxValue);
            _image.Pxl[i + 2] = (backColor.HasValue ? backColor.Value.B : byte.MaxValue);
        }

        for (int j = 0; j < _region.SymbolRows; j++)
        {
            for (int k = 0; k < _region.SymbolCols; k++)
            {
                DmtxVector2 dmtxVector = new DmtxVector2(k, j) * dmtxMatrix2;
                int num2 = (int)dmtxVector.X;
                int num3 = (int)dmtxVector.Y;
                int num4 = _message.SymbolModuleStatus(_region.SizeIdx, j, k);
                for (int l = num3; l < num3 + _moduleSize; l++)
                {
                    for (int m = num2; m < num2 + _moduleSize; m++)
                    {
                        if (foreColor.HasValue && backColor.HasValue)
                        {
                            array[0] = (((num4 & DmtxConstants.DmtxModuleOnRed) != 0) ? foreColor.Value.B : backColor.Value.B);
                            array[1] = (((num4 & DmtxConstants.DmtxModuleOnGreen) != 0) ? foreColor.Value.G : backColor.Value.G);
                            array[2] = (((num4 & DmtxConstants.DmtxModuleOnBlue) != 0) ? foreColor.Value.R : backColor.Value.R);
                        }
                        else
                        {
                            array[0] = (((num4 & DmtxConstants.DmtxModuleOnBlue) == 0) ? 255 : 0);
                            array[1] = (((num4 & DmtxConstants.DmtxModuleOnGreen) == 0) ? 255 : 0);
                            array[2] = (((num4 & DmtxConstants.DmtxModuleOnRed) == 0) ? 255 : 0);
                        }

                        _image.SetPixelValue(m, l, 0, (byte)array[0]);
                        _image.SetPixelValue(m, l, 1, (byte)array[1]);
                        _image.SetPixelValue(m, l, 2, (byte)array[2]);
                    }
                }
            }
        }
    }

    private int AddPadChars(byte[] buf, ref int dataWordCount, int paddedSize)
    {
        int num = 0;
        if (dataWordCount < paddedSize)
        {
            num++;
            buf[dataWordCount++] = DmtxConstants.DmtxCharAsciiPad;
        }

        while (dataWordCount < paddedSize)
        {
            num++;
            buf[dataWordCount] = Randomize253State(DmtxConstants.DmtxCharAsciiPad, dataWordCount + 1);
            dataWordCount++;
        }

        return num;
    }

    private byte Randomize253State(byte codewordValue, int codewordPosition)
    {
        int num = 149 * codewordPosition % 253 + 1;
        int num2 = codewordValue + num;
        if (num2 > 254)
        {
            num2 -= 254;
        }

        if (num2 < 0 || num2 > 255)
        {
            throw new Exception("Error randomizing 253 state!");
        }

        return (byte)num2;
    }

    private int EncodeDataCodewords(byte[] buf, byte[] inputString, ref DmtxSymbolSize sizeIdx)
    {
        int num = _scheme switch
        {
            DmtxScheme.DmtxSchemeAutoBest => EncodeAutoBest(buf, inputString),
            DmtxScheme.DmtxSchemeAutoFast => 0,
            _ => EncodeSingleScheme(buf, inputString, _scheme),
        };
        sizeIdx = FindCorrectSymbolSize(num, sizeIdx);
        if (sizeIdx == DmtxSymbolSize.DmtxSymbolShapeAuto)
        {
            return 0;
        }

        return num;
    }

    private DmtxSymbolSize FindCorrectSymbolSize(int dataWords, DmtxSymbolSize sizeIdxRequest)
    {
        if (dataWords <= 0)
        {
            return DmtxSymbolSize.DmtxSymbolShapeAuto;
        }

        DmtxSymbolSize dmtxSymbolSize;
        if (sizeIdxRequest == DmtxSymbolSize.DmtxSymbolSquareAuto || sizeIdxRequest == DmtxSymbolSize.DmtxSymbolRectAuto)
        {
            int num;
            int num2;
            if (sizeIdxRequest == DmtxSymbolSize.DmtxSymbolSquareAuto)
            {
                num = 0;
                num2 = DmtxConstants.DmtxSymbolSquareCount;
            }
            else
            {
                num = DmtxConstants.DmtxSymbolSquareCount;
                num2 = DmtxConstants.DmtxSymbolSquareCount + DmtxConstants.DmtxSymbolRectCount;
            }

            for (dmtxSymbolSize = (DmtxSymbolSize)num; (int)dmtxSymbolSize < num2 && DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, dmtxSymbolSize) < dataWords; dmtxSymbolSize++)
            {
            }

            if (dmtxSymbolSize == (DmtxSymbolSize)num2)
            {
                return DmtxSymbolSize.DmtxSymbolShapeAuto;
            }
        }
        else
        {
            dmtxSymbolSize = sizeIdxRequest;
        }

        if (dataWords > DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, dmtxSymbolSize))
        {
            return DmtxSymbolSize.DmtxSymbolShapeAuto;
        }

        return dmtxSymbolSize;
    }

    private int EncodeSingleScheme(byte[] buf, byte[] codewords, DmtxScheme scheme)
    {
        DmtxChannel dmtxChannel = new DmtxChannel();
        InitChannel(dmtxChannel, codewords);
        while (dmtxChannel.InputIndex < dmtxChannel.Input.Length)
        {
            if (!EncodeNextWord(dmtxChannel, scheme))
            {
                return 0;
            }

            if (dmtxChannel.Invalid != 0)
            {
                return 0;
            }
        }

        int num = dmtxChannel.EncodedLength / 12;
        for (int i = 0; i < num; i++)
        {
            buf[i] = dmtxChannel.EncodedWords[i];
        }

        return num;
    }

    private int EncodeAutoBest(byte[] buf, byte[] codewords)
    {
        DmtxChannelGroup dmtxChannelGroup = new DmtxChannelGroup();
        DmtxChannelGroup dmtxChannelGroup2 = new DmtxChannelGroup();
        for (DmtxScheme dmtxScheme = DmtxScheme.DmtxSchemeAscii; dmtxScheme <= DmtxScheme.DmtxSchemeBase256; dmtxScheme++)
        {
            DmtxChannel channel = dmtxChannelGroup.Channels[(int)dmtxScheme];
            InitChannel(channel, codewords);
            if (EncodeNextWord(channel, dmtxScheme))
            {
                return 0;
            }
        }

        while (dmtxChannelGroup.Channels[0].InputIndex < dmtxChannelGroup.Channels[0].Input.Length)
        {
            for (DmtxScheme dmtxScheme = DmtxScheme.DmtxSchemeAscii; dmtxScheme <= DmtxScheme.DmtxSchemeBase256; dmtxScheme++)
            {
                dmtxChannelGroup2.Channels[(int)dmtxScheme] = FindBestChannel(dmtxChannelGroup, dmtxScheme);
            }

            dmtxChannelGroup = dmtxChannelGroup2;
        }

        DmtxChannel dmtxChannel = dmtxChannelGroup.Channels[0];
        for (DmtxScheme dmtxScheme = DmtxScheme.DmtxSchemeC40; dmtxScheme <= DmtxScheme.DmtxSchemeBase256; dmtxScheme++)
        {
            if (dmtxChannelGroup.Channels[(int)dmtxScheme].Invalid == DmtxChannelStatus.DmtxChannelValid && dmtxChannelGroup.Channels[(int)dmtxScheme].EncodedLength < dmtxChannel.EncodedLength)
            {
                dmtxChannel = dmtxChannelGroup.Channels[(int)dmtxScheme];
            }
        }

        int num = dmtxChannel.EncodedLength / 12;
        for (int i = 0; i < num; i++)
        {
            buf[i] = dmtxChannel.EncodedWords[i];
        }

        return num;
    }

    private DmtxChannel FindBestChannel(DmtxChannelGroup group, DmtxScheme targetScheme)
    {
        DmtxChannel dmtxChannel = null;
        for (DmtxScheme dmtxScheme = DmtxScheme.DmtxSchemeAscii; dmtxScheme <= DmtxScheme.DmtxSchemeBase256; dmtxScheme++)
        {
            DmtxChannel dmtxChannel2 = group.Channels[(int)dmtxScheme];
            if (dmtxChannel2.Invalid == DmtxChannelStatus.DmtxChannelValid && dmtxChannel2.InputIndex != dmtxChannel2.Input.Length)
            {
                EncodeNextWord(dmtxChannel2, targetScheme);
                if ((dmtxChannel2.Invalid & DmtxChannelStatus.DmtxChannelUnsupportedChar) != 0)
                {
                    dmtxChannel = dmtxChannel2;
                    break;
                }

                if ((dmtxChannel2.Invalid & DmtxChannelStatus.DmtxChannelCannotUnlatch) == 0 && (dmtxChannel == null || dmtxChannel2.CurrentLength < dmtxChannel.CurrentLength))
                {
                    dmtxChannel = dmtxChannel2;
                }
            }
        }

        return dmtxChannel;
    }

    private bool EncodeNextWord(DmtxChannel channel, DmtxScheme targetScheme)
    {
        if (channel.EncScheme != targetScheme)
        {
            ChangeEncScheme(channel, targetScheme, DmtxUnlatch.Explicit);
            if (channel.Invalid != 0)
            {
                return false;
            }
        }

        if (channel.EncScheme != targetScheme)
        {
            throw new Exception("For encoding, channel scheme must equal target scheme!");
        }

        return channel.EncScheme switch
        {
            DmtxScheme.DmtxSchemeAscii => EncodeAsciiCodeword(channel),
            DmtxScheme.DmtxSchemeC40 => EncodeTripletCodeword(channel),
            DmtxScheme.DmtxSchemeText => EncodeTripletCodeword(channel),
            DmtxScheme.DmtxSchemeX12 => EncodeTripletCodeword(channel),
            DmtxScheme.DmtxSchemeEdifact => EncodeEdifactCodeword(channel),
            DmtxScheme.DmtxSchemeBase256 => EncodeBase256Codeword(channel),
            _ => false,
        };
    }

    private bool EncodeBase256Codeword(DmtxChannel channel)
    {
        byte[] array = new byte[2];
        if (channel.EncScheme != DmtxScheme.DmtxSchemeBase256)
        {
            throw new Exception("Invalid encoding scheme selected!");
        }

        int num = channel.FirstCodeWord / 12;
        array[0] = DmtxMessage.UnRandomize255State(channel.EncodedWords[num], channel.FirstCodeWord / 12 + 1);
        int num2;
        if (array[0] <= 249)
        {
            num2 = array[0];
        }
        else
        {
            num2 = 250 * (array[0] - 249);
            num2 += DmtxMessage.UnRandomize255State(channel.EncodedWords[num + 1], channel.FirstCodeWord / 12 + 2);
        }

        num2++;
        int num3;
        if (num2 <= 249)
        {
            num3 = 1;
            array[0] = (byte)num2;
            array[1] = 0;
        }
        else
        {
            num3 = 2;
            array[0] = (byte)(num2 / 250 + 249);
            array[1] = (byte)(num2 % 250);
        }

        if (num2 <= 0 || num2 > 1555)
        {
            throw new Exception("Encoding failed, data length out of range!");
        }

        if (num2 == 250)
        {
            for (int num4 = channel.CurrentLength / 12 - 1; num4 > channel.FirstCodeWord / 12; num4--)
            {
                byte codewordValue = DmtxMessage.UnRandomize255State(channel.EncodedWords[num4], num4 + 1);
                channel.EncodedWords[num4 + 1] = Randomize255State(codewordValue, num4 + 2);
            }

            IncrementProgress(channel, 12);
            channel.EncodedLength += 12;
        }

        for (int num4 = 0; num4 < num3; num4++)
        {
            channel.EncodedWords[num + num4] = Randomize255State(array[num4], channel.FirstCodeWord / 12 + num4 + 1);
        }

        PushInputWord(channel, Randomize255State(channel.Input[channel.InputIndex], channel.CurrentLength / 12 + 1));
        IncrementProgress(channel, 12);
        channel.InputIndex++;
        return true;
    }

    private bool EncodeEdifactCodeword(DmtxChannel channel)
    {
        if (channel.EncScheme != DmtxScheme.DmtxSchemeEdifact)
        {
            throw new Exception("Invalid encoding scheme selected!");
        }

        byte b = channel.Input[channel.InputIndex];
        if (b < 32 || b > 94)
        {
            channel.Invalid = DmtxChannelStatus.DmtxChannelUnsupportedChar;
            return false;
        }

        PushInputWord(channel, (byte)(b & 0x3Fu));
        IncrementProgress(channel, 9);
        channel.InputIndex++;
        CheckForEndOfSymbolEdifact(channel);
        return true;
    }

    private void CheckForEndOfSymbolEdifact(DmtxChannel channel)
    {
        if (channel.InputIndex > channel.Input.Length)
        {
            throw new Exception("Input index out of range while encoding!");
        }

        int num = channel.Input.Length - channel.InputIndex;
        if (num > 4)
        {
            return;
        }

        int num2 = channel.CurrentLength / 12;
        DmtxSymbolSize sizeIdx = FindCorrectSymbolSize(num2, DmtxSymbolSize.DmtxSymbolSquareAuto);
        int num3 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, sizeIdx) - num2;
        if (channel.CurrentLength % 12 == 0 && (num3 == 1 || num3 == 2))
        {
            if (num > num3)
            {
                return;
            }

            ChangeEncScheme(channel, DmtxScheme.DmtxSchemeAscii, DmtxUnlatch.Implicit);
            for (int i = 0; i < num; i++)
            {
                if (!EncodeNextWord(channel, DmtxScheme.DmtxSchemeAscii))
                {
                    break;
                }

                if (channel.Invalid != 0)
                {
                    throw new Exception("Error checking for end of symbol edifact");
                }
            }
        }
        else if (num == 0)
        {
            ChangeEncScheme(channel, DmtxScheme.DmtxSchemeAscii, DmtxUnlatch.Explicit);
        }
    }

    private void PushInputWord(DmtxChannel channel, byte codeword)
    {
        if (channel.EncodedLength / 12 > 4674)
        {
            throw new Exception("Can't push input word, encoded length exceeds limits!");
        }

        switch (channel.EncScheme)
        {
            case DmtxScheme.DmtxSchemeAscii:
                channel.EncodedWords[channel.CurrentLength / 12] = codeword;
                channel.EncodedLength += 12;
                break;
            case DmtxScheme.DmtxSchemeC40:
                channel.EncodedWords[channel.EncodedLength / 12] = codeword;
                channel.EncodedLength += 12;
                break;
            case DmtxScheme.DmtxSchemeText:
                channel.EncodedWords[channel.EncodedLength / 12] = codeword;
                channel.EncodedLength += 12;
                break;
            case DmtxScheme.DmtxSchemeX12:
                channel.EncodedWords[channel.EncodedLength / 12] = codeword;
                channel.EncodedLength += 12;
                break;
            case DmtxScheme.DmtxSchemeEdifact:
                {
                    int num = channel.CurrentLength % 4;
                    int num2 = (channel.CurrentLength + 9) / 12 - num;
                    DmtxQuadruplet quadrupletValues = GetQuadrupletValues(channel.EncodedWords[num2], channel.EncodedWords[num2 + 1], channel.EncodedWords[num2 + 2]);
                    quadrupletValues.Value[num] = codeword;
                    for (int i = num + 1; i < 4; i++)
                    {
                        quadrupletValues.Value[i] = 0;
                    }

                    switch (num)
                    {
                        case 3:
                            channel.EncodedWords[num2 + 2] = (byte)(((quadrupletValues.Value[2] & 3) << 6) | quadrupletValues.Value[3]);
                            break;
                        case 2:
                            channel.EncodedWords[num2 + 2] = (byte)(((quadrupletValues.Value[2] & 3) << 6) | quadrupletValues.Value[3]);
                            break;
                        case 1:
                            channel.EncodedWords[num2 + 1] = (byte)(((quadrupletValues.Value[1] & 0xF) << 4) | (quadrupletValues.Value[2] >> 2));
                            break;
                        case 0:
                            channel.EncodedWords[num2] = (byte)((quadrupletValues.Value[0] << 2) | (quadrupletValues.Value[1] >> 4));
                            break;
                    }

                    channel.EncodedLength += 9;
                    break;
                }
            case DmtxScheme.DmtxSchemeBase256:
                channel.EncodedWords[channel.CurrentLength / 12] = codeword;
                channel.EncodedLength += 12;
                break;
        }
    }

    private bool EncodeTripletCodeword(DmtxChannel channel)
    {
        int[] array = new int[4];
        byte[] array2 = new byte[6];
        DmtxTriplet triplet = default(DmtxTriplet);
        if (channel.EncScheme != DmtxScheme.DmtxSchemeX12 && channel.EncScheme != DmtxScheme.DmtxSchemeText && channel.EncScheme != DmtxScheme.DmtxSchemeC40)
        {
            throw new Exception("Invalid encoding scheme selected!");
        }

        if (channel.CurrentLength > channel.EncodedLength)
        {
            throw new Exception("Encoding length out of range!");
        }

        if (channel.CurrentLength == channel.EncodedLength)
        {
            if (channel.CurrentLength % 12 != 0)
            {
                throw new Exception("Invalid encoding length!");
            }

            int inputIndex = channel.InputIndex;
            int num = 0;
            while (true)
            {
                if (num < 3 && inputIndex < channel.Input.Length)
                {
                    byte inputWord = channel.Input[inputIndex++];
                    int c40TextX12Words = GetC40TextX12Words(array, inputWord, channel.EncScheme);
                    if (c40TextX12Words == 0)
                    {
                        channel.Invalid = DmtxChannelStatus.DmtxChannelUnsupportedChar;
                        return false;
                    }

                    for (int i = 0; i < c40TextX12Words; i++)
                    {
                        array2[num++] = (byte)array[i];
                    }

                    continue;
                }

                triplet.Value[0] = array2[0];
                triplet.Value[1] = array2[1];
                triplet.Value[2] = array2[2];
                if (num >= 3)
                {
                    PushTriplet(channel, triplet);
                    array2[0] = array2[3];
                    array2[1] = array2[4];
                    array2[2] = array2[5];
                    num -= 3;
                }

                if (inputIndex == channel.Input.Length)
                {
                    while (channel.CurrentLength < channel.EncodedLength)
                    {
                        IncrementProgress(channel, 8);
                        channel.InputIndex++;
                    }

                    if (channel.CurrentLength == channel.EncodedLength + 8)
                    {
                        channel.CurrentLength = channel.EncodedLength;
                        channel.InputIndex--;
                    }

                    if (channel.Input.Length < channel.InputIndex)
                    {
                        throw new Exception("Channel input index exceeds range!");
                    }

                    int inputCount = channel.Input.Length - channel.InputIndex;
                    if (ProcessEndOfSymbolTriplet(channel, triplet, num, inputCount))
                    {
                        break;
                    }

                    return false;
                }

                if (num == 0)
                {
                    break;
                }
            }
        }

        if (channel.CurrentLength < channel.EncodedLength)
        {
            IncrementProgress(channel, 8);
            channel.InputIndex++;
        }

        return true;
    }

    private int GetC40TextX12Words(int[] outputWords, byte inputWord, DmtxScheme encScheme)
    {
        if (encScheme != DmtxScheme.DmtxSchemeX12 && encScheme != DmtxScheme.DmtxSchemeText && encScheme != DmtxScheme.DmtxSchemeC40)
        {
            throw new Exception("Invalid encoding scheme selected!");
        }

        int result = 0;
        if (inputWord > 127)
        {
            if (encScheme == DmtxScheme.DmtxSchemeX12)
            {
                return 0;
            }

            outputWords[result++] = DmtxConstants.DmtxCharTripletShift2;
            outputWords[result++] = 30;
            inputWord -= 128;
        }

        if (encScheme == DmtxScheme.DmtxSchemeX12)
        {
            switch (inputWord)
            {
                case 13:
                    outputWords[result++] = 0;
                    break;
                case 42:
                    outputWords[result++] = 1;
                    break;
                case 62:
                    outputWords[result++] = 2;
                    break;
                case 32:
                    outputWords[result++] = 3;
                    break;
                case 48:
                case 49:
                case 50:
                case 51:
                case 52:
                case 53:
                case 54:
                case 55:
                case 56:
                case 57:
                    outputWords[result++] = inputWord - 44;
                    break;
                default:
                    if (inputWord >= 65 && inputWord <= 90)
                    {
                        outputWords[result++] = inputWord - 51;
                    }

                    break;
            }
        }
        else if (inputWord <= 31)
        {
            outputWords[result++] = DmtxConstants.DmtxCharTripletShift1;
            outputWords[result++] = inputWord;
        }
        else if (inputWord == 32)
        {
            outputWords[result++] = 3;
        }
        else if (inputWord <= 47)
        {
            outputWords[result++] = DmtxConstants.DmtxCharTripletShift2;
            outputWords[result++] = inputWord - 33;
        }
        else if (inputWord <= 57)
        {
            outputWords[result++] = inputWord - 44;
        }
        else if (inputWord <= 64)
        {
            outputWords[result++] = DmtxConstants.DmtxCharTripletShift2;
            outputWords[result++] = inputWord - 43;
        }
        else if (inputWord <= 90 && encScheme == DmtxScheme.DmtxSchemeC40)
        {
            outputWords[result++] = inputWord - 51;
        }
        else if (inputWord <= 90 && encScheme == DmtxScheme.DmtxSchemeText)
        {
            outputWords[result++] = DmtxConstants.DmtxCharTripletShift3;
            outputWords[result++] = inputWord - 64;
        }
        else if (inputWord <= 95)
        {
            outputWords[result++] = DmtxConstants.DmtxCharTripletShift2;
            outputWords[result++] = inputWord - 69;
        }
        else if (inputWord == 96 && encScheme == DmtxScheme.DmtxSchemeText)
        {
            outputWords[result++] = DmtxConstants.DmtxCharTripletShift3;
            outputWords[result++] = 0;
        }
        else if (inputWord <= 122 && encScheme == DmtxScheme.DmtxSchemeText)
        {
            outputWords[result++] = inputWord - 83;
        }
        else if (inputWord <= 127)
        {
            outputWords[result++] = DmtxConstants.DmtxCharTripletShift3;
            outputWords[result++] = inputWord - 96;
        }

        return result;
    }

    private bool ProcessEndOfSymbolTriplet(DmtxChannel channel, DmtxTriplet triplet, int tripletCount, int inputCount)
    {
        if (channel.CurrentLength % 12 != 0)
        {
            throw new Exception("Invalid current length for encoding!");
        }

        int num = tripletCount - inputCount;
        int num2 = channel.CurrentLength / 12;
        DmtxSymbolSize dmtxSymbolSize = FindCorrectSymbolSize(num2 + ((inputCount == 3) ? 2 : inputCount), _sizeIdxRequest);
        if (dmtxSymbolSize == DmtxSymbolSize.DmtxSymbolShapeAuto)
        {
            return false;
        }

        int num3 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, dmtxSymbolSize) - num2;
        if (inputCount == 1 && num3 == 1)
        {
            ChangeEncScheme(channel, DmtxScheme.DmtxSchemeAscii, DmtxUnlatch.Implicit);
            if (!EncodeNextWord(channel, DmtxScheme.DmtxSchemeAscii))
            {
                return false;
            }

            if (channel.Invalid != 0 || channel.InputIndex != channel.Input.Length)
            {
                throw new Exception("Error processing end of symbol triplet!");
            }
        }
        else if (num3 == 2)
        {
            switch (tripletCount)
            {
                case 3:
                    PushTriplet(channel, triplet);
                    IncrementProgress(channel, 24);
                    channel.EncScheme = DmtxScheme.DmtxSchemeAscii;
                    channel.InputIndex += 3;
                    channel.InputIndex -= num;
                    break;
                case 2:
                    triplet.Value[2] = 0;
                    PushTriplet(channel, triplet);
                    IncrementProgress(channel, 24);
                    channel.EncScheme = DmtxScheme.DmtxSchemeAscii;
                    channel.InputIndex += 2;
                    channel.InputIndex -= num;
                    break;
                case 1:
                    ChangeEncScheme(channel, DmtxScheme.DmtxSchemeAscii, DmtxUnlatch.Explicit);
                    if (!EncodeNextWord(channel, DmtxScheme.DmtxSchemeAscii))
                    {
                        return false;
                    }

                    if (channel.Invalid != 0)
                    {
                        throw new Exception("Error processing end of symbol triplet!");
                    }

                    break;
            }
        }
        else
        {
            num2 = channel.CurrentLength / 12;
            num3 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, dmtxSymbolSize) - num2;
            if (num3 > 0)
            {
                ChangeEncScheme(channel, DmtxScheme.DmtxSchemeAscii, DmtxUnlatch.Explicit);
                while (channel.InputIndex < channel.Input.Length)
                {
                    if (!EncodeNextWord(channel, DmtxScheme.DmtxSchemeAscii))
                    {
                        return false;
                    }

                    if (channel.Invalid != 0)
                    {
                        throw new Exception("Error processing end of symbol triplet!");
                    }
                }
            }
        }

        if (channel.InputIndex != channel.Input.Length)
        {
            throw new Exception("Could not fully process end of symbol triplet!");
        }

        return true;
    }

    private void PushTriplet(DmtxChannel channel, DmtxTriplet triplet)
    {
        int num = 1600 * triplet.Value[0] + 40 * triplet.Value[1] + triplet.Value[2] + 1;
        PushInputWord(channel, (byte)(num / 256));
        PushInputWord(channel, (byte)(num % 256));
    }

    private bool EncodeAsciiCodeword(DmtxChannel channel)
    {
        if (channel.EncScheme != 0)
        {
            throw new Exception("Invalid encoding scheme selected!");
        }

        byte b = channel.Input[channel.InputIndex];
        if (IsDigit(b) && channel.CurrentLength >= channel.FirstCodeWord + 12)
        {
            int num = (channel.CurrentLength - 12) / 12;
            byte b2 = (byte)(channel.EncodedWords[num] - 1);
            if (((num > channel.FirstCodeWord / 12) ? channel.EncodedWords[num - 1] : 0) != 235 && IsDigit(b2))
            {
                channel.EncodedWords[num] = (byte)(10 * (b2 - 48) + (b - 48) + 130);
                channel.InputIndex++;
                return true;
            }
        }

        if (b == DmtxConstants.DmtxCharFNC1)
        {
            PushInputWord(channel, DmtxConstants.DmtxCharFNC1);
            IncrementProgress(channel, 12);
            channel.InputIndex++;
            return true;
        }

        if (b >= 128)
        {
            PushInputWord(channel, DmtxConstants.DmtxCharAsciiUpperShift);
            IncrementProgress(channel, 12);
            b -= 128;
        }

        PushInputWord(channel, (byte)(b + 1));
        IncrementProgress(channel, 12);
        channel.InputIndex++;
        return true;
    }

    private bool IsDigit(byte inputValue)
    {
        if (inputValue >= 48)
        {
            return inputValue <= 57;
        }

        return false;
    }

    private void ChangeEncScheme(DmtxChannel channel, DmtxScheme targetScheme, DmtxUnlatch unlatchType)
    {
        if (channel.EncScheme == targetScheme)
        {
            throw new Exception("Target scheme already equals channel scheme, cannot be changed!");
        }

        switch (channel.EncScheme)
        {
            case DmtxScheme.DmtxSchemeAscii:
                if (channel.CurrentLength % 12 != 0)
                {
                    throw new Exception("Invalid current length detected encoding ascii code");
                }

                break;
            case DmtxScheme.DmtxSchemeC40:
            case DmtxScheme.DmtxSchemeText:
            case DmtxScheme.DmtxSchemeX12:
                if (channel.CurrentLength % 12 != 0)
                {
                    channel.Invalid = DmtxChannelStatus.DmtxChannelCannotUnlatch;
                    return;
                }

                if (channel.CurrentLength != channel.EncodedLength)
                {
                    channel.Invalid = DmtxChannelStatus.DmtxChannelCannotUnlatch;
                    return;
                }

                if (unlatchType == DmtxUnlatch.Explicit)
                {
                    PushInputWord(channel, (byte)DmtxConstants.DmtxCharTripletUnlatch);
                    IncrementProgress(channel, 12);
                }

                break;
            case DmtxScheme.DmtxSchemeEdifact:
                {
                    if (channel.CurrentLength % 3 != 0)
                    {
                        throw new Exception("Error changing encryption scheme, current length is invalid!");
                    }

                    if (unlatchType == DmtxUnlatch.Explicit)
                    {
                        PushInputWord(channel, (byte)DmtxConstants.DmtxCharEdifactUnlatch);
                        IncrementProgress(channel, 9);
                    }

                    int num = channel.CurrentLength % 4 * 3;
                    channel.CurrentLength += num;
                    channel.EncodedLength += num;
                    break;
                }
        }

        channel.EncScheme = DmtxScheme.DmtxSchemeAscii;
        switch (targetScheme)
        {
            case DmtxScheme.DmtxSchemeC40:
                PushInputWord(channel, DmtxConstants.DmtxCharC40Latch);
                IncrementProgress(channel, 12);
                break;
            case DmtxScheme.DmtxSchemeText:
                PushInputWord(channel, DmtxConstants.DmtxCharTextLatch);
                IncrementProgress(channel, 12);
                break;
            case DmtxScheme.DmtxSchemeX12:
                PushInputWord(channel, DmtxConstants.DmtxCharX12Latch);
                IncrementProgress(channel, 12);
                break;
            case DmtxScheme.DmtxSchemeEdifact:
                PushInputWord(channel, DmtxConstants.DmtxCharEdifactLatch);
                IncrementProgress(channel, 12);
                break;
            case DmtxScheme.DmtxSchemeBase256:
                PushInputWord(channel, DmtxConstants.DmtxCharBase256Latch);
                IncrementProgress(channel, 12);
                PushInputWord(channel, Randomize255State(0, 2));
                IncrementProgress(channel, 12);
                break;
        }

        channel.EncScheme = targetScheme;
        channel.FirstCodeWord = channel.CurrentLength - 12;
        if (channel.FirstCodeWord % 12 != 0)
        {
            throw new Exception("Error while changin encoding scheme, invalid first code word!");
        }
    }

    private byte Randomize255State(byte codewordValue, int codewordPosition)
    {
        int num = 149 * codewordPosition % 255 + 1;
        int num2 = codewordValue + num;
        return (byte)((num2 <= 255) ? num2 : (num2 - 256));
    }

    private void IncrementProgress(DmtxChannel channel, int encodedUnits)
    {
        if (channel.EncScheme == DmtxScheme.DmtxSchemeC40 || channel.EncScheme == DmtxScheme.DmtxSchemeText)
        {
            int num = channel.CurrentLength % 6 / 2;
            int num2 = channel.CurrentLength / 12 - (num >> 1);
            if (GetTripletValues(channel.EncodedWords[num2], channel.EncodedWords[num2 + 1]).Value[num] <= 2)
            {
                channel.CurrentLength += 8;
            }
        }

        channel.CurrentLength += encodedUnits;
    }

    private static DmtxTriplet GetTripletValues(byte cw1, byte cw2)
    {
        DmtxTriplet result = default(DmtxTriplet);
        int num = (cw1 << 8) | cw2;
        result.Value[0] = (byte)((num - 1) / 1600);
        result.Value[1] = (byte)((num - 1) / 40 % 40);
        result.Value[2] = (byte)((num - 1) % 40);
        return result;
    }

    private DmtxQuadruplet GetQuadrupletValues(byte cw1, byte cw2, byte cw3)
    {
        DmtxQuadruplet result = default(DmtxQuadruplet);
        result.Value[0] = (byte)(cw1 >> 2);
        result.Value[1] = (byte)(((cw1 & 3) << 4) | ((cw2 & 0xF0) >> 4));
        result.Value[2] = (byte)(((cw2 & 0xF) << 2) | ((cw3 & 0xC0) >> 6));
        result.Value[3] = (byte)(cw3 & 0x3Fu);
        return result;
    }

    private static void InitChannel(DmtxChannel channel, byte[] codewords)
    {
        channel.EncScheme = DmtxScheme.DmtxSchemeAscii;
        channel.Invalid = DmtxChannelStatus.DmtxChannelValid;
        channel.InputIndex = 0;
        channel.Input = codewords;
    }
} 