using IKAMark.Utils.Aggregations.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Core.Communications
{
    /// <summary>
    /// Печать RAW через очередь Windows (winspool.drv). Работает с любым USB-принтером: TCS, Godex, Zebra и др.
    /// </summary>
    public class WindowsRawPrinterCommunication : IPrinterCommunication
    {
        private readonly string _printerName;
        public bool IsConnected { get; private set; }
        public string PrinterName => _printerName;
        public event Action<string, bool>? Log;

        public WindowsRawPrinterCommunication(string printerName)
        {
            _printerName = printerName;
        }

        public Task<bool> ConnectAsync()
        {
            // Для RAW-печати "подключение" — это проверка существования принтера
            IsConnected = RawPrinterHelper.PrinterExists(_printerName);
            Log?.Invoke($"Windows RAW '{_printerName}': {(IsConnected ? "найден" : "не найден")}", IsConnected);
            return Task.FromResult(IsConnected);
        }

        public void Disconnect()
        {
            IsConnected = false;
        }

        public Task SendRawAsync(string rawData)
        {
            if (!IsConnected)
                throw new Exception($"Принтер '{_printerName}' недоступен");

            var bytes = Encoding.ASCII.GetBytes(rawData);
            var ok = RawPrinterHelper.Send(_printerName, bytes);
            Log?.Invoke($"Windows RAW отправлено: {(ok ? "OK" : "ошибка")}", ok);
            if (!ok) throw new Exception($"Не удалось отправить на {_printerName}");
            return Task.CompletedTask;
        }

        public void Dispose() => Disconnect();

        /// <summary>Список установленных принтеров Windows.</summary>
        public static List<string> GetLocalPrinters() => RawPrinterHelper.GetLocalPrinters();
    }

    /// <summary>P/Invoke для winspool.drv — отправка RAW-данных в очередь печати.</summary>
    public static class RawPrinterHelper
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        private struct DOCINFOA
        {
            [MarshalAs(UnmanagedType.LPStr)] public string pDocName;
            [MarshalAs(UnmanagedType.LPStr)] public string pOutputFile;
            [MarshalAs(UnmanagedType.LPStr)] public string pDataType;
        }

        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi)]
        private static extern bool OpenPrinter(string szPrinter, out IntPtr hPrinter, IntPtr pd);

        [DllImport("winspool.Drv", SetLastError = true)]
        private static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi)]
        private static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In] ref DOCINFOA di);

        [DllImport("winspool.Drv", SetLastError = true)]
        private static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        private static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        private static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true)]
        private static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

        [DllImport("winspool.Drv", EntryPoint = "EnumPrintersA", SetLastError = true, CharSet = CharSet.Ansi)]
        private static extern bool EnumPrinters(uint flags, string name, uint level, IntPtr buffer, int cbBuffer, out int pcbNeeded, out int pcReturned);

        [Flags]
        private enum PrinterEnumFlags : uint { Local = 0x00000002, Connections = 0x00000004 }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        private struct PRINTER_INFO_4
        {
            [MarshalAs(UnmanagedType.LPStr)] public string pPrinterName;
            public string pServerName;
            public uint Attributes;
        }

        public static List<string> GetLocalPrinters()
        {
            var result = new List<string>();
            EnumPrinters((uint)(PrinterEnumFlags.Local | PrinterEnumFlags.Connections), null, 4, IntPtr.Zero, 0, out int needed, out _);
            if (needed <= 0) return result;

            IntPtr buffer = Marshal.AllocHGlobal(needed);
            try
            {
                if (EnumPrinters((uint)(PrinterEnumFlags.Local | PrinterEnumFlags.Connections), null, 4, buffer, needed, out _, out int returned))
                {
                    int structSize = Marshal.SizeOf(typeof(PRINTER_INFO_4));
                    for (int i = 0; i < returned; i++)
                    {
                        var info = Marshal.PtrToStructure<PRINTER_INFO_4>(IntPtr.Add(buffer, i * structSize));
                        if (!string.IsNullOrEmpty(info.pPrinterName))
                            result.Add(info.pPrinterName);
                    }
                }
            }
            finally { Marshal.FreeHGlobal(buffer); }
            return result;
        }

        public static bool PrinterExists(string name) => GetLocalPrinters().Contains(name);

        public static bool Send(string printerName, byte[] data)
        {
            if (string.IsNullOrWhiteSpace(printerName) || data == null || data.Length == 0) return false;
            if (!OpenPrinter(printerName, out IntPtr hPrinter, IntPtr.Zero)) return false;

            try
            {
                var di = new DOCINFOA { pDocName = "IKAMark Job", pDataType = "RAW" };
                if (!StartDocPrinter(hPrinter, 1, ref di)) return false;
                try
                {
                    if (!StartPagePrinter(hPrinter)) return false;
                    try
                    {
                        IntPtr pnt = Marshal.AllocHGlobal(data.Length);
                        try
                        {
                            Marshal.Copy(data, 0, pnt, data.Length);
                            return WritePrinter(hPrinter, pnt, data.Length, out int written) && written == data.Length;
                        }
                        finally { Marshal.FreeHGlobal(pnt); }
                    }
                    finally { EndPagePrinter(hPrinter); }
                }
                finally { EndDocPrinter(hPrinter); }
            }
            finally { ClosePrinter(hPrinter); }
        }
    }
}
