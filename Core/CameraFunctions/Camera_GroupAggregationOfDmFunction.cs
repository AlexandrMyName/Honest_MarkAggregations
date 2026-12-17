
//using Avalonia;
//using Avalonia.Media;
//using Avalonia.Media.Imaging;
//using Avalonia.Threading; mpor

//using Avalonia.Threading;
//using DocumentFormat.OpenXml.Office2013.Excel;
//using IKAMark.Utils.Aggregations.Abstractions;
//using IKAMark.Utils.Aggregations.Models;
//using IKAMark.Utils.Aggregations.Services;
//using IronSoftware.Drawing;
//using IronSoftware.Drawing;
//using Microsoft.EntityFrameworkCore; 
//using Microsoft.Extensions.Configuration;
//using rabbit_lib.HonestsignDTOs.dtos.suzDatas;
//using System;
//using System;
//using System.Collections.Concurrent;
//using System.Collections.Generic;
//using System.Collections.Generic;
//using System.Data;
//using System.Diagnostics;
//using System.Diagnostics;
//using System.Globalization;
//using System.IO;
//using System.IO;
//using System.Linq; 
//using System.Reactive.Linq;
//using System.Text;
//using System.Text.Json;
//using System.Threading;
//using System.Threading;
//using System.Threading.Channels;
//using System.Threading.Tasks;
//using System.Threading.Tasks;

//using System.Xml.Serialization; 
 

//using Directory = System.IO.Directory;
 
 
//namespace IKAMark.Utils.Aggregations.Core.CameraFunctions;
 



///// <summary>
///// TODO внедрить нормальный Executor  
///// </summary>
//internal class Camera_GroupAggregationOfDmFunction  : IGroupCameraAggregationService
//{

//    public Action<AlarmOrWarning_Aggregation> OnAlarmDetected; // todo 


//    private bool IsDeactivatedSystem; // Вынести в сервис 
//    private bool _useRepeatedVerifyDMCodesInAggregation;
//    private CameraGroupFalseActionType _falseActionType;
//    private CameraGroupTrueActionType _trueActionType; 
//    private List<string> _lastGroupCodes = new();
//    private CameraGroupTrueStatusType _statusType;
   
     
//    private bool _isIgnored_CreationParties;
//    private bool _lockScannerFunction;
//    private static bool _showLogMessages;
//    private static bool _idempotentedQueue;
    

//    public Camera_GroupAggregationOfDmFunction()
//    { 

//        //if (!Directory.Exists("AggregationDatas")) Directory.CreateDirectory("AggregationDatas");

//        //if (File.Exists(Path.Combine("AggregationDatas", "IgnoreCreationParties.dll"))) _isIgnored_CreationParties = true;
//        //else _isIgnored_CreationParties = false;

//        //if (File.Exists(Path.Combine("AggregationDatas", "ShowLogMessages.dll"))) _showLogMessages = true;
//        //else _showLogMessages = false;

//        //if (File.Exists(Path.Combine("AggregationDatas", "SetIdenpotentedQueue.dll"))) _idempotentedQueue = true;
//        //else _idempotentedQueue = false;

//        //if (File.Exists(Path.Combine("AggregationDatas", "LockScannerFunction_SemiManualLine.dll"))) _lockScannerFunction = true;
//        //else _lockScannerFunction = false;

//        //_aggregationNetConfig = AggregationNetworkConfigLoader.LoadOrCreate(Path.Combine("Configs", "AggregationNetConfig.xml"));
         
//        //if (RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw <= 0 || RefSettingsModel.GetInstance().RawSettings_RawCount <= 0)
//        //{ 
//        //    var configAggregationCamPath = Path.Combine("Configs", "camAggregationControlConfig.xml");
//        //    if (File.Exists(configAggregationCamPath))
//        //    {
//        //        var xmlSerializer = new XmlSerializer(typeof(RawSettingsConfig));
//        //        using (var fs = new FileStream(configAggregationCamPath, FileMode.Open, FileAccess.Read))
//        //        {
//        //            var aggregationConfig = xmlSerializer.Deserialize(fs) as RawSettingsConfig;

//        //            if (aggregationConfig != null)
//        //            {
//        //                // RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw = aggregationConfig.CodesCountInRaw;
//        //                // RefSettingsModel.GetInstance().RawSettings_RawCount = aggregationConfig.RawCount;
//        //            }
//        //        }
//        //    }
//        //}
//    }
    

//    public class Visual_Vertex_Buffers { public List<Visual_Vertex_Buffer> buffers = new(); }
    
//    private static bool WarningWindowIsShowing             = false;
//    private List<Visual_Vertex_Buffers> groupVertexBuffers = new();
//    private List<string> listCodes = new List<string>();
//    private List<string> listVerifyCodes = new List<string>();
//    private List<DataMatrix> listAppliedDms = new List<DataMatrix>();

     
//    private static AnyBitmap? DrawWithAvalonia(List<Visual_Vertex_Buffers> groupVertexBuffers, int width = 3072, int height = 2048)
//    {
//        return Dispatcher.UIThread.Invoke(() =>
//        {
//            try
//            {
//                var bitmap = new RenderTargetBitmap(new PixelSize(width, height));
//                using (var context = bitmap.CreateDrawingContext())
//                {
//                    context.FillRectangle(new SolidColorBrush(Colors.Transparent), new Rect(0, 0, width, height));

//                    foreach (var vertGroup in groupVertexBuffers)
//                    {
//                        if (vertGroup.buffers == null || vertGroup.buffers.Count == 0) continue;
//                        var rect = vertGroup.buffers[0];

//                        var outerRect = new Rect(rect.X - 65, rect.Y - 65, 130, 130);
//                        context.DrawRectangle(new SolidColorBrush(Colors.Silver), null, outerRect);

//                        var innerColor = rect.IS_ERROR_CODE
//                            ? (rect.IS_ORANGE_COLOR ? Colors.Orange : Colors.Red)
//                            : Colors.Green;
//                        var innerRect = new Rect(rect.X - 55, rect.Y - 55, 110, 110);
//                        context.DrawRectangle(new SolidColorBrush(innerColor), null, innerRect);

//                        if (!string.IsNullOrEmpty(rect.LABEL))
//                        {
//                            try
//                            {
//                                var typeface = new Avalonia.Media.Typeface(
//                                    "Arial",
//                                    Avalonia.Media.FontStyle.Normal,
//                                    Avalonia.Media.FontWeight.Bold);

//                                var ft = new Avalonia.Media.FormattedText(
//                                    rect.LABEL,
//                                    CultureInfo.CurrentCulture,
//                                    Avalonia.Media.FlowDirection.LeftToRight,
//                                    typeface,
//                                    28,
//                                    new SolidColorBrush(Colors.White));

//                                var tx = rect.X - ft.Width / 2;
//                                var ty = rect.Y + 75;

//                                context.FillRectangle(
//                                    new SolidColorBrush(Avalonia.Media.Color.FromArgb(220, 0, 0, 0)),
//                                    new Rect(tx - 6, ty - 3, ft.Width + 12, ft.Height + 6));

//                                context.DrawText(ft, new Avalonia.Point(tx, ty));
//                            }
//                            catch { }
//                        }
//                    }
//                }

//                using var stream = new MemoryStream();
//                bitmap.Save(stream);
//                var bytes = stream.ToArray();

//                lock (RefViewScreen.GetInstance().BitmLocker)
//                    RefViewScreen.GetInstance().AnyBitmap = bytes;

//                return AnyBitmap.FromStream(new MemoryStream(bytes));
//            }
//            catch (Exception ex)
//            {
//                LogService.LogErrorMessageAsync("Ошибка создания изображения (Avalonia)", ex.Message, LogSource.ARM, false);
//                return null;
//            }
//        });
//    } 
//    private static AnyBitmap? DrawMessageScreen(string text, Avalonia.Media.Color color, int width = 3072, int height = 2048, double fontSize = 200)
//    {

//        return Dispatcher.UIThread.Invoke(() =>
//        {

//            try{

//                var bitmap = new RenderTargetBitmap(new PixelSize(width, height));
//                using (var context = bitmap.CreateDrawingContext())
//                {
//                    context.FillRectangle(new SolidColorBrush(Colors.Black), new Rect(0, 0, width, height));

//                    var typeface = new Avalonia.Media.Typeface(
//                        "Arial",
//                        Avalonia.Media.FontStyle.Normal,
//                        Avalonia.Media.FontWeight.Bold);
//                    var brush = new SolidColorBrush(color);

//                    var lines = (text ?? "").Split('\n');
//                    var fts = new List<Avalonia.Media.FormattedText>();
//                    double totalHeight = 0;

//                    foreach (var line in lines){

//                        var ft = new Avalonia.Media.FormattedText(
//                            line,
//                            CultureInfo.CurrentCulture,
//                            Avalonia.Media.FlowDirection.LeftToRight,
//                            typeface,
//                            fontSize,
//                            brush);

//                        fts.Add(ft);
//                        totalHeight += ft.Height + 20;
//                    }

//                    double y = (height - totalHeight) / 2;
//                    foreach (var ft in fts)
//                    {
//                        double x = (width - ft.Width) / 2;
//                        context.DrawText(ft, new Avalonia.Point(x, y));
//                        y += ft.Height + 20;
//                    }
//                }

//                using var stream = new MemoryStream();
//                bitmap.Save(stream);
//                var bytes = stream.ToArray();

//               lock (RefViewScreen.GetInstance().BitmLocker) RefViewScreen.GetInstance().AnyBitmap = bytes;

//                return AnyBitmap.FromStream(new MemoryStream(bytes));
//            }
//            catch (Exception ex)
//            {
//                // LogService.LogErrorMessageAsync("Ошибка создания MessageScreen", ex.Message, LogSource.ARM, false); 
//                return null;
//            }
//        });
//    }
//    private static readonly SemaphoreSlim _czLock = new(1, 1);


//    private static string ExtractGtin(string code)
//    {
//        if (string.IsNullOrEmpty(code) || code.Length < 16) return string.Empty;
//        if (!code.StartsWith("01", StringComparison.Ordinal)) return string.Empty;
//        return code.Substring(2, 14);
//    }
    
//    private bool CheckCodesInCZ(List<string> codes, List<Visual_Vertex_Buffers> vertexBuffers, out string errorMessage)
//    {
//        _czLock.Wait();

//        try
//        {

//            errorMessage = string.Empty;
//            var errors   = new List<string>();

