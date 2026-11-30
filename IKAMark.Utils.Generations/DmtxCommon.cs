 

using System;

namespace DataMatrixGenerator.NetCore;

internal static class DmtxCommon
{
    internal static void GenReedSolEcc(DmtxMessage message, DmtxSymbolSize sizeIdx)
    {
        byte[] array = new byte[69];
        byte[] array2 = new byte[68];
        int symbolAttribute = GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, sizeIdx);
        int symbolAttribute2 = GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolErrorWords, sizeIdx);
        int num = symbolAttribute + symbolAttribute2;
        int symbolAttribute3 = GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribBlockErrorWords, sizeIdx);
        int symbolAttribute4 = GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribInterleavedBlocks, sizeIdx);
        if (symbolAttribute3 != symbolAttribute2 / symbolAttribute4)
        {
            throw new Exception("Error generation reed solomon error correction");
        }

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = 1;
        }

        for (int j = 1; j <= symbolAttribute3; j++)
        {
            for (int num2 = j - 1; num2 >= 0; num2--)
            {
                array[num2] = GfDoublify(array[num2], j);
                if (num2 > 0)
                {
                    array[num2] = GfSum(array[num2], array[num2 - 1]);
                }
            }
        }

        for (int k = 0; k < symbolAttribute4; k++)
        {
            for (int l = 0; l < array2.Length; l++)
            {
                array2[l] = 0;
            }

            for (int m = k; m < symbolAttribute; m += symbolAttribute4)
            {
                int b = GfSum(array2[symbolAttribute3 - 1], message.Code[m]);
                for (int num3 = symbolAttribute3 - 1; num3 > 0; num3--)
                {
                    array2[num3] = GfSum(array2[num3 - 1], GfProduct(array[num3], b));
                }

                array2[0] = GfProduct(array[0], b);
            }

            int blockDataSize = GetBlockDataSize(sizeIdx, k);
            int num4 = symbolAttribute3;
            for (int n = k + symbolAttribute4 * blockDataSize; n < num; n += symbolAttribute4)
            {
                message.Code[n] = array2[--num4];
            }

            if (num4 != 0)
            {
                throw new Exception("Error generation error correction code!");
            }
        }
    }

    private static byte GfProduct(byte a, int b)
    {
        if (a == 0 || b == 0)
        {
            return 0;
        }

        return (byte)DmtxConstants.aLogVal[(DmtxConstants.logVal[a] + DmtxConstants.logVal[b]) % 255];
    }

    private static byte GfSum(byte a, byte b)
    {
        return (byte)(a ^ b);
    }

    private static byte GfDoublify(byte a, int b)
    {
        if (a == 0)
        {
            return 0;
        }

        if (b == 0)
        {
            return a;
        }

        return (byte)DmtxConstants.aLogVal[(DmtxConstants.logVal[a] + b) % 255];
    }

    internal static int GetSymbolAttribute(DmtxSymAttribute attribute, DmtxSymbolSize sizeIdx)
    {
        if (sizeIdx < DmtxSymbolSize.DmtxSymbol10x10 || (int)sizeIdx >= DmtxConstants.DmtxSymbolSquareCount + DmtxConstants.DmtxSymbolRectCount)
        {
            return DmtxConstants.DmtxUndefined;
        }

        switch (attribute)
        {
            case DmtxSymAttribute.DmtxSymAttribSymbolRows:
                return DmtxConstants.SymbolRows[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribSymbolCols:
                return DmtxConstants.SymbolCols[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribDataRegionRows:
                return DmtxConstants.DataRegionRows[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribDataRegionCols:
                return DmtxConstants.DataRegionCols[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribHorizDataRegions:
                return DmtxConstants.HorizDataRegions[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribVertDataRegions:
                if ((int)sizeIdx >= DmtxConstants.DmtxSymbolSquareCount)
                {
                    return 1;
                }

                return DmtxConstants.HorizDataRegions[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribMappingMatrixRows:
                return DmtxConstants.DataRegionRows[(int)sizeIdx] * GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribVertDataRegions, sizeIdx);
            case DmtxSymAttribute.DmtxSymAttribMappingMatrixCols:
                return DmtxConstants.DataRegionCols[(int)sizeIdx] * DmtxConstants.HorizDataRegions[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribInterleavedBlocks:
                return DmtxConstants.InterleavedBlocks[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribBlockErrorWords:
                return DmtxConstants.BlockErrorWords[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribBlockMaxCorrectable:
                return DmtxConstants.BlockMaxCorrectable[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribSymbolDataWords:
                return DmtxConstants.SymbolDataWords[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribSymbolErrorWords:
                return DmtxConstants.BlockErrorWords[(int)sizeIdx] * DmtxConstants.InterleavedBlocks[(int)sizeIdx];
            case DmtxSymAttribute.DmtxSymAttribSymbolMaxCorrectable:
                return DmtxConstants.BlockMaxCorrectable[(int)sizeIdx] * DmtxConstants.InterleavedBlocks[(int)sizeIdx];
            default:
                return DmtxConstants.DmtxUndefined;
        }
    }

    internal static int GetBlockDataSize(DmtxSymbolSize sizeIdx, int blockIdx)
    {
        int symbolAttribute = GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, sizeIdx);
        int symbolAttribute2 = GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribInterleavedBlocks, sizeIdx);
        int num = symbolAttribute / symbolAttribute2;
        if (symbolAttribute < 1 || symbolAttribute2 < 1)
        {
            return DmtxConstants.DmtxUndefined;
        }

        if (sizeIdx != DmtxSymbolSize.DmtxSymbol144x144 || blockIdx >= 8)
        {
            return num;
        }

        return num + 1;
    }

    internal static DmtxSymbolSize FindCorrectSymbolSize(int dataWords, DmtxSymbolSize sizeIdxRequest)
    {
        if (dataWords <= 0)
        {
            return DmtxSymbolSize.DmtxSymbolShapeAuto;
        }

        DmtxSymbolSize dmtxSymbolSize3;
        if (sizeIdxRequest == DmtxSymbolSize.DmtxSymbolSquareAuto || sizeIdxRequest == DmtxSymbolSize.DmtxSymbolRectAuto)
        {
            DmtxSymbolSize dmtxSymbolSize;
            DmtxSymbolSize dmtxSymbolSize2;
            if (sizeIdxRequest == DmtxSymbolSize.DmtxSymbolSquareAuto)
            {
                dmtxSymbolSize = DmtxSymbolSize.DmtxSymbol10x10;
                dmtxSymbolSize2 = (DmtxSymbolSize)DmtxConstants.DmtxSymbolSquareCount;
            }
            else
            {
                dmtxSymbolSize = (DmtxSymbolSize)DmtxConstants.DmtxSymbolSquareCount;
                dmtxSymbolSize2 = (DmtxSymbolSize)(DmtxConstants.DmtxSymbolSquareCount + DmtxConstants.DmtxSymbolRectCount);
            }

            for (dmtxSymbolSize3 = dmtxSymbolSize; dmtxSymbolSize3 < dmtxSymbolSize2 && GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, dmtxSymbolSize3) < dataWords; dmtxSymbolSize3++)
            {
            }

            if (dmtxSymbolSize3 == dmtxSymbolSize2)
            {
                return DmtxSymbolSize.DmtxSymbolShapeAuto;
            }
        }
        else
        {
            dmtxSymbolSize3 = sizeIdxRequest;
        }

        if (dataWords > GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolDataWords, dmtxSymbolSize3))
        {
            return DmtxSymbolSize.DmtxSymbolShapeAuto;
        }

        return dmtxSymbolSize3;
    }

    internal static int GetBitsPerPixel(DmtxPackOrder pack)
    {
        switch (pack)
        {
            case DmtxPackOrder.DmtxPack1bppK:
                return 1;
            case DmtxPackOrder.DmtxPack8bppK:
                return 8;
            case DmtxPackOrder.DmtxPack16bppRGB:
            case DmtxPackOrder.DmtxPack16bppRGBX:
            case DmtxPackOrder.DmtxPack16bppXRGB:
            case DmtxPackOrder.DmtxPack16bppBGR:
            case DmtxPackOrder.DmtxPack16bppBGRX:
            case DmtxPackOrder.DmtxPack16bppXBGR:
            case DmtxPackOrder.DmtxPack16bppYCbCr:
                return 16;
            case DmtxPackOrder.DmtxPack24bppRGB:
            case DmtxPackOrder.DmtxPack24bppBGR:
            case DmtxPackOrder.DmtxPack24bppYCbCr:
                return 24;
            case DmtxPackOrder.DmtxPack32bppRGBX:
            case DmtxPackOrder.DmtxPack32bppXRGB:
            case DmtxPackOrder.DmtxPack32bppBGRX:
            case DmtxPackOrder.DmtxPack32bppXBGR:
            case DmtxPackOrder.DmtxPack32bppCMYK:
                return 32;
            default:
                return DmtxConstants.DmtxUndefined;
        }
    }

    internal static T Min<T>(T x, T y) where T : IComparable<T>
    {
        if (x.CompareTo(y) >= 0)
        {
            return y;
        }

        return x;
    }

    internal static T Max<T>(T x, T y) where T : IComparable<T>
    {
        if (x.CompareTo(y) >= 0)
        {
            return x;
        }

        return y;
    }

    internal static bool DecodeCheckErrors(byte[] code, int codeIndex, DmtxSymbolSize sizeIdx, int fix)
    {
        byte[] array = new byte[255];
        int symbolAttribute = GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribInterleavedBlocks, sizeIdx);
        int symbolAttribute2 = GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribBlockErrorWords, sizeIdx);
        int num = 0;
        for (int i = 0; i < symbolAttribute; i++)
        {
            int num2 = symbolAttribute2 + GetBlockDataSize(sizeIdx, i);
            for (int j = 0; j < num2; j++)
            {
                array[j] = code[j * symbolAttribute + i];
            }

            num = num;
            for (int j = 0; j < num2; j++)
            {
                code[j * symbolAttribute + i] = array[j];
            }
        }

        if (fix != DmtxConstants.DmtxUndefined && fix >= 0 && fix < num)
        {
            return false;
        }

        return true;
    }

    internal static double RightAngleTrueness(DmtxVector2 c0, DmtxVector2 c1, DmtxVector2 c2, double angle)
    {
        DmtxVector2 dmtxVector = c0 - c1;
        DmtxVector2 dmtxVector2 = c2 - c1;
        dmtxVector.Norm();
        dmtxVector2.Norm();
        DmtxMatrix3 dmtxMatrix = DmtxMatrix3.Rotate(angle);
        dmtxVector2 *= dmtxMatrix;
        return dmtxVector.Dot(dmtxVector2);
    }
} 