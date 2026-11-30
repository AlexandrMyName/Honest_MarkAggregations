using IKAMark.Utils.Aggregations.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Abstractions
{

    public interface IPrinterService : INotifyPropertyChanged
    {
        Guid? DefaultPrinterId { get; }
        event PropertyChangedEventHandler? PropertyChanged;

        bool IsConnected(Guid printerId);

        Task<bool> ConnectAsync(DeviceConfig config);
        void Disconnect(Guid printerId);
        void DisconnectAll();

        Task SendToAsync(Guid printerId, string rawData);
        Task PrintLabelAsync(string code, string firstLine = "", string secondLine = "", Guid? templateId = null);

        List<string> GetAvailablePrinterNames();
    }


}
