using IKAMark.Utils.Aggregations.Models; 
using System.Threading.Tasks;
using System;


namespace IKAMark.Utils.Aggregations.Core;



public interface IScannerCommunication : IDisposable
{
    bool IsConnect { get; }
    Task<bool> ConnectAsync();
    void Disconnect();
    event Action<string, CodeType, ScannerFunctionType>? DataReceived;
    event Action<string, string>? Log;
    void SwitchScannerFunction(ScannerFunctionType function);
    void SetLight(ScannerColorType color, bool isActive);
}