//            if (!ConfigurationManager.VerificationService.IsConnected)
//            {
//                errorMessage = "Клиент не подключён к серверу верификации";
//                //   AGGNotify(errorMessage, true);
//                AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_CONNECTED_SERVER_VERIFICATION);
//                foreach (var code in codes) MarkErrors(vertexBuffers, code, label: "НЕТ ЧЗ");
//                return false;
//            }

//            // AGGLog($"Проверка ЧЗ (последовательно, {codes.Count} КМ):");
//            // AGGNotify($"Запрос статуса {codes.Count} КМ в ЧЗ...");

//            var searchType = ( (int) RefSettingsModel.GetInstance().VerServiceWorkType).ToString();

//            foreach (var code in codes)
//            {  
//                try
//                { 

//                    int statusFromService = -1;
//                    bool finished         = false;
//                    int attempts          = 0;
//                    const int maxAttempts = 3; 

//                    while (attempts < maxAttempts && !finished)
//                    {
//                        attempts++;

//                        try{
//                            //var task = ConfigurationManager.VerificationService.ExecuteClientTaskAsync(
//                            //    code + "|" + searchType,
//                            //    (isValid, codeStatus) => { statusFromService = codeStatus; finished = true; }); 
//                        }
//                        catch (Exception ex)
//                        {
//                            if (attempts < maxAttempts)
//                            {
//                                // AGGLog($"Ошибка попытки {attempts}/{maxAttempts} для {Shorten(code)}: {ex.Message}, повтор...");
//                                Thread.Sleep(500);
//                                continue;
//                            } 
//                            errors.Add($"Ошибка: {Shorten(code)} — {ex.Message}");
//                            MarkErrors(vertexBuffers, code, label: "ОШИБКА ЧЗ");
//                        }

//                        if (!finished && attempts < maxAttempts)
//                        {
//                            // AGGLog($"Сервер занят ({Shorten(code)}), повтор через 500мс...");
//                            Thread.Sleep(500);
//                        }
//                    }

//                    if (!finished)
//                    {
//                        if (!errors.Any(e => e.Contains(Shorten(code)))) errors.Add($"Нет ответа: {Shorten(code)}");
//                        MarkErrors(vertexBuffers, code, label: "НЕТ ЧЗ");
//                        continue;
//                    }

//                    if ((DataMatrixStatus)statusFromService != DataMatrixStatus.TradeTurnover){

//                        errors.Add($"Не в товарообороте: {Shorten(code)} (status={statusFromService})");
//                        MarkErrors(vertexBuffers, code, label: "НЕ В ОБОРОТЕ");
//                        //   AGGLog($"ЧЗ: {Shorten(code)} статус {statusFromService}");
//                    }
//                    else
//                    { //   AGGLog($"ЧЗ OK: {Shorten(code)} в товарообороте");
//                    }
//                }
//                catch (Exception ex)
//                {
//                    errors.Add($"Ошибка: {Shorten(code)} — {ex.Message}");
//                    MarkErrors(vertexBuffers, code, label: "ОШИБКА ЧЗ");
//                }
//            }

//            if (errors.Count > 0)
//            {

//                errorMessage = string.Join("; ", errors.Take(5));
//                if (errors.Count > 5) errorMessage += $"; и ещё {errors.Count - 5}";
//                //   AGGNotify("Проверка ЧЗ не пройдена: " + errorMessage, true);
//                AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                return false;
//            }

//            //   AGGNotify($"Все {codes.Count} КМ в товарообороте");
//            return true;
//        }
//        finally
//        {
//            _czLock.Release();
//        }
//    }
     
//    private bool CheckNesting(List<string> allCodes, List<Visual_Vertex_Buffers> vertexBuffers, out string errorMessage)
//    {

//        errorMessage = string.Empty;
//        var problems = new List<string>();

//        var currentProduct = RefSettingsModel.GetInstance().CurrentProduct;
//        if (currentProduct == null){
//            errorMessage = "Товар не выбран.";
//            // AGGNotify(errorMessage, true);
//            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//            foreach (var code in allCodes) MarkErrors(vertexBuffers, code, label: "НЕТ ТОВАРА");
//            return false;
//        }

//        if (currentProduct.InnerGtins == null || currentProduct.InnerGtins.Count == 0)
//        {

//            errorMessage = "В товаре не указаны КИ входящие в набор.";
//            // AGGNotify(errorMessage, true);
//            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//            foreach (var code in allCodes) MarkErrors(vertexBuffers, code, label: "НЕТ СОСТАВА");
//            return false;
//        }

//        var required = new Dictionary<string, int>(StringComparer.Ordinal);
//        foreach (var entry in currentProduct.InnerGtins)
//        {
//            var parts = entry.Split("(!_!)");
//            if (parts.Length != 2 || !int.TryParse(parts[1], out var qty))
//            {
//                errorMessage = "Нарушение структуры вложенности. Проверьте структуру данных.";
//                // AGGNotify(errorMessage, true);
//                AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                foreach (var code in allCodes) MarkErrors(vertexBuffers, code, label: "ОШИБКА СОСТАВА");
//                return false;
//            }

//            required.TryGetValue(parts[0], out var acc);
//            required[parts[0]] = acc + qty;
//        }

//        var scanned = new Dictionary<string, int>(StringComparer.Ordinal);
//        foreach (var code in allCodes)
//        {
//            var gtin = ExtractGtin(code);
//            if (string.IsNullOrEmpty(gtin)) continue;
//            scanned.TryGetValue(gtin, out var acc);
//            scanned[gtin] = acc + 1;
//        }
         
//        foreach (var kv in required)
//        {
//            scanned.TryGetValue(kv.Key, out var have);
//            if (have < kv.Value) problems.Add($"не хватает {kv.Value - have} шт. GTIN {kv.Key}");
//        }

//        foreach (var kv in scanned)
//        {
//            if (!required.TryGetValue(kv.Key, out var need)) problems.Add($"лишний GTIN {kv.Key} ({kv.Value} шт.)");
//            else if (kv.Value > need) problems.Add($"излишек GTIN {kv.Key}: {kv.Value} вместо {need}");
//        }

//        if (problems.Count > 0)
//        {
//            errorMessage = "Набор не собран: " + string.Join("; ", problems);
//            // AGGNotify(errorMessage, true);
//            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//            foreach (var code in allCodes) MarkErrors(vertexBuffers, code, label: "НЕСООТВЕТСТВИЕ");
//            return false;
//        }

//        // AGGNotify($"Вложенность OK: {allCodes.Count} кодов");
//        return true;
//    }


//    private static string Shorten(string code) => string.IsNullOrEmpty(code) ? "" : (code.Length > 20 ? code.Substring(0, 20) + "..." : code);


//    // ============================================================
//    // Проверка на других АРМ через IP из AggregationNetworkConfig
//    // При пустом QueueIps — проверка НЕ выполняется (только локально)
//    // ============================================================
//    //private bool CheckRemoteArms(List<string> codes, List<Visual_Vertex_Buffers> vertexBuffers, out string errorMessage)
//    //{
//    //    errorMessage = string.Empty;

//    //    // Пустой список IP — только локальная проверка, выходим без обращения к другим АРМ
//    //    if (_aggregationNetConfig == null ||
//    //        _aggregationNetConfig.QueueIps == null ||
//    //        _aggregationNetConfig.QueueIps.Count == 0)
//    //    {
//    //        AGGLog("[DUP-REMOTE] Список IP пуст — проверяются только локальные очереди");
//    //        return true;
//    //    }

//    //    // Считаем только реально непустые IP
//    //    int actualChecked = 0;

//    //    foreach (var ip in _aggregationNetConfig.QueueIps)
//    //    {
//    //        if (string.IsNullOrWhiteSpace(ip)) continue;
//    //        actualChecked++;

//    //        try
//    //        {
//    //            var remoteQueues = AggregationWorkQueue.GetWhereInternalCodesIntersectByIp(codes, ip);
//    //            if (remoteQueues == null || remoteQueues.Count == 0)
//    //            {
//    //                AGGLog($"[DUP-REMOTE] {ip}: пересечений нет");
//    //                continue;
//    //            }

//    //            var remoteCodes = new HashSet<string>(StringComparer.Ordinal);
//    //            foreach (var rq in remoteQueues)
//    //            {
//    //                if (rq.InternalCodes == null) continue;
//    //                foreach (var c in rq.InternalCodes) remoteCodes.Add(c);
//    //            }

//    //            if (remoteCodes.Count > 0)
//    //            {
//    //                var dupl = codes.Where(c => remoteCodes.Contains(c)).Take(5).ToList();
//    //                errorMessage = $"Коды уже в очередях на АРМ {ip} ({remoteCodes.Count} шт.): " +
//    //                               string.Join(", ", dupl.Select(Shorten));
//    //                AGGLog($"[DUP-REMOTE] {errorMessage}");
//    //                AGGNotify(errorMessage, true);

//    //                foreach (var c in codes)
//    //                    if (remoteCodes.Contains(c))
//    //                        MarkErrors(vertexBuffers, c, orange: true, label: "НА ДРУГОМ АРМ");

//    //                return false;
//    //            }
//    //        }
//    //        catch (Exception ex)
//    //        {
//    //            AGGLog($"[DUP-REMOTE] Ошибка проверки {ip}: {ex.Message}");
//    //        }
//    //    }

//    //    // Если в списке были только пустые строки — фактически ничего не проверили
//    //    if (actualChecked == 0)
//    //    {
//    //        AGGLog("[DUP-REMOTE] Все IP пустые — проверяются только локальные очереди");
//    //        return true;
//    //    }

//    //    AGGLog($"[DUP-REMOTE] Проверено {actualChecked} АРМ — дублей нет");
//    //    return true;
//    //}


//    // Основной метод 
    
//    private void AddAlarmOrWarning(AlarmOrWarning_Aggregation aggregationAlarm){

//        OnAlarmDetected?.Invoke(aggregationAlarm);

        
//    }


//    private void AddSolutionCmd_GroupAggregator(CmdSolution solution, CameraGroupAggregatorSolution groupSolution)
//    {
        
//    } // TODO рефакторинг 


//    public Task<bool> DataProccessing(string[] datas)
//    {
//        #region TODO 


//        // AGGLog($"===== START ===== datas.Length={datas?.Length ?? 0}"); 
//        if (IsDeactivatedSystem)
//        {
//            //AGGLog("Система деактивирована → выход");
//            return Result.Ok("Система деактивирована");
//        }

//        //if (IsAlarmDetected){
//        //    // AGGLog("Авария активна → выход");
//        //    return new Result();
//        //} 

