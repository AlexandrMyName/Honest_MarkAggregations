  
using System.Drawing;
using System.Text;

namespace DataMatrixGenerator.NetCore;

public class DmtxImageEncoderOptions
{
    public int MarginSize { get; set; }

    public int ModuleSize { get; set; }

    public DmtxScheme Scheme { get; set; }

    public DmtxSymbolSize SizeIdx { get; set; }

    public Color ForeColor { get; set; }

    public Color BackColor { get; set; }

    public Encoding Encoding { get; set; }

    public DmtxImageEncoderOptions()
    {
        BackColor = Color.White;
        ForeColor = Color.Black;
        SizeIdx = DmtxSymbolSize.DmtxSymbolSquareAuto;
        Scheme = DmtxScheme.DmtxSchemeAscii;
        ModuleSize = 5;
        MarginSize = 10;
        Encoding = Encoding.ASCII;
    }
} 
 