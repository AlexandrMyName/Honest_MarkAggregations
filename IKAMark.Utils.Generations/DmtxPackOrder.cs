 
namespace DataMatrixGenerator.NetCore;

internal enum DmtxPackOrder
{
    DmtxPackCustom = 100,
    DmtxPack1bppK = 200,
    DmtxPack8bppK = 300,
    DmtxPack16bppRGB = 400,
    DmtxPack16bppRGBX = 401,
    DmtxPack16bppXRGB = 402,
    DmtxPack16bppBGR = 403,
    DmtxPack16bppBGRX = 404,
    DmtxPack16bppXBGR = 405,
    DmtxPack16bppYCbCr = 406,
    DmtxPack24bppRGB = 500,
    DmtxPack24bppBGR = 501,
    DmtxPack24bppYCbCr = 502,
    DmtxPack32bppRGBX = 600,
    DmtxPack32bppXRGB = 601,
    DmtxPack32bppBGRX = 602,
    DmtxPack32bppXBGR = 603,
    DmtxPack32bppCMYK = 604
} 