//        // ============================================================
//        // Блокировка "предыдущая агрегация не собрана!"
//        // ============================================================
//        if ( _aggregationNetConfig != null && _aggregationNetConfig.BlockOnPreviousNotCompleted )
//        { 
//            try
//            {
//                var partyIdStr = RefSettingsModel.GetInstance().CurrentParty?.Id.ToString();
//                if (!string.IsNullOrEmpty(partyIdStr))
//                {
//                    var pendingA = AggregationWorkQueue.GetByStatus(AggregationQueueStatus.ReadyToGetSSCC_FromScanner, out _);
//                    var pendingB = AggregationWorkQueue.GetByStatus(AggregationQueueStatus.ReadyToGetSSCC, out _);

//                    var pendingAll = new List<AggregationWorkQueue>();
//                    if (pendingA != null) pendingAll.AddRange(pendingA.Where(q => q.PartyId == partyIdStr));
//                    if (pendingB != null) pendingAll.AddRange(pendingB.Where(q => q.PartyId == partyIdStr));

//                    if (pendingAll.Count > 0)
//                    {
//                        var blockedMsg = $"Предыдущая агрегация не собрана! ({pendingAll.Count} в ожидании SSCC)";
//                        // AGGLog($"[BLOCK] {blockedMsg}"); 
//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawMessageScreen("ПРЕДЫДУЩАЯ\nАГРЕГАЦИЯ\nНЕ СОБРАНА!", Colors.Red, 3072, 2048, 250),
//                            0, 0, "", blockedMsg, false, false);

//                        // AGGNotify(blockedMsg, true);
//                        AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                        return Result.Ok();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                // AGGLog($"[BLOCK] Ошибка проверки: {ex.Message}");
//            }
//        }
         
//        if (SemiAutoAggregationViewModel.isExpectedLevel2 && !_lockScannerFunction){
       
//            try
//            {
//                if (datas.Count() != 1) return Result.Ok();
//                foreach (var code in datas)
//                {
//                    var splits = code.Split(' ');
//                    if (splits.Length == 2)
//                    {

//                        try
//                        {
//                            var codeOut = splits[0];
//                            if (!string.IsNullOrEmpty(codeOut))
//                            {
//                                var functions = new IKAMarkUniversalClient.Utilities.Functions();
//                                functions.ScannerDataProcessing(codeOut, CodeType.SSCC, ScannerFunctionType.ConfirmationLevel2Code);
//                                return Result.Ok();
//                            }
//                        }
//                        catch { }
//                    }
//                }
//            }
//            catch { }
//            return Result.Ok();
//        }
         
//        string aggregationCode = "";
//        string aggregationVisualizationCode = "";
//        string gtin = string.Empty;
//        string partyId = "";

//        DeviceDataSharing.OnLoadingProcessStarted?.Invoke();

//        if (!_isIgnored_CreationParties)
//        {
//            if (RefSettingsModel.GetInstance().CurrentParty == null)
//            {
                
//                DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                    DrawMessageScreen("IKA-SOFT\n(ПАРТИЯ НЕ ВЫБРАНА)", Colors.Red, 3072, 2048, 220),
//                    0, 0, "", "Не выбрана производимая партия", false, false);

//                return Result.Ok();
//            }
//            else { gtin = RefSettingsModel.GetInstance().CurrentParty.Gtin; }
//        }

//        bool addToDbVariant = System.IO.File.Exists(System.IO.Path.Combine("AggregationDatas", "AddDataMatrixToDataBase.dll"));

//        // AGGLog($"Режим работы: addToDbVariant={addToDbVariant} (DLL {(addToDbVariant ? "ЕСТЬ" : "НЕТ")})");
//        //AGGLog($"Партия GTIN='{gtin}'"); 
//        //{
//        //    var _p = RefSettingsModel.GetInstance().CurrentParty;
//        //    AGGLog($"RawSettings_RawCount={RefSettingsModel.GetInstance().RawSettings_RawCount}, " +
//        //           $"RawSettings_CodesCountInRaw={RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw}, " +
//        //           $"MaxInBox={_p?.MaxQuantityDataMatricesInBox}, " +
//        //           $"party.Id={_p?.Id}");
//        //}

//        int codesLength = 0;
//        listCodes.Clear();

//        bool isVerifySuccess = true;
//        groupVertexBuffers.Clear();

//        bool agregatedMultiplyCodesDetected = false;
//        bool isAggregationCodeDetected      = false;
//        int filteredCodesCount              = 0;

//        foreach (var code in datas)
//        {
//            var splits = code.Split(' ');
//            if (splits.Length == 2)
//            {
//                try
//                {
//                    var codeOut = splits[0];
//                    var codeCenterPos = splits[1];
//                    bool isSSCC = false;

//                    if (!string.Equals(codeOut.Substring(0, 2), "00"))
//                    {
//                        var codeGtin = codeOut.Substring(2, 14);
//                        if (!string.Equals(codeGtin, gtin))
//                        {
//                            codesLength++;
//                            isSSCC = true;
//                            if (isAggregationCodeDetected) agregatedMultiplyCodesDetected = true;
//                            isAggregationCodeDetected = true;
//                            aggregationVisualizationCode = codeGtin;
//                            filteredCodesCount++;
//                            //AGGLog($"Отфильтрован (чужой GTIN={codeGtin}): {Shorten(codeOut)}");
//                        }
//                        else { listCodes.Add(codeOut); }
//                    }
//                    else
//                    {
//                        codesLength++;
//                        isSSCC = true;
//                        if (isAggregationCodeDetected) agregatedMultiplyCodesDetected = true;
//                        isAggregationCodeDetected = true;
//                        filteredCodesCount++;
//                        // AGGLog($"Отфильтрован (SSCC): {Shorten(codeOut)}");
//                    }

//                    var splitsInVert = codeCenterPos.Split(")(");
//                    var vertexBuffers = new Visual_Vertex_Buffers();
//                    foreach (var data in splitsInVert)
//                    {
//                        var dSplits = data.Split('(', ')');
//                        foreach (var dSplit in dSplits)
//                        {
//                            if (!string.IsNullOrEmpty(dSplit))
//                            {
//                                var sp = dSplit.Split(',');
//                                var x = int.Parse(sp[0]);
//                                var y = int.Parse(sp[1]);
//                                var buf = new Visual_Vertex_Buffer(x, y, 1, isSSCC);
//                                if (buf.IsSSCC) aggregationCode = codeOut;
//                                buf.CODE = codeOut;
//                                if (isSSCC) buf.IS_ERROR_CODE = true;
//                                vertexBuffers.buffers.Add(buf);
//                            }
//                        }
//                    }
//                    groupVertexBuffers.Add(vertexBuffers);
//                }
//                catch (Exception ex)
//                {
//                    //AGGLog($"Ошибка парсинга кадра: {ex.Message}");
//                }
//            }
//            else { if (!string.IsNullOrEmpty(code)) { listCodes.Add(code); } }
//        }

//        //AGGLog($"После парсинга: listCodes={listCodes.Count}, " +
//        //       $"groupVertexBuffers={groupVertexBuffers.Count}, " +
//        //       $"filtered={filteredCodesCount}, " +
//        //       $"codesLength={codesLength}");

//        if (groupVertexBuffers.Count != listCodes.Count)
//        {
//            //AGGLog($"MISMATCH: visual={groupVertexBuffers.Count}, validDM={listCodes.Count}, " +
//            //       $"отфильтровано={groupVertexBuffers.Count - listCodes.Count}");
//        }

//        var aggregationWorkType =  ;
//        var rawCount            =  ;
//        var countInRaw          =  ;

//        // AGGLog($"Настройки: statusType={_statusType}, aggWorkType={aggregationWorkType}, " + $"rawCount={rawCount}, countInRaw={countInRaw} ");

//        if (_statusType == CameraGroupTrueStatusType.Aggregate)
//        {

//            // AGGLog("Ветка: statusType == Aggregate");

//            if (aggregationWorkType == (int) AggregationWorkType.ConfirmationAggregationCodeFromScanner)
//            {
//                // AGGLog("Ветка: aggWorkType == Confirmation");

//                if (rawCount > 0 && countInRaw > 0)
//                {
//                    // AGGLog($"Ветка: rawCount>0 && countInRaw>0 ({rawCount}×{countInRaw}={rawCount * countInRaw})");

//                    if (groupVertexBuffers.Count > 0 && groupVertexBuffers.Count != countInRaw)
//                    {
//                        // AGGLog($"Камера с координатами: {groupVertexBuffers.Count}/{countInRaw} → ошибка, выход");
//                        // AGGNotify($"Ошибка: в кадре {groupVertexBuffers.Count} кодов, ожидалось {countInRaw}", true);

//                        AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                        AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);

//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count, countInRaw * rawCount,
//                            "отсутствует", $"Количество кодов в ряду не верное: {groupVertexBuffers.Count}/{countInRaw}", false, false);
//                        return Result.Ok();
//                    }

//                    if (listCodes.Count != countInRaw)
//                    {
//                        //AGGLog($"Валидных кодов {listCodes.Count}/{countInRaw} → ошибка, выход " +
//                        //       $"(отфильтровано: {filteredCodesCount})");
//                        // AGGNotify($"Ошибка: валидных кодов {listCodes.Count}/{countInRaw}, отфильтровано {filteredCodesCount}", true);

//                        AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                        AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);

//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawWithAvalonia(groupVertexBuffers), listCodes.Count, countInRaw * rawCount,
//                            "отсутствует",
//                            $"Количество валидных кодов в ряду не верное: {listCodes.Count}/{countInRaw}. " +
//                            $"Отфильтровано (SSCC/чужой GTIN): {filteredCodesCount}",
//                            false, false);
//                        return Result.Ok();
//                    }

//                    var currentAggregationM = AggregationWorkQueue
//                        .GetCurrentMeet(RefSettingsModel.GetInstance().CurrentParty.Id.ToString(),
//                        countInRaw * rawCount, out var resultOfGettingCurrentMeet);

//                    if (!resultOfGettingCurrentMeet.Successfully)
//                    {
//                        // AGGLog($"GetCurrentMeet FAIL: {resultOfGettingCurrentMeet.Reason}");
//                        // AGGNotify("Ошибка получения текущей агрегации: " + resultOfGettingCurrentMeet.Reason, true);
//                        return Result.Ok();
//                    }

//                    // AGGLog($"GetCurrentMeet OK. InternalCodes.Count={currentAggregationM.InternalCodes?.Count ?? 0}");

