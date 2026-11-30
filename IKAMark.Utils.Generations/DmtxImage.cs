 
using System;

namespace DataMatrixGenerator.NetCore;

internal class DmtxImage
{
    private int _rowPadBytes;

    internal int Width { get; set; }

    internal int Height { get; set; }

    internal DmtxPackOrder PixelPacking { get; set; }

    internal int BitsPerPixel { get; set; }

    internal int BytesPerPixel { get; set; }

    internal int RowPadBytes
    {
        get
        {
            return _rowPadBytes;
        }
        set
        {
            _rowPadBytes = value;
            RowSizeBytes = Width * (BitsPerPixel / 8) + _rowPadBytes;
        }
    }

    internal int RowSizeBytes { get; set; }

    internal DmtxFlip ImageFlip { get; set; }

    internal int ChannelCount { get; set; }

    internal int[] ChannelStart { get; set; }

    internal int[] BitsPerChannel { get; set; }

    internal byte[] Pxl { get; set; }

    internal DmtxImage(byte[] pxl, int width, int height, DmtxPackOrder pack)
    {
        BitsPerChannel = new int[4];
        ChannelStart = new int[4];
        if (pxl == null || width < 1 || height < 1)
        {
            throw new ArgumentException("Cannot create image of size null");
        }

        Pxl = pxl;
        Width = width;
        Height = height;
        PixelPacking = pack;
        BitsPerPixel = DmtxCommon.GetBitsPerPixel(pack);
        BytesPerPixel = BitsPerPixel / 8;
        _rowPadBytes = 0;
        RowSizeBytes = Width * BytesPerPixel + _rowPadBytes;
        ImageFlip = DmtxFlip.DmtxFlipNone;
        ChannelCount = 0;
        switch (pack)
        {
            case DmtxPackOrder.DmtxPack1bppK:
                throw new ArgumentException("Cannot create image: not supported pack order!");
            case DmtxPackOrder.DmtxPack8bppK:
                SetChannel(0, 8);
                break;
            case DmtxPackOrder.DmtxPack16bppRGB:
            case DmtxPackOrder.DmtxPack16bppBGR:
            case DmtxPackOrder.DmtxPack16bppYCbCr:
                SetChannel(0, 5);
                SetChannel(5, 5);
                SetChannel(10, 5);
                break;
            case DmtxPackOrder.DmtxPack24bppRGB:
            case DmtxPackOrder.DmtxPack24bppBGR:
            case DmtxPackOrder.DmtxPack24bppYCbCr:
            case DmtxPackOrder.DmtxPack32bppRGBX:
            case DmtxPackOrder.DmtxPack32bppBGRX:
                SetChannel(0, 8);
                SetChannel(8, 8);
                SetChannel(16, 8);
                break;
            case DmtxPackOrder.DmtxPack16bppRGBX:
            case DmtxPackOrder.DmtxPack16bppBGRX:
                SetChannel(0, 5);
                SetChannel(5, 5);
                SetChannel(10, 5);
                break;
            case DmtxPackOrder.DmtxPack16bppXRGB:
            case DmtxPackOrder.DmtxPack16bppXBGR:
                SetChannel(1, 5);
                SetChannel(6, 5);
                SetChannel(11, 5);
                break;
            case DmtxPackOrder.DmtxPack32bppXRGB:
            case DmtxPackOrder.DmtxPack32bppXBGR:
                SetChannel(8, 8);
                SetChannel(16, 8);
                SetChannel(24, 8);
                break;
            case DmtxPackOrder.DmtxPack32bppCMYK:
                SetChannel(0, 8);
                SetChannel(8, 8);
                SetChannel(16, 8);
                SetChannel(24, 8);
                break;
            default:
                throw new ArgumentException("Cannot create image: Invalid Pack Order");
            case DmtxPackOrder.DmtxPackCustom:
                break;
        }
    }

    internal bool SetChannel(int channelStart, int bitsPerChannel)
    {
        if (ChannelCount >= 4)
        {
            return false;
        }

        BitsPerChannel[ChannelCount] = bitsPerChannel;
        ChannelStart[ChannelCount] = channelStart;
        ChannelCount++;
        return true;
    }

    internal int GetByteOffset(int x, int y)
    {
        if (ImageFlip == DmtxFlip.DmtxFlipX)
        {
            throw new ArgumentException("DmtxFlipX is not an option!");
        }

        if (!ContainsInt(0, x, y))
        {
            return DmtxConstants.DmtxUndefined;
        }

        if (ImageFlip == DmtxFlip.DmtxFlipY)
        {
            return y * RowSizeBytes + x * BytesPerPixel;
        }

        return (Height - y - 1) * RowSizeBytes + x * BytesPerPixel;
    }

    internal bool GetPixelValue(int x, int y, int channel, ref int value)
    {
        if (channel >= ChannelCount)
        {
            throw new ArgumentException("Channel greater than channel count!");
        }

        int byteOffset = GetByteOffset(x, y);
        if (byteOffset == DmtxConstants.DmtxUndefined)
        {
            return false;
        }

        int num = BitsPerChannel[channel];
        if (num != 1 && num != 5 && num == 8)
        {
            if (ChannelStart[channel] % 8 != 0 || BitsPerPixel % 8 != 0)
            {
                throw new Exception("Error getting pixel value");
            }

            value = Pxl[byteOffset + channel];
        }

        return true;
    }

    internal bool SetPixelValue(int x, int y, int channel, byte value)
    {
        if (channel >= ChannelCount)
        {
            throw new ArgumentException("Channel greater than channel count!");
        }

        int byteOffset = GetByteOffset(x, y);
        if (byteOffset == DmtxConstants.DmtxUndefined)
        {
            return false;
        }

        int num = BitsPerChannel[channel];
        if (num != 1 && num != 5 && num == 8)
        {
            if (ChannelStart[channel] % 8 != 0 || BitsPerPixel % 8 != 0)
            {
                throw new Exception("Error getting pixel value");
            }

            Pxl[byteOffset + channel] = value;
        }

        return true;
    }

    internal bool ContainsInt(int margin, int x, int y)
    {
        if (x - margin >= 0 && x + margin < Width && y - margin >= 0 && y + margin < Height)
        {
            return true;
        }

        return false;
    }

    internal bool ContainsFloat(double x, double y)
    {
        if (x >= 0.0 && x < (double)Width && y >= 0.0 && y < (double)Height)
        {
            return true;
        }

        return false;
    }
} 