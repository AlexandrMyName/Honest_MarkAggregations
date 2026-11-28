using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Core;

public enum ScannerConnectionType
{
    Snapi,   // USB, драйвер Zebra CoreScanner
    ComPort  // COM/RS232
}