//                    if (listCodes.Count == 0)
//                    {
//                        foreach (var dCode in datas)
//                        {
//                            var codeDatas = dCode.Split(" ");
//                            if (codeDatas.Length > 1) listCodes.Add(codeDatas[0]);
//                        }
//                        //  AGGLog($"listCodes был пуст — восстановлен из datas: {listCodes.Count}");
//                    }

//                    bool codesERROR     = false;
//                    string errorMessage = string.Empty;

//                    var currentPartyId = RefSettingsModel.GetInstance().CurrentParty.Id.ToString();
//                    var limit          = countInRaw * rawCount;
//                    var totalCount     = currentAggregationM.InternalCodes.Count + listCodes.Count;

//                    // AGGLog($"totalCount={totalCount} (InternalCodes={currentAggregationM.InternalCodes.Count} + listCodes={listCodes.Count}), limit={limit}");

//                    Dictionary<string, DataMatrix>? codesDict = addToDbVariant ? null : DataMatrix.GetByCodes(listCodes, RefSettingsModel.GetInstance().CurrentParty.Gtin);

//                    var queues        = AggregationWorkQueue.GetWhereInternalCodesIntersect(listCodes);
//                    var codesInQueues = new HashSet<string>(StringComparer.Ordinal);

//                    foreach (var q in queues)
//                    {
//                        if (q.InternalCodes == null) continue;
//                        foreach (var c in q.InternalCodes) codesInQueues.Add(c);
//                    }

//                    // AGGLog($"Пересечений с очередью: {codesInQueues.Count}");

//                    if (totalCount > limit)
//                    { 
//                        // AGGLog($"totalCount({totalCount}) > limit({limit}) → Reject");
//                        // AGGNotify("Ошибка: кодов больше, чем задано", true);

//                        AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                        AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);

//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawWithAvalonia(groupVertexBuffers), totalCount, limit,
//                            "отсутствует", "Ошибка! Количество кодов больше заданого.", false, false);
//                        return Result.Ok();
//                    }
//                    else if (totalCount == limit)
//                    {

//                        // AGGLog("Ветка: totalCount == limit");

//                        if (addToDbVariant)
//                        {
//                            // AGGLog("Проверки ЧЗ + вложенность (addToDbVariant=true)");
//                            var allCodesForNesting = (currentAggregationM.InternalCodes ?? new List<string>())
//                                .Concat(listCodes).ToList();

//                            if (!CheckCodesInCZ(listCodes, groupVertexBuffers, out var czErr))
//                            {
//                                codesERROR = true;
//                                errorMessage = czErr;
//                                // AGGLog($"CheckCodesInCZ FAIL: {czErr}");
//                            }
//                            else if (!CheckNesting(allCodesForNesting, groupVertexBuffers, out var nestErr))
//                            {
//                                codesERROR = true;
//                                errorMessage = nestErr;
//                                // AGGLog($"CheckNesting FAIL: {nestErr}");
//                            }
//                            else
//                            {
//                                // AGGLog("Проверки ЧЗ + вложенность пройдены");
//                            }
//                        }
//                        else
//                        {

//                            // AGGLog("Проверки по БД (addToDbVariant=false) — с labels");

//                            foreach (var code in listCodes)
//                            {
//                                DataMatrix? dm;
//                                if (!codesDict!.TryGetValue(code, out dm))
//                                {
//                                    codesERROR = true;
//                                    errorMessage = "Ошибка! Один или несколько кодов отсутствуют в системе";
//                                    MarkErrors(groupVertexBuffers, code, label: "НЕТ В БД");
//                                    //  AGGLog($"Код не найден в БД: {Shorten(code)}");
//                                }
//                                else
//                                {
//                                    if ((int) dm.Status < (int)DataMatrixStatus.Applied)
//                                    {
//                                        codesERROR = true;
//                                        errorMessage = "Ошибка! Один или несколько кодов не верифицированы";
//                                        MarkErrors(groupVertexBuffers, code, label: "НЕ ВЕРИФ.");
//                                        //  AGGLog($"Не верифицирован: {Shorten(code)} статус {dm.Status}");
//                                    }
//                                    else if ((int)dm.Status == (int)DataMatrixStatus.NotApplied)
//                                    {
//                                        codesERROR = true;
//                                        errorMessage = "Ошибка! Один или несколько кодов не верифицированы";
//                                        MarkErrors(groupVertexBuffers, code, label: "НЕ ВЕРИФ.");
//                                        //  AGGLog($"Не верифицирован: {Shorten(code)} статус {dm.Status}");
//                                    }
//                                    else if ((int)dm.Status == (int)DataMatrixStatus.Dropout)
//                                    {
//                                        codesERROR = true;
//                                        errorMessage = "Ошибка! Один или несколько кодов списаны СУЗом";
//                                        MarkErrors(groupVertexBuffers, code, label: "НЕ ВЕРИФ.");
//                                        //  AGGLog($"Не верифицирован: {Shorten(code)} статус {dm.Status}");
//                                    }

//                                    if (!string.Equals(dm.Gtin, RefSettingsModel.GetInstance().CurrentParty.Gtin))
//                                    {
//                                        codesERROR = true;
//                                        errorMessage = "Ошибка! GTIN ";
//                                        MarkErrors(groupVertexBuffers, code, label: "ЧУЖОЙ GTIN");
//                                        // AGGLog($"GTIN mismatch: {Shorten(code)}");
//                                    }

//                                    if (!string.IsNullOrEmpty(dm.ParrentCode))
//                                    {
//                                        codesERROR = true;
//                                        errorMessage = "Ошибка! Код уже есть в коробе с номером: " + dm.ParrentCode;
//                                        MarkErrors(groupVertexBuffers, code, orange: true, label: "УЖЕ СОБРАН");
//                                        //  AGGLog($"Уже собран: {Shorten(code)} родитель {dm.ParrentCode}");
//                                    }
//                                }

//                                if (codesInQueues.Contains(code))
//                                {
//                                    codesERROR = true;
//                                    errorMessage = "Коды уже зарегестрированы в очереди присвоения";
//                                    MarkErrors(groupVertexBuffers, code, orange: true, label: "В ОЧЕРЕДИ");
//                                    // AGGLog($"В очереди: {Shorten(code)}");
//                                }
//                            }

//                            if (!codesERROR)
//                            {

//                                if (!CheckRemoteArms(listCodes, groupVertexBuffers, out var remoteErr))
//                                {
//                                    codesERROR = true;
//                                    errorMessage = remoteErr;
//                                    // AGGLog($"CheckRemoteArms FAIL: {remoteErr}");
//                                }
//                            }
//                        }

//                        if (codesERROR)
//                        {

//                            // AGGLog($"codesERROR=true → Reject. {errorMessage}");
//                            // AGGNotify("Ошибка проверки: " + errorMessage, true);

//                            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                            AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);

//                            DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                DrawWithAvalonia(groupVertexBuffers), 0, limit,
//                                "отсутствует", errorMessage, false, false);
//                            return Result.Ok();
//                        }

//                        // AGGLog("Все проверки пройдены — запуск печати");
//                        // AGGNotify($"Агрегация собрана: {totalCount} кодов — запуск печати SSCC");

//                        #region print

//                        string printedCode = null;

//                        _ = Task.Run(async () =>
//                        {
//                            try
//                            {

//                                var printerViewModel = RefViewScreen.GetInstance().PrintersView.ViewModel.PrinterViews.FirstOrDefault();
//                                if (printerViewModel == default) return;
//                                if (printerViewModel.GetViewModel().Printer.ProtocolType != PrinterProtocolType.EZPL_Driver) return;

//                                var settings = RefSettingsModel.GetInstance();
//                                var currentParty = settings.CurrentParty;
//                                if (currentParty == null) return;

//                                var firstLine = settings.FirstLine_PrinterTemplate ?? "";
//                                var secondLine = settings.SecondLine_PrinterTemplate ?? "";
//                                var communicationModel = printerViewModel.GetViewModel().CommunicationModel.ProtocolImpl;

//                                var taskToPrint = new TaskToPrint { Tasks = new() };

//                                if (currentParty.PartyType == PartyType.AggregationCodes)
//                                {
//                                    var dmGroup = DataMatrix.GetFree(currentParty, out var res);
//                                    if (res.Successfully)
//                                    {
//                                        dmGroup.Status = DataMatrixStatus.Printer;
//                                        dmGroup.Update();
//                                        printedCode = dmGroup.Code;
//                                        taskToPrint.Tasks.Add(communicationModel.GetCommandOnPrint(dmGroup.Code, firstLine, secondLine));
//                                    }
//                                }
//                                else if (currentParty.PartyType == PartyType.Full)
//                                {
//                                    var aggType = settings.AggregationSpecification;
//                                    var sscc = aggType == AggregationType.Box
//                                        ? SSCCPool.TakeBox(out var res)
//                                        : SSCCPool.TakePallet(out res);

//                                    if (res.Successfully && sscc != null)
//                                    {
//                                        printedCode = sscc.Code;
//                                        taskToPrint.Tasks.Add(communicationModel.GetCommandOnPrint(sscc.Code, firstLine, secondLine));
//                                    }
//                                }
//                                else
//                                {

//                                    var aggType = settings.AggregationSpecification;
//                                    var sscc = aggType == AggregationType.Box
//                                        ? SSCCPool.TakeBox(out var res)
//                                        : SSCCPool.TakePallet(out res);

//                                    if (res.Successfully && sscc != null)
//                                    {
//                                        printedCode = sscc.Code;
//                                        taskToPrint.Tasks.Add(communicationModel.GetCommandOnPrint(sscc.Code, firstLine, secondLine));
//                                    }
//                                }

//                                await _printQueue.Writer.WriteAsync(taskToPrint);

//                                try
//                                {

//                                    var screen = DrawMessageScreen(
//                                        $"КОД ОТПРАВЛЕН\nНА ПЕЧАТЬ\n\n{(string.IsNullOrEmpty(printedCode) ? "(без SSCC)" : printedCode)}",
//                                        Colors.LimeGreen, 3072, 2048, 140);

//                                    DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                        screen, 0, 0, "", "Код отправлен на печать", false, false);
//                                }
//                                catch { }
//                            }
//                            catch (Exception ex)
//                            {
//                                LogService.LogErrorMessageAsync("PrintTask", ex.Message, LogSource.ARM, false);
//                            }
//                        });
//                        #endregion

