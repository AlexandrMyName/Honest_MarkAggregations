 

using Microsoft.VisualBasic;
using System;

namespace DataMatrixGenerator.NetCore;

internal class DmtxMessage
{
    private int _outputIdx;

    internal int PadCount { get; set; }

    internal byte[] Array { get; set; }

    internal byte[] Code { get; set; }

    internal byte[] Output { get; set; }

    internal int ArraySize => Array.Length;

    internal int CodeSize => Code.Length;

    internal int OutputSize => Output.Length;

    internal DmtxMessage(DmtxSymbolSize sizeIdx, DmtxFormat symbolFormat)
    {
        if (symbolFormat != 0 && symbolFormat != DmtxFormat.Mosaic)
        {
            throw new ArgumentException("Only DmtxFormats Matrix and Mosaic are currently supported");
        }

        int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixRows, sizeIdx);
        int symbolAttribute2 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixCols, sizeIdx);
        Array = new byte[symbolAttribute2 * symbolAttribute];
        int num = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, sizeIdx) + DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolErrorWords, sizeIdx);
        Code = new byte[num];
        Output = new byte[10 * num];
    }

    internal void DecodeDataStream(DmtxSymbolSize sizeIdx, byte[] outputStart)
    {
        bool flag = false;
        Output = outputStart ?? Output;
        _outputIdx = 0;
        byte[] code = Code;
        int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, sizeIdx);
        if (code[0] == DmtxConstants.DmtxChar05Macro || code[0] == DmtxConstants.DmtxChar06Macro)
        {
            PushOutputMacroHeader(code[0]);
            flag = true;
        }

        int num = 0;
        while (num < symbolAttribute)
        {
            DmtxScheme encodationScheme = GetEncodationScheme(Code[num]);
            if (encodationScheme != 0)
            {
                num++;
            }

            switch (encodationScheme)
            {
                case DmtxScheme.DmtxSchemeAscii:
                    num = DecodeSchemeAscii(num, symbolAttribute);
                    break;
                case DmtxScheme.DmtxSchemeC40:
                case DmtxScheme.DmtxSchemeText:
                    num = DecodeSchemeC40Text(num, symbolAttribute, encodationScheme);
                    break;
                case DmtxScheme.DmtxSchemeX12:
                    num = DecodeSchemeX12(num, symbolAttribute);
                    break;
                case DmtxScheme.DmtxSchemeEdifact:
                    num = DecodeSchemeEdifact(num, symbolAttribute);
                    break;
                case DmtxScheme.DmtxSchemeBase256:
                    num = DecodeSchemeBase256(num, symbolAttribute);
                    break;
            }
        }

        if (flag)
        {
            PushOutputMacroTrailer();
        }
    }

    private void PushOutputMacroHeader(byte macroType)
    {
        PushOutputWord(91);
        PushOutputWord(41);
        PushOutputWord(62);
        PushOutputWord(30);
        PushOutputWord(48);
        if (macroType == DmtxConstants.DmtxChar05Macro)
        {
            PushOutputWord(53);
        }
        else
        {
            if (macroType != DmtxConstants.DmtxChar06Macro)
            {
                throw new ArgumentException("Macro Header only supported for char05 and char06");
            }

            PushOutputWord(54);
        }

        PushOutputWord(29);
    }

    private void PushOutputMacroTrailer()
    {
        PushOutputWord(30);
        PushOutputWord(4);
    }

    private void PushOutputWord(byte value)
    {
        Output[_outputIdx++] = value;
    }

    private static DmtxScheme GetEncodationScheme(byte val)
    {
        if (val == DmtxConstants.DmtxCharC40Latch)
        {
            return DmtxScheme.DmtxSchemeC40;
        }

        if (val == DmtxConstants.DmtxCharBase256Latch)
        {
            return DmtxScheme.DmtxSchemeBase256;
        }

        if (val == DmtxConstants.DmtxCharEdifactLatch)
        {
            return DmtxScheme.DmtxSchemeEdifact;
        }

        if (val == DmtxConstants.DmtxCharTextLatch)
        {
            return DmtxScheme.DmtxSchemeText;
        }

        if (val == DmtxConstants.DmtxCharX12Latch)
        {
            return DmtxScheme.DmtxSchemeX12;
        }

        return DmtxScheme.DmtxSchemeAscii;
    }

    private int DecodeSchemeAscii(int startIndex, int endIndex)
    {
        bool flag = false;
        while (startIndex < endIndex)
        {
            byte b = Code[startIndex];
            if (GetEncodationScheme(Code[startIndex]) != 0)
            {
                return startIndex;
            }

            startIndex++;
            if (flag)
            {
                PushOutputWord((byte)(b + 127));
                flag = false;
                continue;
            }

            if (b == DmtxConstants.DmtxCharAsciiUpperShift)
            {
                flag = true;
                continue;
            }

            if (b == DmtxConstants.DmtxCharAsciiPad)
            {
                PadCount = endIndex - startIndex;
                return endIndex;
            }

            if (b <= 128)
            {
                PushOutputWord((byte)(b - 1));
            }
            else if (b <= 229)
            {
                byte b2 = (byte)(b - 130);
                PushOutputWord((byte)(b2 / 10 + 48));
                PushOutputWord((byte)(b2 - b2 / 10 * 10 + 48));
            }
        }

        return startIndex;
    }

    private int DecodeSchemeC40Text(int startIndex, int endIndex, DmtxScheme encScheme)
    {
        int[] array = new int[3];
        C40TextState c40TextState = default(C40TextState);
        c40TextState.Shift = DmtxConstants.DmtxC40TextBasicSet;
        c40TextState.UpperShift = false;
        C40TextState state = c40TextState;
        if (encScheme != DmtxScheme.DmtxSchemeC40 && encScheme != DmtxScheme.DmtxSchemeText)
        {
            throw new ArgumentException("Invalid scheme selected for decodind!");
        }

        while (startIndex < endIndex)
        {
            int num = (Code[startIndex] << 8) | Code[startIndex + 1];
            array[0] = (num - 1) / 1600;
            array[1] = (num - 1) / 40 % 40;
            array[2] = (num - 1) % 40;
            startIndex += 2;
            for (int i = 0; i < 3; i++)
            {
                if (state.Shift == DmtxConstants.DmtxC40TextBasicSet)
                {
                    if (array[i] <= 2)
                    {
                        state.Shift = array[i] + 1;
                    }
                    else if (array[i] == 3)
                    {
                        PushOutputC40TextWord(ref state, 32);
                    }
                    else if (array[i] <= 13)
                    {
                        PushOutputC40TextWord(ref state, array[i] - 13 + 57);
                    }
                    else if (array[i] <= 39)
                    {
                        switch (encScheme)
                        {
                            case DmtxScheme.DmtxSchemeC40:
                                PushOutputC40TextWord(ref state, array[i] - 39 + 90);
                                break;
                            case DmtxScheme.DmtxSchemeText:
                                PushOutputC40TextWord(ref state, array[i] - 39 + 122);
                                break;
                        }
                    }
                }
                else if (state.Shift == DmtxConstants.DmtxC40TextShift1)
                {
                    PushOutputC40TextWord(ref state, array[i]);
                }
                else if (state.Shift == DmtxConstants.DmtxC40TextShift2)
                {
                    if (array[i] <= 14)
                    {
                        PushOutputC40TextWord(ref state, array[i] + 33);
                    }
                    else if (array[i] <= 21)
                    {
                        PushOutputC40TextWord(ref state, array[i] + 43);
                    }
                    else if (array[i] <= 26)
                    {
                        PushOutputC40TextWord(ref state, array[i] + 69);
                    }
                    else if (array[i] == 27)
                    {
                        PushOutputC40TextWord(ref state, 29);
                    }
                    else if (array[i] == 30)
                    {
                        state.UpperShift = true;
                        state.Shift = DmtxConstants.DmtxC40TextBasicSet;
                    }
                }
                else
                {
                    if (state.Shift != DmtxConstants.DmtxC40TextShift3)
                    {
                        continue;
                    }

                    switch (encScheme)
                    {
                        case DmtxScheme.DmtxSchemeC40:
                            PushOutputC40TextWord(ref state, array[i] + 96);
                            break;
                        case DmtxScheme.DmtxSchemeText:
                            if (array[i] == 0)
                            {
                                PushOutputC40TextWord(ref state, array[i] + 96);
                            }
                            else if (array[i] <= 26)
                            {
                                PushOutputC40TextWord(ref state, array[i] - 26 + 90);
                            }
                            else
                            {
                                PushOutputC40TextWord(ref state, array[i] - 31 + 127);
                            }

                            break;
                    }
                }
            }

            if (Code[startIndex] == DmtxConstants.DmtxCharTripletUnlatch)
            {
                return startIndex + 1;
            }

            if (endIndex - startIndex == 1)
            {
                return startIndex;
            }
        }

        return startIndex;
    }

    private void PushOutputC40TextWord(ref C40TextState state, int value)
    {
        if (value < 0 || value >= 256)
        {
            throw new ArgumentException("Invalid value: Exceeds range for conversion to byte");
        }

        Output[_outputIdx] = (byte)value;
        if (state.UpperShift)
        {
            if (value < 0 || value >= 256)
            {
                throw new ArgumentException("Invalid value: Exceeds range for conversion to upper case character");
            }

            Output[_outputIdx] += 128;
        }

        _outputIdx++;
        state.Shift = DmtxConstants.DmtxC40TextBasicSet;
        state.UpperShift = false;
    }

    private int DecodeSchemeX12(int startIndex, int endIndex)
    {
        int[] array = new int[3];
        while (startIndex < endIndex)
        {
            int num = (Code[startIndex] << 8) | Code[startIndex + 1];
            array[0] = (num - 1) / 1600;
            array[1] = (num - 1) / 40 % 40;
            array[2] = (num - 1) % 40;
            startIndex += 2;
            for (int i = 0; i < 3; i++)
            {
                if (array[i] == 0)
                {
                    PushOutputWord(13);
                }
                else if (array[i] == 1)
                {
                    PushOutputWord(42);
                }
                else if (array[i] == 2)
                {
                    PushOutputWord(62);
                }
                else if (array[i] == 3)
                {
                    PushOutputWord(32);
                }
                else if (array[i] <= 13)
                {
                    PushOutputWord((byte)(array[i] + 44));
                }
                else if (array[i] <= 90)
                {
                    PushOutputWord((byte)(array[i] + 51));
                }
            }

            if (Code[startIndex] == DmtxConstants.DmtxCharTripletUnlatch)
            {
                return startIndex + 1;
            }

            if (endIndex - startIndex == 1)
            {
                return startIndex;
            }
        }

        return startIndex;
    }

    private int DecodeSchemeEdifact(int startIndex, int endIndex)
    {
        byte[] array = new byte[4];
        while (startIndex < endIndex)
        {
            array[0] = (byte)((Code[startIndex] & 0xFC) >> 2);
            array[1] = (byte)(((Code[startIndex] & 3) << 4) | ((Code[startIndex + 1] & 0xF0) >> 4));
            array[2] = (byte)(((Code[startIndex + 1] & 0xF) << 2) | ((Code[startIndex + 2] & 0xC0) >> 6));
            array[3] = (byte)(Code[startIndex + 2] & 0x3Fu);
            for (int i = 0; i < 4; i++)
            {
                if (i < 3)
                {
                    startIndex++;
                }

                if (array[i] == DmtxConstants.DmtxCharEdifactUnlatch)
                {
                    if (Output[_outputIdx] != 0)
                    {
                        throw new Exception("Error decoding edifact scheme");
                    }

                    return startIndex;
                }

                PushOutputWord((byte)(array[i] ^ (((array[i] & 0x20) ^ 0x20) << 1)));
            }

            if (endIndex - startIndex < 3)
            {
                return startIndex;
            }
        }

        return startIndex;
    }

    private int DecodeSchemeBase256(int startIndex, int endIndex)
    {
        int num = startIndex + 1;
        int num2 = UnRandomize255State(Code[startIndex++], num++);
        int num3;
        if (num2 == 0)
        {
            num3 = endIndex;
        }
        else if (num2 <= 249)
        {
            num3 = startIndex + num2;
        }
        else
        {
            int num4 = UnRandomize255State(Code[startIndex++], num++);
            num3 = startIndex + (num2 - 249) * 250 + num4;
        }

        if (num3 > endIndex)
        {
            throw new Exception("Error decoding scheme base 256");
        }

        while (startIndex < num3)
        {
            PushOutputWord(UnRandomize255State(Code[startIndex++], num++));
        }

        return startIndex;
    }

    internal static byte UnRandomize255State(byte value, int idx)
    {
        int num = 149 * idx % 255 + 1;
        int num2 = value - num;
        if (num2 < 0)
        {
            num2 += 256;
        }

        if (num2 < 0 || num2 >= 256)
        {
            throw new Exception("Error unrandomizing 255 state");
        }

        return (byte)num2;
    }

    internal int SymbolModuleStatus(DmtxSymbolSize sizeIdx, int symbolRow, int symbolCol)
    {
        int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribDataRegionRows, sizeIdx);
        int symbolAttribute2 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribDataRegionCols, sizeIdx);
        int symbolAttribute3 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolRows, sizeIdx);
        int symbolAttribute4 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribMappingMatrixCols, sizeIdx);
        int num = symbolAttribute3 - symbolRow - 1;
        int num2 = num - 1 - 2 * (num / (symbolAttribute + 2));
        int num3 = symbolCol - 1 - 2 * (symbolCol / (symbolAttribute2 + 2));
        if (symbolRow % (symbolAttribute + 2) == 0 || symbolCol % (symbolAttribute2 + 2) == 0)
        {
            return DmtxConstants.DmtxModuleOnRGB | ((DmtxConstants.DmtxModuleData == 0) ? 1 : 0);
        }

        if ((symbolRow + 1) % (symbolAttribute + 2) == 0)
        {
            return (((symbolCol & 1) == 0) ? DmtxConstants.DmtxModuleOnRGB : 0) | ((DmtxConstants.DmtxModuleData == 0) ? 1 : 0);
        }

        if ((symbolCol + 1) % (symbolAttribute2 + 2) == 0)
        {
            return (((symbolRow & 1) == 0) ? DmtxConstants.DmtxModuleOnRGB : 0) | ((DmtxConstants.DmtxModuleData == 0) ? 1 : 0);
        }

        return Array[num2 * symbolAttribute4 + num3] | DmtxConstants.DmtxModuleData;
    }
} 