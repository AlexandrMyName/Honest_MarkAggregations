using IKAMark.Utils.Aggregations.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Core.Communications
{
    /// <summary>
    /// Godex через COM-драйвер GoDEXATLLib. Только Windows.
    /// Требует ссылку на GoDEXATLLib.dll (COM-библиотека от Godex).
    /// </summary>
    public class GodexDriverCommunication : IPrinterCommunication
    {
        private dynamic? _func;
        private readonly string _printerName;
        public bool IsConnected { get; private set; }
        public string PrinterName => _printerName;
        public event Action<string, bool>? Log;

        public GodexDriverCommunication(string printerName)
        {
            _printerName = printerName;
        }

        public Task<bool> ConnectAsync()
        {
            try
            {
                // GoDEXATLLib.Function — COM-объект
                _func = Activator.CreateInstance(Type.GetTypeFromProgID("GoDEXATL.Function"));
                if (_func == null)
                {
                    Log?.Invoke("GoDEXATL.Function не зарегистрирован в системе", false);
                    return Task.FromResult(false);
                }

                var result = _func.OpenDriver(_printerName);
                IsConnected = result == "1";
                Log?.Invoke($"Godex '{_printerName}': {(IsConnected ? "подключен" : "ошибка OpenDriver")}", IsConnected);
                return Task.FromResult(IsConnected);
            }
            catch (Exception ex)
            {
                Log?.Invoke($"Godex ошибка: {ex.Message}", false);
                return Task.FromResult(false);
            }
        }

        public void Disconnect()
        {
            try { _func?.closeport(); } catch { }
            _func = null;
            IsConnected = false;
        }

        public Task SendRawAsync(string rawData)
        {
            if (!IsConnected || _func == null)
                throw new Exception("Godex не подключен");

            try
            {
                _func.sendcommand(rawData);
                Log?.Invoke($"Godex отправлено: {rawData.Length} символов", true);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Log?.Invoke($"Godex ошибка печати: {ex.Message}", false);
                throw;
            }
        }

        public void Dispose() => Disconnect();
    }
}