//                        // Должен быть флаг блокировки для группы  
//                        var scannerView = RefViewScreen.GetInstance().ScannersView.ViewModel.ScannerViews.FirstOrDefault();
//                        if (scannerView != default && !_lockScannerFunction) scannerView.GetViewModel().RefreshFunctionType(ScannerFunctionType.VerificationSSCC);

//                        DeviceDataSharing.OnPrintCmd_Aggregation_Detected?.Invoke(1);
//                        currentAggregationM.InternalCodes.AddRange(listCodes);
//                        currentAggregationM.CountCodes = currentAggregationM.InternalCodes.Count;
//                        currentAggregationM.Status = AggregationQueueStatus.ReadyToGetSSCC_FromScanner; //  
//                        currentAggregationM.Update();

//                        // AGGLog($"Очередь обновлена: InternalCodes={currentAggregationM.InternalCodes.Count}, " + $"Status={currentAggregationM.Status}");

//                        Dispatcher.UIThread?.Invoke(() => RefViewScreen.GetInstance().MainView.GetViewModel()
//                            .AddMessage(@"Ожидание присвоения агрегационного кода (сканер)", false, true));

//                        _ = Task.Run(() => DeviceDataSharing.OnRawChanged_DbCommand?.Invoke(RefSettingsModel.GetInstance().RawSettings_TableNumber, 18));

//                        Dispatcher.UIThread?.Invoke(() => RefViewScreen.GetInstance().MainView.GetViewModel()
//                            .AddMessage(@"Сброс параметров ряда", false));

//                        //DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                        //    DrawWithAvalonia(groupVertexBuffers), currentAggregationM.InternalCodes.Count, limit,
//                        //    "отсутствует", "", false, false);
//                        //  AGGLog("Выход: успех, ожидание SSCC");
//                    }
//                    else if (totalCount < limit)
//                    {
//                        //  AGGLog($"Ветка: totalCount({totalCount}) < limit({limit})");

//                        if (rawCount == 1)
//                        {
//                            // AGGLog($"Неполный ряд (rawCount=1, {totalCount}/{limit}) → отбраковка БЕЗ проверки ЧЗ");
//                            // AGGNotify($"Ошибка: неполный ряд ({totalCount}/{limit} кодов)", true);

//                            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                            AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);

//                            DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                DrawWithAvalonia(groupVertexBuffers), 0, limit,
//                                "отсутствует", $"Неполный ряд: {totalCount}/{limit}", false, false);
//                            return Result.Ok();
//                        }

//                        if (listCodes.Count != countInRaw)
//                        {

//                            // AGGLog($"Неполный текущий ряд ({listCodes.Count}/{countInRaw}, rawCount={rawCount}) → отбраковка БЕЗ ЧЗ");
//                            // AGGNotify($"Ошибка: неполный ряд ({listCodes.Count}/{countInRaw} кодов)", true);

//                            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                            AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);

//                            DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                DrawWithAvalonia(groupVertexBuffers), listCodes.Count, limit,
//                                "отсутствует", $"Неполный ряд: {listCodes.Count}/{countInRaw}", false, false);

//                            return Result.Ok();
//                        }

//                        bool codeERROR = false;
//                        string errorMessageLocal = string.Empty;

//                        if (addToDbVariant)
//                        {
//                            // AGGLog("Проверка ЧЗ (без вложенности)");
//                            if (!CheckCodesInCZ(listCodes, groupVertexBuffers, out var czErr))
//                            {
//                                codeERROR = true;
//                                errorMessageLocal = czErr;
//                                // AGGLog($"CheckCodesInCZ FAIL: {czErr}");
//                            }
//                        }
//                        else
//                        { 
//                            // AGGLog("Проверки по БД (промежуточный ряд, с labels)");
//                            foreach (var code in listCodes)
//                            {
//                                if (!codesDict!.TryGetValue(code, out var dm))
//                                {
//                                    codeERROR = true;
//                                    errorMessageLocal = "Один или несколько кодов отсутствуют в системе";
//                                    MarkErrors(groupVertexBuffers, code, label: "НЕТ В БД");
//                                    //  AGGLog($"Не найден: {Shorten(code)}");
//                                }
//                                else
//                                {
//                                    if (dm.Status != DataMatrixStatus.Applied)
//                                    {
//                                        codeERROR = true;
//                                        errorMessageLocal = "Один или несколько кодов не верифицированы";
//                                        MarkErrors(groupVertexBuffers, code, label: "НЕ ВЕРИФ.");
//                                        // AGGLog($"Не верифицирован: {Shorten(code)}");
//                                    }

//                                    if (dm.PartyId != currentPartyId)
//                                    {
//                                        codeERROR = true;
//                                        errorMessageLocal = "Ошибка проверки партии";
//                                        MarkErrors(groupVertexBuffers, code, label: "ЧУЖАЯ ПАРТИЯ");
//                                        // AGGLog($"Не из партии: {Shorten(code)}");
//                                    }

//                                    if (!string.IsNullOrEmpty(dm.ParrentCode))
//                                    {
//                                        codeERROR = true;
//                                        errorMessageLocal = "Ошибка! Код уже есть в коробе с номером: " + dm.ParrentCode;
//                                        MarkErrors(groupVertexBuffers, code, orange: true, label: "УЖЕ СОБРАН");
//                                        //  AGGLog($"Уже собран: {Shorten(code)}");
//                                    }
//                                }

//                                if (codesInQueues.Contains(code))
//                                {
//                                    codeERROR = true;
//                                    errorMessageLocal = "Коды уже зарегестрированы в очереди присвоения";
//                                    MarkErrors(groupVertexBuffers, code, orange: true, label: "В ОЧЕРЕДИ");
//                                    //  AGGLog($"В очереди: {Shorten(code)}");
//                                }
//                            }

//                            if (!codeERROR)
//                            {
//                                if (!CheckRemoteArms(listCodes, groupVertexBuffers, out var remoteErr))
//                                {
//                                    codeERROR = true;
//                                    errorMessageLocal = remoteErr;
//                                    // AGGLog($"CheckRemoteArms FAIL: {remoteErr}");
//                                }
//                            }
//                        }

//                        if (codeERROR)
//                        {
//                            // AGGLog($"codeERROR=true → Reject. {errorMessageLocal}");
//                            // AGGNotify("Ошибка проверки: " + errorMessageLocal, true);

//                            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                            AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);

//                            DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                DrawWithAvalonia(groupVertexBuffers), 0, limit,
//                                "отсутствует", errorMessageLocal, false, false);
//                            return Result.Ok();
//                        }

//                        currentAggregationM.InternalCodes.AddRange(listCodes);
//                        currentAggregationM.CountCodes = currentAggregationM.InternalCodes.Count;
//                        currentAggregationM.Update();

//                        var currentRaw = currentAggregationM.CountCodes / countInRaw;
//                        //  AGGLog($"Добавлено в очередь: InternalCodes={currentAggregationM.InternalCodes.Count}, " +
//                        // $"текущий ряд={currentRaw}");

//                        // AGGNotify($"Ряд добавлен: {currentAggregationM.CountCodes}/{limit} кодов");

//                        _ = Task.Run(() => DeviceDataSharing.OnRawChanged_DbCommand?.Invoke(RefSettingsModel.GetInstance().RawSettings_TableNumber, currentRaw));

//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count,
//                            countInRaw, "отсутствует", "", false, false);

//                        // AGGLog("Выход: ряд добавлен в очередь");
//                    }

//                    return Result.Ok();
//                }
//                else
//                {
//                    // AGGLog($"⚠ rawCount={rawCount} или countInRaw={countInRaw} == 0 → пропуск Confirmation");
//                    // AGGNotify($"Ошибка: настройки ряда не заполнены (rawCount={rawCount}, countInRaw={countInRaw})", true);
//                }

//                if (RefSettingsModel.GetInstance().CurrentParty.MaxQuantityDataMatricesInBox != null)
//                {
//                    // AGGLog("Ветка: MaxQuantityDataMatricesInBox");
//                    var maxInBox = (int)RefSettingsModel.GetInstance().CurrentParty.MaxQuantityDataMatricesInBox;
//                    // AGGLog($"maxInBox={maxInBox}, groupVertexBuffers={groupVertexBuffers.Count}, listCodes={listCodes.Count}");

//                    if (groupVertexBuffers.Count > 0 && groupVertexBuffers.Count != maxInBox)
//                    {
//                        //  AGGLog($"Визуал {groupVertexBuffers.Count}/{maxInBox} → ошибка");
//                        //  AGGNotify($"Ошибка: в кадре {groupVertexBuffers.Count} кодов, ожидалось {maxInBox}", true);

//                        AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                        AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);

//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count, maxInBox,
//                            "отсутствует", $"Количество кодов не верное: {groupVertexBuffers.Count}/{maxInBox}", false, false);
//                        return Result.Ok();
//                    }

//                    if (listCodes.Count == 0)
//                    {
//                        foreach (var dCode in datas)
//                        {
//                            var codeDatas = dCode.Split(" ");
//                            if (codeDatas.Length > 1) listCodes.Add(codeDatas[0]);
//                        }
//                    }

//                    if (addToDbVariant)
//                    {
//                        // AGGLog("Проверки ЧЗ + вложенность (maxInBox)");
//                        bool checkFailed = false;
//                        string checkMsg = "";

//                        if (!CheckCodesInCZ(listCodes, groupVertexBuffers, out var czErr))
//                        {
//                            checkFailed = true;
//                            checkMsg = czErr;
//                            AGGLog($"CheckCodesInCZ FAIL: {czErr}");
//                        }
//                        else if (!CheckNesting(listCodes, groupVertexBuffers, out var nestErr))
//                        {
//                            checkFailed = true;
//                            checkMsg = nestErr;
//                            // AGGLog($"CheckNesting FAIL: {nestErr}");
//                        }
//                        else
//                        {
//                            // AGGLog("Проверки пройдены");
//                        }

//                        if (checkFailed)
//                        {
//                            // AGGNotify("Ошибка проверки: " + checkMsg, true);
//                            AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                            DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count, maxInBox,
//                                "отсутствует", checkMsg, false, false);
//                            return Result.Ok();
//                        }
//                    }

