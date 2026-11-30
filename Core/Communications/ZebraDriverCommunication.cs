using IKAMark.Utils.Aggregations.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Core.Communications
{
    // ВНИМАНИЕ!!! Код не тестировался с принтером Zebra . Через WinDrive будет работать (временно) 
    /// <summary>
    /// Zebra через очередь печати Windows (RAW). Не требует Zebra SDK. (TODO - он нужен. Код не тестировался с реальным принтером!!!! ) 
    /// Работает с любым принтером, установленным в системе: Zebra, Godex, TCS и др.
    /// </summary>
    public class ZebraDriverCommunication : IPrinterCommunication
    {
        private readonly string _printerName;
        private bool _isConnected;

        public bool IsConnected => _isConnected;
        public string PrinterName => _printerName;
        public event Action<string, bool>? Log;


        public ZebraDriverCommunication(string printerName)
        {
            _printerName = printerName;
        }


        public Task<bool> ConnectAsync()
        {
            _isConnected = RawPrinterHelper.PrinterExists(_printerName);
            Log?.Invoke($"Zebra '{_printerName}': {(_isConnected ? "найден в системе" : "не найден")}", _isConnected);
            return Task.FromResult(_isConnected);
        }


        public void Disconnect()
        {
            _isConnected = false;
        }


        public Task SendRawAsync(string rawData)
        {
            if (!_isConnected)
                throw new Exception($"Zebra '{_printerName}' недоступна");

            var bytes = Encoding.ASCII.GetBytes(rawData);
            var ok = RawPrinterHelper.Send(_printerName, bytes);
            if (!ok) throw new Exception($"Не удалось отправить на {_printerName}");

            Log?.Invoke($"Zebra отправлено {bytes.Length} байт", true);
            return Task.CompletedTask;
        }

        public void Dispose() => Disconnect();
    }
}
