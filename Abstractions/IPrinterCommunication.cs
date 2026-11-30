using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Abstractions
{
    public interface IPrinterCommunication : IDisposable
    {
        bool IsConnected { get; }
        string PrinterName { get; }
        event Action<string, bool>? Log;

        Task<bool> ConnectAsync();
        void Disconnect();
        Task SendRawAsync(string rawData);
    }
}