//                    var queues = AggregationWorkQueue.GetAll(out var result);
//                    if (result.Successfully)
//                    {
//                        foreach (var code in listCodes)
//                        {
//                            foreach (var queue in queues)
//                            {
//                                if (queue.InternalCodes != null && queue.InternalCodes.Contains(code))
//                                {
//                                    // AGGLog($"Код уже в очереди: {Shorten(code)}");
//                                    // AGGNotify("Код уже в очереди присвоения SSCC", true);
//                                    AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                                    AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                                    DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                        DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count, maxInBox,
//                                        "отсутствует", "Коды уже зарегестрированы в очереди присвоения SSCC", false, false);
//                                    return Result.Ok();
//                                }
//                            }
//                        }
//                    }

//                    var aggregationsList = Aggregation.GetAll(out var resultGettingAggregations);
//                    if (resultGettingAggregations.Successfully)
//                    {
//                        foreach (var code in listCodes)
//                        {
//                            foreach (var agg in aggregationsList)
//                            {
//                                if (agg.InternalCodes != null && agg.InternalCodes.Contains(code))
//                                {
//                                    // AGGLog($"Код уже в агрегации: {Shorten(code)}");
//                                    // AGGNotify("Код уже был агрегирован ранее", true);
//                                    AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                                    AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                                    DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                        DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count, maxInBox,
//                                        "отсутствует", "Коды уже были агрегированы ранее", false, false);
//                                    return Result.Ok();
//                                }
//                            }
//                        }
//                    }

//                    var queueMeeting = AggregationWorkQueue.GetCurrentMeet(RefSettingsModel.GetInstance().CurrentParty.Id.ToString(), maxInBox, out result);



//                    if (result.Successfully && queueMeeting != null)
//                    {
//                        queueMeeting.AggregationType = AggregationType.Box;
//                        queueMeeting.InternalCodes.AddRange(listCodes);
//                        queueMeeting.Status = AggregationQueueStatus.ReadyToGetSSCC_FromScanner;
//                        queueMeeting.CountCodes = listCodes.Count;
//                        queueMeeting.Update();
//                        // AGGLog($"Очередь (maxInBox) обновлена: CountCodes={listCodes.Count}, Status={queueMeeting.Status}");
//                        // AGGNotify($"Ряд добавлен: {listCodes.Count}/{maxInBox}");
//                        DeviceDataSharing.AddFillBufferCmd(PrinterFunctionType.PrintSSCC, false);
//                    }

//                    DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                        DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count, maxInBox,
//                        "отсутствует", "", false, false);
//                    return Result.Ok();
//                }
//                else
//                {
//                    // AGGLog("⚠ Нет ни rawCount/countInRaw, ни MaxQuantityDataMatricesInBox → ошибка обработки");
//                    // AGGNotify("Ошибка: не настроены параметры агрегации (ряды и MaxInBox отсутствуют)", true);
//                    DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                        null, 0, countInRaw * rawCount, "отсутствует", "Ошибка обработки данных", false, false);
//                    return Result.Ok();
//                }
//            }
//            else if (aggregationWorkType == (int)AggregationWorkType.IncludeAggregationCodeInDatas)
//            {
//                //  AGGLog("Ветка: aggWorkType == IncludeAggregationCodeInDatas (только визуал)");
//                //  AGGNotify("Режим IncludeAggregationCodeInDatas: только визуал, коды НЕ сохраняются.", true);

//                try
//                {
//                    if (agregatedMultiplyCodesDetected)
//                    {
//                        // AGGLog("Считано более одного агрегата → ошибка");
//                        // AGGNotify("Считано более одного агрегата", true);
//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count,
//                            RefSettingsModel.GetInstance().CurrentParty.MaxQuantityDataMatricesInBox ?? 1000,
//                            "отсутствует", "Считано более одного агрегата", false, false);
//                        return Result.Ok();
//                    }

//                    if (groupVertexBuffers.Count > 0)
//                    {
//                        if (string.IsNullOrEmpty(aggregationCode))
//                        {
//                            // AGGLog("Отсутствует код агрегации → ошибка");
//                            //  AGGNotify("Отсутствует код агрегации", true);
//                            DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                null, 0, 1, "", "Отсутствует код агрегации", false, false);
//                            return Result.Ok();
//                        }
//                        else
//                        {
//                            // AGGLog($"Визуал отрисован: {groupVertexBuffers.Count - codesLength} кодов + агрегат");
//                            // AGGNotify($"Агрегат: {Shorten(aggregationVisualizationCode)}");
//                            DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                                DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count - codesLength,
//                                RefSettingsModel.GetInstance().CurrentParty.MaxQuantityDataMatricesInBox ?? 1000,
//                                string.IsNullOrEmpty(aggregationVisualizationCode) ? aggregationCode : aggregationVisualizationCode,
//                                "", false, false);
//                        }
//                    }
//                }
//                catch { }
//                return Result.Ok();
//            }
//            else
//            {
//                // AGGLog($"⚠ Неизвестный aggregationWorkType={aggregationWorkType}");
//                // AGGNotify($"Ошибка: неизвестный тип работы агрегации ({aggregationWorkType})", true);
//            }
//        }
//        else
//        {
//            AGGLog($"Ветка: statusType={_statusType} != Aggregate → старый путь");
//        }

//        // AGGLog($"Fallback: datas.Length={datas.Length}");

//        if (_statusType == CameraGroupTrueStatusType.Aggregate)
//        {
//            if (datas.Length != (RefSettingsModel.GetInstance().RawSettings_RawCount * RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw) + 1)
//            {
//                // AGGLog($"Fallback FAIL: datas.Length({datas.Length}) != expected+1");
//                // AGGNotify($"Ошибка: количество не соответствует", true);
//                AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                    DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count,
//                    RefSettingsModel.GetInstance().CurrentParty.MaxQuantityDataMatricesInBox ?? 1000,
//                    "отсутствует", "Количество не соответствует", false, false);
//                return MakeFalseActionType(out isVerifySuccess, out listCodes);
//            }
//        }
//        else
//        {

//            var _party = RefSettingsModel.GetInstance().CurrentParty;
//            var _maxInBox = _party?.MaxQuantityDataMatricesInBox;

//            int effectiveCountInRaw;
//            if (countInRaw > 0) effectiveCountInRaw = countInRaw;
//            else if (_maxInBox.HasValue && _maxInBox.Value > 0) effectiveCountInRaw = (int)_maxInBox.Value;
//            else effectiveCountInRaw = 0;

//            //  AGGLog($"[Fallback SendToQueue] effectiveCountInRaw={effectiveCountInRaw}, listCodes={listCodes.Count}");

//            if (effectiveCountInRaw <= 0)
//            {
//                // AGGLog("⚠ Не настроено");
//                //  AGGNotify("Ошибка: не настроены параметры", true);
//                AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                return MakeFalseActionType(out isVerifySuccess, out listCodes);
//            }

//            if (listCodes.Count != effectiveCountInRaw)
//            {
//                //  AGGLog($"Fallback FAIL: {listCodes.Count} != {effectiveCountInRaw}");
//                // AGGNotify($"Ошибка: {listCodes.Count} кодов, ожидалось {effectiveCountInRaw}", true);
//                //  AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                //AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                DeviceDataSharing.OnWarrningDetected?.Invoke($"11 CL {listCodes.Count} != CD {effectiveCountInRaw}");
//                return MakeFalseActionType(out isVerifySuccess, out listCodes);
//            }

//            {
//                var _dupQueues = AggregationWorkQueue.GetWhereInternalCodesIntersect(listCodes);
//                var _dupCodesInQueues = new HashSet<string>(StringComparer.Ordinal);
//                foreach (var _dq in _dupQueues)
//                {
//                    if (_dq.InternalCodes == null) continue;
//                    foreach (var _dc in _dq.InternalCodes) _dupCodesInQueues.Add(_dc);
//                }

//                if (_dupCodesInQueues.Count > 0)
//                {

//                    var _duplicates = listCodes.Where(c => _dupCodesInQueues.Contains(c)).Take(5).ToList();
//                    var _msg = $"Коды уже в очереди ({_dupCodesInQueues.Count} шт.): " + string.Join(", ", _duplicates.Select(Shorten));
//                    //  AGGLog($"[DUP-QUEUE] {_msg}");
//                    //  AGGNotify(_msg, true);
//                    foreach (var _code in listCodes) if (_dupCodesInQueues.Contains(_code)) MarkErrors(groupVertexBuffers, _code, orange: true, label: "В ОЧЕРЕДИ");
//                    AddAlarmOrWarning(AlarmOrWarning_Aggregation.DuplicateDetected_DataMatrix);
//                    AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                    DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                        DrawWithAvalonia(groupVertexBuffers), listCodes.Count, effectiveCountInRaw,
//                        "отсутствует", _msg, false, false);
//                    return MakeFalseActionType(out isVerifySuccess, out listCodes);
//                }
//                // AGGLog($"[DUP-QUEUE] OK");
//            }

//            {
//                var _aggDupResult = Aggregation.GetWhereInternalCodesIntersect(listCodes);
//                if (_aggDupResult != null && _aggDupResult.Count > 0)
//                {

//                    var _dupCodesInAggs = new HashSet<string>(StringComparer.Ordinal);
//                    foreach (var _code in listCodes)
//                        foreach (var _agg in _aggDupResult)
//                            if (_agg.InternalCodes != null && _agg.InternalCodes.Contains(_code)) { _dupCodesInAggs.Add(_code); break; }

//                    if (_dupCodesInAggs.Count > 0)
//                    {

//                        var _duplicates = _dupCodesInAggs.Take(5).ToList();
//                        var _msg = $"Коды уже в агрегациях ({_dupCodesInAggs.Count} шт.): " + string.Join(", ", _duplicates.Select(Shorten));
//                        // AGGLog($"[DUP-AGG] {_msg}");
//                        //  AGGNotify(_msg, true);
//                        foreach (var _code in _dupCodesInAggs) MarkErrors(groupVertexBuffers, _code, orange: true, label: "УЖЕ СОБРАН");
//                        AddAlarmOrWarning(AlarmOrWarning_Aggregation.DuplicateDetected_DataMatrix);
//                        AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawWithAvalonia(groupVertexBuffers), listCodes.Count, effectiveCountInRaw,
//                            "отсутствует", _msg, false, false);
//                        return MakeFalseActionType(out isVerifySuccess, out listCodes);
//                    }
//                    //  AGGLog($"[DUP-AGG] OK");
//                }
//                else
//                {
//                    // AGGLog($"[DUP-AGG] OK");
//                }
//            }


//            if (!CheckRemoteArms(listCodes, groupVertexBuffers, out var remoteErrSendQueue))
//            {

