using IKAMark.Utils.Aggregations.Models;
using br.com.arcnet.barcodegenerator;
using System.Threading.Tasks;
using System.Threading;
using System;
using System.IO;


namespace IKAMark.Utils.Aggregations.Services;


public interface ICodeImageGenerator
{
    Task<bool> GenerateCodeImage(CodeType type, string codeToGenerate, int? width = 400, int? height = 100);
}


internal class CodeImageGenerator : ICodeImageGenerator
{

    private SemaphoreSlim _sem = new(1,1);

    public async Task<bool> GenerateCodeImage(CodeType type, string codeToGenerate, int? width = 400, int? height = 100)
    {
        await _sem.WaitAsync();
        try
        {
            switch (type)
            {
                default:
                    throw new ArgumentException("Тип кода для генерации изображения не задан");

                case CodeType.DataMatrix:
                    var btmEncoder = new DataMatrixGenerator.NetCore.DmtxImageEncoder();
                    var btm = btmEncoder.EncodeImage(codeToGenerate, new DataMatrixGenerator.NetCore.DmtxImageEncoderOptions
                    {
                        Scheme = DataMatrixGenerator.NetCore.DmtxScheme.DmtxSchemeAsciiGS1,
                    });
                    btm.SaveAs(Path.Combine(Directory.GetCurrentDirectory(), "dataMatrix.png"));
                    return true;

                case CodeType.SSCC:
                    var barcode2 = new Barcode(codeToGenerate, TypeBarcode.Code128);
                    barcode2.Height = height.Value;   // выбросит понятный NRE вместо молчаливой магии, если null
                    barcode2.Width = width.Value;
                    barcode2.IncludeLabel = true;
                    var bar128 = barcode2.Encode(TypeBarcode.Code128, codeToGenerate);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "sscc.png");
                    bar128.Save(path);
                    return true;
            }
        }
        catch(Exception ex)
        {
            throw;
        }
        finally
        {
            _sem.Release();
        }
    }
}
