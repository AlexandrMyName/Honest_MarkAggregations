 
namespace DataMatrixGenerator.NetCore;

internal class DmtxChannelGroup
{
    private DmtxChannel[] _channels;

    internal DmtxChannel[] Channels
    {
        get
        {
            if (_channels == null)
            {
                _channels = new DmtxChannel[6];
                for (int i = 0; i < 6; i++)
                {
                    _channels[i] = new DmtxChannel();
                }
            }

            return _channels;
        }
    }
} 