//                // AGGNotify(remoteErrSendQueue, true);
//                AddAlarmOrWarning(AlarmOrWarning_Aggregation.DuplicateDetected_DataMatrix);
//                AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                    DrawWithAvalonia(groupVertexBuffers), listCodes.Count, effectiveCountInRaw,
//                    "отсутствует", remoteErrSendQueue, false, false);
//                return MakeFalseActionType(out isVerifySuccess, out listCodes);
//            }

//            if (addToDbVariant)
//            {
//                // AGGLog("SendToQueueReadyOnGetSSCC: проверки ЧЗ + вложенность");

//                if (!CheckCodesInCZ(listCodes, groupVertexBuffers, out var czErr))
//                {
//                    //  AGGNotify("ЧЗ: " + czErr, true);
//                    //  AGGLog($"CheckCodesInCZ FAIL: {czErr}");
//                    AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                    AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                    return MakeFalseActionType(out isVerifySuccess, out listCodes);
//                }

//                if (!CheckNesting(listCodes, groupVertexBuffers, out var nestErr))
//                {
//                    //  AGGNotify("Вложенность: " + nestErr, true);
//                    // AGGLog($"CheckNesting FAIL: {nestErr}");
//                    AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                    AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                    return MakeFalseActionType(out isVerifySuccess, out listCodes);
//                }

//                //  AGGLog("Проверки пройдены — отправка в очередь");
//                listVerifyCodes.Clear();
//                listVerifyCodes.AddRange(listCodes);

//                partyId = RefSettingsModel.GetInstance().CurrentParty!.Id.ToString();
//                long.TryParse(partyId, out long partyID_long);

//                var aggregationResult = Aggregate(listVerifyCodes, aggregationCode, partyID_long);
//                // AGGLog($"Aggregate(SendToQueue) результат = {aggregationResult}");
//                //  AGGNotify($"Коды отправлены в очередь: {listCodes.Count} шт.");

//                return Result.Ok();
//            }
//        }

//        if (_statusType != CameraGroupTrueStatusType.Aggregate)
//        {
//            switch (_trueActionType)
//            {
//                default: break;
//                case CameraGroupTrueActionType.SendToPlcCmdOnMiss:
//                    NoReadCounter = 0;
//                    AddSolutionCmd_GroupAggregator(CmdSolution.Miss, CameraGroupAggregatorSolution.None);
//                    break;
//            }
//        }

//        listVerifyCodes.Clear();
//        listAppliedDms.Clear();

//        var startDateTimeRefreshed = DateTime.Now;

//        if (isVerifySuccess && !addToDbVariant)
//        {
//            for (int codeIndex = 0; codeIndex < listCodes.Count; codeIndex++)
//            {
//                string dmCodestr = listCodes[codeIndex];

//                if (_statusType == CameraGroupTrueStatusType.Aggregate)
//                {
//                    if (!string.Equals(dmCodestr.Substring(2, 14), RefSettingsModel.GetInstance().CurrentParty.Gtin))
//                    {
//                        // AGGLog($"Fallback: GTIN mismatch для {Shorten(dmCodestr)}");
//                        // AGGNotify("GTIN не соответствует выбранной партии", true);
//                        AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                        MakeFalseActionType(out var s, out var list);
//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(
//                            DrawWithAvalonia(groupVertexBuffers), groupVertexBuffers.Count - codesLength,
//                            RefSettingsModel.GetInstance().CurrentParty.MaxQuantityDataMatricesInBox ?? 1000,
//                            string.IsNullOrEmpty(aggregationVisualizationCode) ? aggregationCode : aggregationVisualizationCode,
//                            "GTIN не соответствует выбранной партии", false, false);
//                        return Result.Ok();
//                    }
//                }
//                else
//                {
//                    bool isValid = false;
//                    bool isDone = false;

//                    if (RefSettingsModel.GetInstance().VerServiceWorkType == VerficationServiceWorkType.VerificationInServerDatabase ||
//                        RefSettingsModel.GetInstance().VerServiceWorkType == VerficationServiceWorkType.VerificationInServerCache)
//                    {
//                        if (ConfigurationManager.VerificationService.IsConnected)
//                        {
//                            var searchType = ((int)RefSettingsModel.GetInstance().VerServiceWorkType).ToString();
//                            // AGGLog($"Fallback: верификация через сервер для {Shorten(dmCodestr)}");

//                            ConfigurationManager.VerificationService.ExecuteClientTaskAsync(
//                                dmCodestr + "|" + $"{searchType}",
//                                (processed, codeStatus) => { isValid = processed; isDone = true; })
//                                .ConfigureAwait(false);

//                            var cts = new CancellationTokenSource();
//                            cts.CancelAfter(10000);

//                            while (!cts.IsCancellationRequested)
//                            {
//                                cts.Token.ThrowIfCancellationRequested();
//                                try
//                                {
//                                    AddAlarmOrWarning(AlarmOrWarning_Aggregation.InternalException);
//                                    LogService.LogErrorMessageAsync("Ошибка верификации",
//                                        "Сервер верификации не ответил в течении 10 секунд.", LogSource.ARM, false);
//                                }
//                                catch { break; }
//                            }
//                        }
//                        else
//                        {
//                            // AGGLog("Fallback: сервер верификации не подключён");
//                            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_CONNECTED_SERVER_VERIFICATION);
//                        }
//                    }
//                    else
//                    {
//                        partyId = RefSettingsModel.GetInstance().CurrentParty!.Id.ToString();
//                        // AGGLog($"Fallback: проверка через БД {Shorten(dmCodestr)}");

//                        var DM = DataMatrix.Get(dmCodestr);

//                        if (DM.Result.Successfully == false)
//                        {
//                            // AGGLog($"Fallback: код не найден в БД {Shorten(dmCodestr)}");
//                            // AGGNotify("Код отсутствует в системе: " + Shorten(dmCodestr), true);
//                            // LogService.LogUserEventMessageAsync("Единичные КМ - ошибка: ", $"Код отстутствует в системе", LogSource.ARM, false);
//                            isVerifySuccess = false;
//                            AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                            return Result.Ok();
//                        }
//                        else
//                        {
//                            if (DM.PartyId != partyId)
//                            {
//                                // AGGLog($"Fallback: код не из партии {Shorten(dmCodestr)}");
//                                // AGGNotify("Код не принадлежит текущей партии: " + Shorten(dmCodestr), true);
//                                // LogService.LogUserEventMessageAsync("Единичные КМ - ошибка: ", $"Код не принадлежит текущей партии", LogSource.ARM, false);
//                                isVerifySuccess = false;
//                                AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                                return Result.Ok();
//                            }
//                            else if (DM.Status != DataMatrixStatus.Applied)
//                            {
//                                // AGGLog($"Fallback: код не верифицирован {Shorten(dmCodestr)} статус {DM.Status}");
//                                // AGGNotify("Код не верифицирован: " + Shorten(dmCodestr), true);
//                                LogService.LogUserEventMessageAsync("Единичные КМ - ошибка: ", $"Код не верифицирован", LogSource.ARM, false);
//                                isVerifySuccess = false;
//                                AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                                return Result.Ok();
//                            }
//                        }

//                        isValid = true;
//                    }

//                    if (!isValid)
//                    {
//                        // AGGLog($"Fallback: невалидный код {Shorten(dmCodestr)}");
//                        // AGGNotify("Код не верифицирован: " + Shorten(dmCodestr), true);
//                        LogService.LogUserEventMessageAsync("Агрегирование 4: ", $"ERRR", LogSource.ARM, false);
//                        isVerifySuccess = false;
//                        AddAlarmOrWarning(AlarmOrWarning_Aggregation.NOT_VERIFIED_DATAMATRIX);
//                        return Result.Ok();
//                    }
//                }

//                if (!string.IsNullOrEmpty(dmCodestr)) listVerifyCodes.Add(dmCodestr);
//            }
//        }

//        if (isVerifySuccess)
//        {
//            long partyID_long = -1;
//            if (!string.IsNullOrEmpty(partyId)) long.TryParse(partyId, out partyID_long);

//            // AGGLog($"Fallback: Aggregate({listVerifyCodes.Count} кодов)");
//            var aggregationResult = Aggregate(listVerifyCodes, aggregationCode, partyID_long);
//            // AGGLog($"Fallback: Aggregate результат = {aggregationResult}");
//        }
//        else
//        {
//            // AGGLog("Fallback: isVerifySuccess=false → MakeFalseActionType");
//            MakeFalseActionType(out var isSuccess, out var codes);
//        }

//        // AGGLog("===== END =====");
//        return Result.Ok();


//    }

//        #endregion


//    private void MarkErrors(List<Visual_Vertex_Buffers> groupVertexBuffers, string code, bool orange = false, string label = null)
//    {
//        foreach (var grB in groupVertexBuffers)
//        {
//            foreach (var buf in grB.buffers)
//            {
//                if (string.Equals(buf.CODE, code))
//                {
//                    buf.IS_ERROR_CODE = true;
//                    if (orange) buf.IS_ORANGE_COLOR = true;
//                    if (!string.IsNullOrEmpty(label)) buf.LABEL = label;
//                    return;
//                }
//            }
//        }
//    }

//    private Result MakeFalseActionType(out bool isVerifySuccess, out List<string> listCodes)
//    {

//        isVerifySuccess = false;
//        listCodes       = new List<string>();
         
//        switch (_falseActionType)
//        {
//            case CameraGroupFalseActionType.None:
//                NoReadCounter++;
//                if (NoReadCounter >= NO_READ_THREASHOLD)
//                {
//                    SetNoReadError();
//                    AddSolutionCmd_GroupAggregator(CmdSolution.Reject, CameraGroupAggregatorSolution.None);
//                    // AGGLog($"MakeFalseActionType: NOREAD threshold → Reject");
//                    return new Result(true, "NOREAD THREASHOLD");
//                }
//                // AGGLog($"MakeFalseActionType: NOREAD ({NoReadCounter}/{NO_READ_THREASHOLD})");
//                break;
//            case CameraGroupFalseActionType.BeilSieren:
//                 AddSolutionCmd_GroupAggregator(CmdSolution.None, CameraGroupAggregatorSolution.BellSieren);
//                // AGGLog("MakeFalseActionType: BeilSieren");
//                return new Result(true, "Кол-во кодов в ряде не соответствует");
//            case CameraGroupFalseActionType.SendRepeatedTrigger:
//                NoReadCounter++;
//                if (NoReadCounter >= NO_READ_THREASHOLD)
//                {
//                    SetNoReadError();
//                    // AGGLog("MakeFalseActionType: SendRepeatedTrigger → NOREAD threshold");
//                    return new Result(true, "NOREAD THREASHOLD");
//                }
//                AddSolutionCmd_GroupAggregator(CmdSolution.None, CameraGroupAggregatorSolution.SendRepeatedTrigger);
//                // AGGLog("MakeFalseActionType: SendRepeatedTrigger");
//                return new Result(true, "RPT_TRG");
//        }
//        return new Result(true, "NOREAD");
//    }

