#region сборка DataMatrix.NetCore, Version=0.4.2.0, Culture=neutral, PublicKeyToken=null
// C:\Users\a.afonin\.nuget\packages\datamatrix.netcore\0.4.2\lib\net5.0\DataMatrix.NetCore.dll
// Decompiled with ICSharpCode.Decompiler 8.1.1.7464
#endregion
 
using System.Drawing; 
using System.Globalization;
using System.Runtime.InteropServices;

namespace DataMatrixGenerator.NetCore;

public class DmtxImageEncoder
{
    public static readonly int DefaultDotSize = 5;

    public static readonly int DefaultMargin = 10;

    public static readonly Color DefaultBackColor = Color.White;

    public static readonly Color DefaultForeColor = Color.Black;

    private static NumberFormatInfo _dotFormatProvider;

    public IronSoftware.Drawing.AnyBitmap EncodeImageMosaic(string val)
    {
        return EncodeImageMosaic(val, DefaultDotSize);
    }

    public IronSoftware.Drawing.AnyBitmap EncodeImageMosaic(string val, int dotSize)
    {
        return EncodeImageMosaic(val, dotSize, DefaultMargin);
    }

    public IronSoftware.Drawing.AnyBitmap EncodeImageMosaic(string val, int dotSize, int margin)
    {
        DmtxImageEncoderOptions options = new DmtxImageEncoderOptions
        {
            MarginSize = margin,
            ModuleSize = dotSize
        };
        return EncodeImageMosaic(val, options);
    }

    public IronSoftware.Drawing.AnyBitmap EncodeImageMosaic(string val, DmtxImageEncoderOptions options)
    {
        return EncodeImage(val, options, isMosaic: true);
    }

    private IronSoftware.Drawing.AnyBitmap EncodeImage(string val, DmtxImageEncoderOptions options, bool isMosaic)
    {
        DmtxEncode dmtxEncode = new DmtxEncode
        {
            ModuleSize = /*options.ModuleSize*/ 22,
            MarginSize = options.MarginSize ,
            SizeIdxRequest = options.SizeIdx 
        };
        byte[] rawDataAndSetEncoding = GetRawDataAndSetEncoding(val, options, dmtxEncode);
        if (isMosaic)
        {
            dmtxEncode.EncodeDataMosaic(rawDataAndSetEncoding);
        }
        else
        {
            dmtxEncode.EncodeDataMatrix(options.ForeColor, options.BackColor, rawDataAndSetEncoding);
        }

        return CopyDataToBitmap(dmtxEncode.Image.Pxl, dmtxEncode.Image.Width, dmtxEncode.Image.Height);
    }

    private static byte[] GetRawDataAndSetEncoding(string code, DmtxImageEncoderOptions options, DmtxEncode encode)
    {
        byte[] array = options.Encoding.GetBytes(code);
        encode.Scheme = options.Scheme;
        if (options.Scheme == DmtxScheme.DmtxSchemeAsciiGS1)
        {
            List<byte> list = new List<byte>(new byte[1] { 232 });
            list.AddRange(array);
            array = list.ToArray();
            encode.Scheme = DmtxScheme.DmtxSchemeAscii;
        }

        return array;
    }

    public IronSoftware.Drawing.AnyBitmap EncodeImage(string val)
    {
        return EncodeImage(val, DefaultDotSize, DefaultMargin);
    }

    public IronSoftware.Drawing.AnyBitmap EncodeImage(string val, int dotSize)
    {
        return EncodeImage(val, dotSize, DefaultMargin);
    }

    public IronSoftware.Drawing.AnyBitmap EncodeImage(string val, int dotSize, int margin)
    {
        DmtxImageEncoderOptions options = new DmtxImageEncoderOptions
        {
            MarginSize = margin,
            ModuleSize = dotSize
        };
        return EncodeImage(val, options);
    }

    public IronSoftware.Drawing.AnyBitmap EncodeImage(string val, DmtxImageEncoderOptions options)
    {
        return EncodeImage(val, options, isMosaic: false);
    }

    public string EncodeSvgImage(string val)
    {
        return EncodeSvgImage(val, DefaultDotSize, DefaultMargin, DefaultForeColor, DefaultBackColor);
    }

    public string EncodeSvgImage(string val, int dotSize)
    {
        return EncodeSvgImage(val, dotSize, DefaultMargin, DefaultForeColor, DefaultBackColor);
    }

    public string EncodeSvgImage(string val, int dotSize, int margin)
    {
        return EncodeSvgImage(val, dotSize, margin, DefaultForeColor, DefaultBackColor);
    }

    public string EncodeSvgImage(string val, int dotSize, int margin, Color foreColor, Color backColor)
    {
        DmtxImageEncoderOptions options = new DmtxImageEncoderOptions
        {
            ModuleSize = dotSize,
            MarginSize = margin,
            ForeColor = foreColor,
            BackColor = backColor
        };
        return EncodeSvgImage(val, options);
    }

    public bool[,] EncodeRawData(string val)
    {
        return EncodeRawData(val, new DmtxImageEncoderOptions());
    }

    public bool[,] EncodeRawData(string val, DmtxImageEncoderOptions options)
    {
        DmtxEncode dmtxEncode = new DmtxEncode
        {
            ModuleSize = 1,
            MarginSize = 0,
            SizeIdxRequest = options.SizeIdx,
            Scheme = options.Scheme
        };
        byte[] rawDataAndSetEncoding = GetRawDataAndSetEncoding(val, options, dmtxEncode);
        dmtxEncode.EncodeDataMatrixRaw(rawDataAndSetEncoding);
        return dmtxEncode.RawData;
    }

