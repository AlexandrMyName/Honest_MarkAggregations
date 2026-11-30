using IKAMark.Utils.Aggregations.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Core.Communications
{
    public class TcpPrinterCommunication : IPrinterCommunication
    {
        private TcpClient? _client;
        private readonly string _ip;
        private readonly int _port;
        private readonly string _template;

        public bool IsConnected => _client?.Connected ?? false;
        public string PrinterName => $"TCP {_ip}:{_port}";
        public event Action<string, bool>? Log;

        public TcpPrinterCommunication(string ip, int port, string template)
        {
            _ip = ip;
            _port = port;
            _template = template;
        }

        public Task<bool> ConnectAsync()
        {
            try
            {
                _client = new TcpClient();
                _client.ConnectAsync(_ip, _port).Wait(5000);
                var ok = _client.Connected;
                Log?.Invoke($"TCP подключен к {_ip}:{_port}", ok);
                return Task.FromResult(ok);
            }
            catch (Exception ex)
            {
                _client = null;
                Log?.Invoke($"TCP ошибка: {ex.Message}", false);
                return Task.FromResult(false);
            }
        }

        public void Disconnect()
        {
            _client?.Close();
            _client = null;
        }

        public async Task SendRawAsync(string rawData)
        {
            if (_client == null || !_client.Connected)
                throw new Exception("TCP принтер не подключен");

            var bytes = Encoding.ASCII.GetBytes(rawData);
            await _client.GetStream().WriteAsync(bytes, 0, bytes.Length);
            Log?.Invoke($"TCP отправлено {bytes.Length} байт", true);
        }

        public void Dispose() => Disconnect();
    }
}