//    private static int NoReadCounter = 0;
//    private static int NO_READ_THREASHOLD = 5;


//    private static void SetNoReadError()
//    {
//        NoReadCounter = 0;
//        AddAlarmOrWarning(AlarmOrWarning_Aggregation.Error_CamGroup);
//    }


//    private bool Aggregate(List<string> listVerifyCodes, string aggregationCode, long partyId = -1)
//    {

//        NoReadCounter = 0; 
//        var dbSetting = ConfigurationManager.GetConnectionString(DbType.PostgeSql, DbTable.IkaMark, out var dbSettingResult);
//        bool isSuccesfuly = false;

//        switch (_statusType)
//        {
//            default: break;

//            case CameraGroupTrueStatusType.SendToTCScommand:
//                using (var context = new MainDbContext(dbSetting))
//                {

//                    if (partyId == -1) partyId = RefSettingsModel.GetInstance().CurrentPartyId;

//                    AggregationWorkQueue? queue = AggregationWorkQueue.GetCurrentMeet(partyId.ToString(),
//                       RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw * RefSettingsModel.GetInstance().RawSettings_RawCount,
//                        out var resultGettedMeeting);

//                    if (queue != null)
//                    {
//                        for (int verifiedCodeIndex = 0; verifiedCodeIndex < listVerifyCodes.Count; verifiedCodeIndex++)
//                        {
//                            string code = listVerifyCodes[verifiedCodeIndex];
//                            if (queue.MaxCountInAggregation <= queue.InternalCodes.Count)
//                            {
//                                queue.CountCodes = queue.InternalCodes.Count;
//                                queue.Status = AggregationQueueStatus.ReadyToPrintSSCC;
//                                var sscc = SSCC.Get(SSCCStatus.Free, AggregationType.Box, out var res);
//                                if (res.Successfully)
//                                {
//                                    queue.SSCC = sscc.Code;
//                                    sscc.Status = SSCCStatus.InFlicted;
//                                    sscc.Update();
//                                }
//                                else
//                                {
//                                    var s = new Utilities.CodeGenerators.GroupCodeGenerator();
//                                    s.Initialize();
//                                    var ssccCode = s.GenSSCC();
//                                    if (string.IsNullOrEmpty(ssccCode)) continue;
//                                    sscc = new SSCC() { Code = ssccCode, Status = SSCCStatus.InFlicted };
//                                    SSCC.Create(sscc);
//                                    queue.Status = AggregationQueueStatus.ReadyToPrintSSCC;
//                                    queue.SSCC = ssccCode;
//                                    queue.Update();
//                                }
//                                context.Entry(queue).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
//                                context.SaveChanges();
//                                queue = AggregationWorkQueue.GetCurrentMeet(partyId.ToString(), RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw * RefSettingsModel.GetInstance().RawSettings_RawCount, out resultGettedMeeting);
//                                queue.InternalCodes ??= new();
//                                queue.InternalCodes.Add(code);
//                                isSuccesfuly = true;
//                            }
//                            else queue.InternalCodes.Add(code);
//                        }

//                        if (queue != null)
//                        {
//                            if (queue.MaxCountInAggregation <= queue.InternalCodes.Count)
//                            {
//                                queue.CountCodes = queue.InternalCodes.Count;
//                                queue.Status = AggregationQueueStatus.ReadyToPrintSSCC;
//                                var sscc = SSCC.Get(SSCCStatus.Free, AggregationType.Box, out var res);

//                                if (res.Successfully)
//                                {
//                                    queue.SSCC = sscc.Code;
//                                    sscc.Status = SSCCStatus.InFlicted;
//                                    sscc.Update();
//                                }
//                                else
//                                {
//                                    AGGLog("Aggregate(TCS): нет свободных SSCC");
//                                    LogService.LogErrorMessageAsync("Ошибка группового агрегирования", "Нет свободных кодов SSCC", LogSource.Camera, false);
//                                    isSuccesfuly = false; break;
//                                }

//                                context.Entry(queue).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
//                                context.SaveChanges();
//                                queue = AggregationWorkQueue.GetCurrentMeet(partyId.ToString(), RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw * RefSettingsModel.GetInstance().RawSettings_RawCount, out resultGettedMeeting);
//                                queue.InternalCodes ??= new();
//                                isSuccesfuly = true;
//                            }
//                            queue.CountCodes = queue.InternalCodes.Count;
//                            context.Entry(queue).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
//                            context.SaveChanges();
//                        }
//                    }
//                }
//                break;

//            case CameraGroupTrueStatusType.SendToQueueReadyOnGetSSCC: // Функция отправки в ожидающую очередь 
//                try
//                {
//                    AggregationWorkQueue? queue = AggregationWorkQueue
//                            .GetCurrentMeet(partyId.ToString(),
//                            RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw * RefSettingsModel.GetInstance().RawSettings_RawCount,
//                            out var resultGettedMeeting);

//                    // AGGLog("Aggregate(Queue): старт");

//                    if (partyId == -1) partyId = RefSettingsModel.GetInstance().CurrentPartyId;

//                    if (queue != null)
//                    {
//                        for (int verifiedCodeIndex = 0; verifiedCodeIndex < listVerifyCodes.Count; verifiedCodeIndex++)
//                        {

//                            string code = listVerifyCodes[verifiedCodeIndex];
//                            queue.InternalCodes ??= new();
//                            if (queue.MaxCountInAggregation <= queue.InternalCodes.Count)
//                            {

//                                queue.CountCodes = queue.InternalCodes.Count;
//                                queue.Status = AggregationQueueStatus.ReadyToGetSSCC;
//                                queue.Update();

//                                queue = AggregationWorkQueue
//                                    .GetCurrentMeet(partyId.ToString(),
//                                    RefSettingsModel.GetInstance().RawSettings_CodesCountInRaw * RefSettingsModel.GetInstance().RawSettings_RawCount,
//                                    out resultGettedMeeting);

//                                if (queue != null)
//                                {
//                                    queue.InternalCodes ??= new();
//                                    queue.InternalCodes.Add(code);
//                                }
//                                else
//                                {
//                                    AGGLog("Aggregate(Queue): queue стал null после GetCurrentMeet");
//                                    LogService.LogErrorMessageAsync("AGGREGATION QUEUE IS NULL", "", LogSource.ARM, false);
//                                }
//                            }
//                            else queue.InternalCodes.Add(code);
//                        }

//                        if (queue != null)
//                        {

//                            queue.InternalCodes ??= new();
//                            if (queue.MaxCountInAggregation <= queue.InternalCodes.Count)
//                            {
//                                queue.CountCodes = queue.InternalCodes.Count;
//                                queue.Status = AggregationQueueStatus.ReadyToGetSSCC;
//                                _ = Task.Run(() => { try { DeviceDataSharing.FillBuffer_Remote(); } catch { } });
//                            }

//                            queue.CountCodes = queue.InternalCodes.Count;
//                            queue.Update();
//                        }

//                        isSuccesfuly = true;
//                        // AGGLog($"Aggregate(Queue): успех, InternalCodes={queue?.InternalCodes?.Count ?? 0}");
//                    }
//                    else
//                    {
//                        // AGGLog("Aggregate(Queue): queue == null");
//                        LogService.LogErrorMessageAsync("AGGREGATION QUEUE IS NULL", "", LogSource.ARM, false);
//                        isSuccesfuly = false;
//                    }
//                }
//                catch (Exception ex)
//                {
//                    isSuccesfuly = false;
//                    // AGGLog($"Aggregate(Queue) EXCEPTION: {ex.Message}");
//                    LogService.LogErrorMessageAsync("Ошибка группового агрегирования", ex.Message + $"\rInternal: {ex.InnerException?.Message}", LogSource.Camera, false);
//                    AddAlarmOrWarning(AlarmOrWarning_Aggregation.InternalException);
//                }
//                break;

//            case CameraGroupTrueStatusType.Aggregate:
//                if (!string.IsNullOrEmpty(aggregationCode))
//                {
//                    // AGGLog($"Aggregate(Aggregate): создание агрегации {Shorten(aggregationCode)}");

//                    var aggregationExistable = Aggregation.Get(aggregationCode, out var res);
//                    if (res.Successfully)
//                    {
//                        try { aggregationCode = aggregationCode.Substring(2, 14); } catch { }
//                        AGGLog("Aggregate(Aggregate): агрегация уже существует");
//                        AGGNotify("Агрегация с таким кодом уже была создана", true);
//                        DeviceDataSharing.OnGroupVisualizerImageGenerated?.Invoke(null, listVerifyCodes.Count,
//                            RefSettingsModel.GetInstance().CurrentParty.MaxQuantityDataMatricesInBox ?? 1000,
//                            aggregationCode, "Агрегация с таким кодом уже была создана", false, false);
//                        return true;
//                    }

//                    var aggregation = Aggregation.Create(new Aggregation()
//                    {
//                        InternalCodes = listVerifyCodes,
//                        Status = AggregationStatus.Meeting,
//                        Code = aggregationCode,
//                        DateTimeCreate = DateTime.Now,
//                        InternalCodesCount = listVerifyCodes.Count,
//                        PartyId = RefSettingsModel.GetInstance().CurrentPartyId.ToString(),
//                        Reserved = RefSettingsModel.GetInstance().AppSettings.Reservation,
//                        Type = AggregationType.Box,
//                        VeterinaryAccompanyingDocument = "Нет данных",
//                    });
//                    // AGGLog($"Aggregate(Aggregate): Create результат = {aggregation?.Successfully ?? false}");
//                }
//                break;
//        }
//        return isSuccesfuly;
//    }
//}


//public class Visual_Vertex_Buffer
//{

//    public Visual_Vertex_Buffer(int x, int y, int angle, bool isSSCC){
//        X = x; Y = y; Angle = angle; IsSSCC = isSSCC;
//    }

//    public int    X;
//    public int    Y;
//    public int    Angle;
//    public bool   IsSSCC;
//    public string CODE;
//    public string LABEL;
//    public bool   IS_ERROR_CODE;
//    public bool   IS_ORANGE_COLOR;
//}
