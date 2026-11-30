 

namespace DataMatrixGenerator.NetCore;

internal class DmtxChannel
{
    private byte[] _encodedWords;

    internal byte[] Input { get; set; }

    internal DmtxScheme EncScheme { get; set; }

    internal DmtxChannelStatus Invalid { get; set; }

    internal int InputIndex { get; set; }

    internal int EncodedLength { get; set; }

    internal int CurrentLength { get; set; }

    internal int FirstCodeWord { get; set; }

    internal byte[] EncodedWords => _encodedWords ?? (_encodedWords = new byte[1558]);
} 