    public string EncodeSvgImage(string val, DmtxImageEncoderOptions options)
    {
        DmtxEncode dmtxEncode = new DmtxEncode
        {
            ModuleSize = options.ModuleSize,
            MarginSize = options.MarginSize,
            SizeIdxRequest = options.SizeIdx,
            Scheme = options.Scheme
        };
        byte[] rawDataAndSetEncoding = GetRawDataAndSetEncoding(val, options, dmtxEncode);
        dmtxEncode.EncodeDataMatrix(options.ForeColor, options.BackColor, rawDataAndSetEncoding);
        return EncodeSvgFile(dmtxEncode, "", options.ModuleSize, options.MarginSize, options.ForeColor, options.BackColor);
    }

    internal static IronSoftware.Drawing.AnyBitmap CopyDataToBitmap(byte[] data, int width, int height)
    {
         
        data = InsertPaddingBytes(data, width, height, 24);
         
        // var btm =  new System.Drawing.Bitmap(width, height);
        var anyBtm =  IronSoftware.Drawing.AnyBitmap.LoadAnyBitmapFromRGBBuffer(data, width, height);

        return anyBtm;
        //anyBtm.BitsPerPixel
        // var dataBits =  btm.LockBits(new Rectangle(0, 0, width, height), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
        // Marshal.Copy(data, 0, dataBits.Scan0, data.Length);
        //Marshal.Copy(data, 0, dataBits.Scan0, data.Length);
        //btm.UnlockBits(dataBits);
       // return btm;
    }

    private static byte[] InsertPaddingBytes(byte[] data, int width, int height, int bitsPerPixel)
    {
        int num = 4 * ((width * bitsPerPixel + 31) / 32);
        int num2 = num - 3 * width;
        if (num2 == 0)
        {
            return data;
        }

        byte[] array = new byte[num * height];
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                array[i * num + 3 * j] = data[3 * (i * width + j)];
                array[i * num + 3 * j + 1] = data[3 * (i * width + j) + 1];
                array[i * num + 3 * j + 2] = data[3 * (i * width + j) + 2];
            }

            for (int k = 0; k < num2; k++)
            {
                array[i * num + 3 * k] = byte.MaxValue;
                array[i * num + 3 * k + 1] = byte.MaxValue;
                array[i * num + 3 * k + 2] = byte.MaxValue;
            }
        }

        return array;
    }

    internal string EncodeSvgFile(DmtxEncode enc, string format, int moduleSize, int margin, Color foreColor, Color backColor)
    {
        bool flag = false;
        string text = null;
        string text2 = "";
        if (_dotFormatProvider == null)
        {
            _dotFormatProvider = new NumberFormatInfo
            {
                NumberDecimalSeparator = "."
            };
        }

        if (format == "svg:")
        {
            flag = true;
            text = format.Substring(4);
        }

        if (string.IsNullOrEmpty(text))
        {
            text = "dmtx_0001";
        }

        int num = 2 * enc.MarginSize + enc.Region.SymbolCols * enc.ModuleSize;
        int num2 = 2 * enc.MarginSize + enc.Region.SymbolRows * enc.ModuleSize;
        int symbolAttribute = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolCols, enc.Region.SizeIdx);
        int symbolAttribute2 = DmtxCommon.GetSymbolAttribute(DmtxSymAttribute.DmtxSymAttribSymbolRows, enc.Region.SizeIdx);
        if (!flag)
        {
            text2 += string.Format("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"no\"?>\n<!-- Created with DataMatrix.net (http://datamatrixnet.sourceforge.net/) -->\n<svg\nxmlns:svg=\"http://www.w3.org/2000/svg\"\nxmlns=\"http://www.w3.org/2000/svg\"\nxmlns:xlink=\"http://www.w3.org/1999/xlink\"\nversion=\"1.0\"\nwidth=\"{0}\"\nheight=\"{1}\"\nid=\"svg2\">\n<defs>\n<symbol id=\"{2}\">\n    <desc>Layout:{0}x%{1} Symbol:{3}x{4} Data Matrix</desc>\n", num, num2, text, symbolAttribute, symbolAttribute2);
        }

        if (backColor != Color.White)
        {
            string arg = string.Format("style=\"fill:#{0}{1}{2};fill-opacity:{3};stroke:none\" ", backColor.R.ToString("X2"), backColor.G.ToString("X2"), backColor.B.ToString("X2"), ((double)(int)backColor.A / 255.0).ToString("0.##", _dotFormatProvider));
            text2 += $"    <rect width=\"{num}\" height=\"{num2}\" x=\"0\" y=\"0\" {arg}/>\n";
        }

        for (int i = 0; i < enc.Region.SymbolRows; i++)
        {
            int num3 = enc.Region.SymbolRows - i - 1;
            for (int j = 0; j < enc.Region.SymbolCols; j++)
            {
                int num4 = enc.Message.SymbolModuleStatus(enc.Region.SizeIdx, i, j);
                string arg = string.Format("style=\"fill:#{0}{1}{2};fill-opacity:{3};stroke:none\" ", foreColor.R.ToString("X2"), foreColor.G.ToString("X2"), foreColor.B.ToString("X2"), ((double)(int)foreColor.A / 255.0).ToString("0.##", _dotFormatProvider));
                if ((num4 & DmtxConstants.DmtxModuleOn) != 0)
                {
                    text2 += $"    <rect width=\"{moduleSize}\" height=\"{moduleSize}\" x=\"{j * moduleSize + margin}\" y=\"{num3 * moduleSize + margin}\" {arg}/>\n";
                }
            }
        }

        text2 += "  </symbol>\n";
        if (!flag)
        {
            text2 += $"</defs>\n<use xlink:href=\"#{text}\" x='0' y='0' style=\"fill:#000000;fill-opacity:1;stroke:none\" />\n\n</svg>\n";
        }

        return text2;
    }
}
 