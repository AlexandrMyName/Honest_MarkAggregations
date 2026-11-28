using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Models;




public enum VerficationServiceWorkType
{

    [Description("Не используется")]
    None,

    [Description("Верификация в БД сервера")]
    VerificationInServerDatabase,

    [Description("Верификация в кеше сервера")]
    VerificationInServerCache,

    [Description("Верификация в ГИС МТ")]
    VerificationInGisMT,
}


public enum RUNTIME_BINDING_TYPE
{

    [Description("Без подстановки данных")]
    None,

    #region ПАРТИЯ
    [Description("GTIN партии")]
    PartyGtin,
    [Description("Название товара в партии")]
    ProductName,
    [Description("Тип партии")]
    PartyType,
    [Description("Название файла партии")]
    PartyFileName,
    #endregion

    #region КОДЫ  
    [Description("Код: КИТУ - короб - DataBar")]
    TransportCode_BOX,
    [Description("Код: КИТУ - паллет - DataBar")]
    TransportCode_PALLET,
    [Description("Код: КИГУ (Групповая упаковка - DataMatrix)")]
    GroupCode,
    [Description("Код: КИН - (Набор - DataMatrix)")]
    KitSetCode,
    [Description("Код: КИ (DataMatrix)")]
    DataMatrixCode,
    [Description("Код: Первая строка этикетки")]
    CodeFirstLine,
    [Description("Код: Вторая строка этикетки")]
    CodeSecondLine,
    #endregion

    [Description("Количество внутренних кодов агрегации")]
    InternalAggregationsCount,
    [Description("Количество КМ товара в партии вериф./в товарообороте")]
    DataMatrixCodes_Counter,
    [Description("Количество собранных коробов/групп/наборов в партии")]
    Boxes_Counter,
    [Description("Количество собранных паллет в партии")]
    Pallets_Counter,
    [Description("Идентификатор ВСД партии")]
    VSD_Number,
    [Description("Идентификатор партии (СУЗ)")]
    SUZ_PartyTradeNumber,
    [Description("Коментарий от оператора (Добавляется на странице партий)")]
    OperatorComment,
    [Description("Дата создания партии")]
    DatePartyCreation, // добавить колонки к партии   
    [Description("Дата создания заказа")]
    DateCreateOrder, // добавить колонки к партии  
    [Description("Дата производства")]
    DateProduction,
    [Description("Дата отправки отчётов о нанесении")]
    DateSendingToSUZ, // добавить колонки к партии  
    [Description("Дата ввода в оборот")]
    DateSendingIntoTunover, // добавить колонки к партии 
}

#region Вывод из оборота

public enum PARTY_ACTION_TYPE
{
    [Description("Аннулирование неиспользованных КМ")]
    AUTO_CANCELLATION,
    [Description("Корректировака остатков (ОСУ)")]
    BALANCE_CORRECTION,
    [Description("Выбытие по обязательной маркировки")]
    BEFORE_MARKING,
    [Description("Экспорт за пределы стран ЕАЭС")]
    BEYOND_EEC_EXPORT,
    [Description("Продажа по образцам")]
    BY_SAMPLES,
    [Description("Рекламации")]
    COMPLAINTS,
    [Description("Конфискация")]
    CONFISCATION,
    [Description("Утрата")]
    DAMAGE_LOSS,
    [Description("Повреждение / брак")]
    DEFECT,
    [Description("Демонстрационные образцы")]
    DEMO_SAMPLES,
    [Description("Выявлены ошибки описания товара")]
    DESCRIPTION_ERRORS,
    [Description("Уничтожение")]
    DESTRUCTION,
    [Description("Дистанционная продажа")]
    DISTANCE,
    [Description("Безвозмездная передача")]
    DONATION,
    [Description(" Трансграничная продажа в страны ЕАЭС")]
    EAS_TRADE,
    [Description("Возврат ранее экспортированного в ЕАЭС")]
    EEC_EXPORT_RETURN,
    [Description("Истечение срока годности")]
    EXPIRATION,
    [Description("Истечение срока годности (ТАБАК)")]
    EXPIRY,
    [Description(@" реализации товаров, приобретенных ранее в целях, несвязанных с их реализацией")]
    INTERNAL_RETURN,
    [Description(@" Аннулирование неиспользованных КМ по инициативе участника оборота товаров")]
    KM_CANCELLATION,
    [Description("Уничтожение")]
    KM_DESTROYED,
    [Description("Утрата")]
    KM_LOST,

    [Description(@" Испорчен / Испорчено либо  утеряно СИ с КМ")]
    KM_SPOILED,
    [Description(@" Испорчено либо утеряно СИ с КМ")]
    KM_SPOILED_OR_LOST,
    [Description(@"Возврат от конечного  покупателя (юр.лица / ИП)")]
    LEGAL_RETURN,
    [Description(@"Ликвидация")]
    LIQUIDATION,
    [Description(@"Утрата")]
    LOSS,
    [Description(@"Использование для медицинского применения")]
    MEDICAL_USE,
    [Description(@" Пересортица по кодам")]
    MISMATCH,
    [Description(@"Другое")]
    OTHER,
    [Description(@"Использование для собственных нужд")]
    OWN_USE,
    [Description(@"Списание для собственных нужд с уплатой акциза")]
    OWN_USE_EXCISE,
    [Description(@"Фасовка")]
    PACKING,
    [Description(@"Тестовые образцы")]
    PRODUCT_TESTING,
    [Description(@"Отзыв с рынка")]
    PRODUCT_RECALL,
    [Description(@"Использование для производственных целей")]
    PRODUCTION_USE,
    [Description(@"Лабораторные образцы")]
    QA_SAMPLES,
    [Description(@" Отзыв с рынка")]
    RECALL,
    [Description(@" Возврат товаров с поврежденным СИ / без СИ при дистанционном способе продажи")]
    REMOTE_SALE_RETURN,
    [Description(@" Розничная продажа")]
    RETAIL,
    [Description(@" Возврат товаров с повреждённым СИ / без СИ при розничной реализации")]
    RETAIL_RETURN,
    [Description(@"Возврат физическому лицу")]
    RETURN,
    [Description(@" Продажа по государственному (муниципальному) контракту")]
    STATE_CONTRACT,
    [Description(@" Продажа по сделке с государственной тайной")]
    STATE_SECRET,
    [Description(@"Утилизация")]
    UTILIZATION,
    [Description(@" Продажа через вендинговый аппарат")]
    VENDING,
    [Description(@" Использование для ветеринарного применения")]
    VETERINARY_USE,
    [Description(@" Аннулирование кодов остатков, описанных по короткому атрибутивному составу")]
    REMAINS_CANCELLATION,

}
#endregion


#region Email

public enum StatusSenderMessage : byte
{
    [Description("Не создано")]
    NOTCREATE = 0,
    [Description("Создано")]
    CREATED = 1,
    [Description("Не отправлено")]
    NOTSENT = 2,
    [Description("Отправлено")]
    SENT = 3,
    [Description("Ошибка")]
    ERROR = 4,
    [Description("Показать все")]
    ALL = 5
}

#endregion

#region UI / Interfaces

public enum MarkViewType
{
    Null,
    Parties,
    Reports,
    DataMatrices,
    Orders,
    Products,
    Main,
    AggregationVizualization
}

public enum CustomDialogType
{
    None,
    Warning,
    Info,
    Error,
    Notification,
    Attention,
}

public enum ButtonCustomType
{
    None,
    Yes,
    No,
    Ok,
}

public enum UI_Objects
{

    /// <summary>
    /// Администратор ЦРПТ (полный контроль + сервер, если есть)
    /// </summary>
    [Description("EllementsForAdmin")]
    EllementsForAdmin,
    [Description("EllementsForSystemEngeniear")]
    EllementsForSystemEngineer,
    [Description("EllementsForOperatorLineVerification")]
    EllementsForOperatorLineVerification,
    [Description("EllementsForOperatorLineAggregation")]
    EllementsForOperatorLineAggregation,
    [Description("EllementsForOperator_CRPT")]
    EllementsForOperatorCRPT,
}
#endregion

public enum IKAModuleType
{

    [Description("Верификация")]
    VerificationLine,
    [Description("Агрегация")]
    AggregationLine,
    [Description("Сервер ЦРПТ")]
    CRPT_LINE,
    [Description("Верификация с агрегацией")]
    AggregationWithVerification,
    [Description("Доступно все")]
    Full,
    [Description("Сервер")]
    SERVER,
}

public enum CodeTypeData
{
    UsePrinterFunction,
    SingleCode,
    GroupCode,
    Set,
    Transport_BOX,
    Transport_Pallet,
}

/// <summary> 
/// Виды разрешительных документов
/// </summary>
public enum ConformityType
{
    [Description("Без разрешительного документа")]
    None,
    [Description("Сертификат соответствия")]
    CONFORMITY_CERTIFICATE,
    [Description("Декларация о соответствии")]
    CONFORMITY_DECLARATION,
    [Description("Свидетельство о государственной регистрации")]
    STATE_REGISTRATION_CERTIFICATE

}

/// <summary>
/// Тип функции устройства (сканнер / камера)
/// </summary>
public enum FunctionType
{

    Null = 0,
    Verification = 1,
    Print = 2,
    Aggregation = 3,
    VerificationAndAggregation = 4,
    DeleteCode = 5,
    Other = 6,
    Visualization = 7,
    Transport = 8
}

/// <summary>  
///  Тип прокси ожиданя 2SCI P 
///  Использовать для брокеров/ сервисов по протоколам транспортным - TCP!!! 
///  Прикладным AMQP/ HTTP / HTTPS
///  Если UDP - логика может быть непредсказуемой
///  
/// В приоритете ПОД УКЭП и СЕРВИС СКАННЕРОВ (без брокера) . Какие то ожидающие объекты не выходящие за пределы ARM (API честного знака) 
/// </summary>
public enum RedirectTypeAlias
{
    None,
    /// <summary>
    /// Первичная установка / настройка приложения
    /// </summary>
    FirstSetup,
    /// <summary>
    /// Проверка лицензии
    /// </summary>
    CheckingLicense,
    /// <summary>
    /// Получение данных авторизации, для API честного знака
    /// </summary>
    GettingApiTokenData,
    /// <summary>
    ///  Получение кодов DataMatrix
    /// </summary>
    GettingCodes_DM,
    /// <summary>
    /// Получение кодов SSCC
    /// </summary>
    GettingCodes_SSCC,
    /// <summary>
    /// Отправка кодов DataMatrix
    /// </summary>
    SendingCodes_DM,
    /// <summary>
    /// Отправка кодов SSCC
    /// </summary>
    SendingCodes_SSCC,
}

/// <summary>
/// Шрифты
/// </summary>
public enum AppFontFamily
{
    [Description("Arial")]
    Arial,
    [Description("Times New Roman")]
    TimesNewRoman,
    [Description("Segoe UI")]
    SegoeUI,
    [Description("Calibri")]
    Calibri,
    [Description("Arial Black")]
    Arial_Black,
    [Description("Cambria")]
    Cambria,
    [Description("Microsoft YaHi")]
    Microsoft_YaHi,
    [Description("Anonymous Pro")]
    Anonymous_Pro,
    [Description("ITALIC Regular")]
    ITALIC_Regular,
    [Description("Yu Gothic UI")]
    Yu_Gothic_UI,
}

/// <summary>
/// Шрифты
/// </summary>
public enum StyleConsoleBar
{
    [Description("Белый")]
    White,
    [Description("Синий градиент")]
    BlueGradient,
}

/// <summary>
/// Шрифты
/// </summary>
public enum CodeTypeAlias
{

    [Description("Тип кода маркировки не выбран")]
    None,
    [Description("Укороченный код маркировки")]
    Small,
    [Description("Полный код маркировки")]
    SegoeUI,
}


/// <summary>
/// Алиас товарных групп Честного ЗНАКа.
/// Значение каждого члена совпадает с кодом товарной группы в БД
/// (справочник ЦРПТ «Список поддерживаемых товарных групп»).
///
/// Коды, отсутствующие в справочнике (18, 24, 29, 30, 46, 47, 55-58),
/// добавлены как «заглушки» ReservedNN — чтобы не было дыр в нумерации
/// и любое числовое значение из БД всегда мапилось в валидный enum-член.
/// В UI заглушки не показываются (фильтруются в ViewModel).
/// </summary>
public enum ProductGroupAlias : byte
{

    [Description("Не задана")]
    NuLL = 0,

    [Description("Лёгкая промышленность")]
    lp = 1,

    [Description("Обувные товары")]
    shoes = 2,

    [Description("Табачная продукция")]
    tobacco = 3,

    [Description("Духи и туалетная вода")]
    perfumery = 4,

    [Description("Шины и покрышки пневматические резиновые новые")]
    tires = 5,

    [Description("Фотокамеры (кроме кинокамер), фотовспышки и лампы-вспышки")]
    electronics = 6,

    // Код 7 отсутствует в актуальном справочнике, но использовался ранее.
    // Оставляем для обратной совместимости.
    [Description("Лекарственные препараты для медицинского применения")]
    pharma = 7,

    [Description("Молочная продукция")]
    milk = 8,

    [Description("Велосипеды и велосипедные рамы")]
    bicycle = 9,

    [Description("Медицинские изделия")]
    wheelchairs = 10,

    [Description("Алкоголь")]
    alcohol = 11,

    [Description("Альтернативная табачная продукция")]
    otp = 12,

    [Description("Упакованная вода")]
    water = 13,

    [Description("Товары из натурального меха")]
    furs = 14,

    [Description("Пиво, напитки, изготавливаемые на основе пива, слабоалкогольные напитки")]
    beer = 15,

    [Description("Никотиносодержащая продукция")]
    ncp = 16,

    [Description("Специализированная пищевая продукция и БАД к пище")]
    bio = 17,

    // Код 18 отсутствует в справочнике — резерв
    [Description("Резерв (код 18)")]
    Reserved18 = 18,

    [Description("Антисептики и дезинфицирующие средства")]
    antiseptic = 19,

    [Description("Корма для животных")]
    petfood = 20,

    [Description("Морепродукты")]
    seafood = 21,

    [Description("Безалкогольное пиво")]
    nabeer = 22,

    [Description("Соковая продукция и безалкогольные напитки")]
    softdrinks = 23,

    // Код 24 отсутствует в справочнике — резерв
    [Description("Резерв (код 24)")]
    Reserved24 = 24,

    [Description("Мясные изделия")]
    meat = 25,

    [Description("Ветеринарные препараты")]
    vetpharma = 26,

    [Description("Игры и игрушки для детей")]
    toys = 27,

    [Description("Радиоэлектронная продукция")]
    radio = 28,

    // Коды 29 и 30 отсутствуют в справочнике — резерв
    [Description("Резерв (код 29)")]
    Reserved29 = 29,

    [Description("Резерв (код 30)")]
    Reserved30 = 30,

    [Description("Титановая металлопродукция")]
    titan = 31,

    [Description("Консервированная продукция")]
    conserve = 32,

    [Description("Растительные масла")]
    vegetableoil = 33,

    [Description("Оптоволокно и оптоволоконная продукция")]
    opticfiber = 34,

    [Description("Косметика, бытовая химия и товары личной гигиены")]
    chemistry = 35,

    [Description("Печатная продукция")]
    books = 36,

    [Description("Бакалейная продукция")]
    grocery = 37,

    [Description("Фармацевтическое сырьё, лекарственные средства")]
    pharmaraw = 38,

    [Description("Строительные материалы")]
    construction = 39,

    [Description("Пожарная безопасность")]
    fire = 40,

    [Description("Отопительные приборы")]
    heater = 41,

    [Description("Кабельно-проводниковая продукция")]
    cableraw = 42,

    [Description("Моторные масла")]
    autofluids = 43,

    // motorOils = 43  ← УДАЛЕНО (дубликат значения)

    [Description("Полимерные трубы")]
    polymer = 44,

    [Description("Сладости и кондитерские изделия")]
    sweets = 45,

    // Коды 46 и 47 отсутствуют в справочнике — резерв
    [Description("Резерв (код 46)")]
    Reserved46 = 46,

    [Description("Резерв (код 47)")]
    Reserved47 = 47,

    [Description("Автозапчасти и комплектующие транспортных средств")]
    carparts = 48,

    [Description("Натуральный мех")]
    furslp = 49,

    [Description("Радиоэлектронная продукция. Электронные системы доставки никотина")]
    nicotindev = 50,

    [Description("Радиоэлектронная продукция. Ноутбуки и смартфоны")]
    gadgets = 51,

    [Description("Полуфабрикаты и замороженные продукты")]
    frozen = 52,

    [Description("Удобрения в потребительской упаковке")]
    fertilizers = 53,

    [Description("Товары для дома и интерьера")]
    homeware = 54,

    // Коды 55–58 отсутствуют в справочнике — резерв
    [Description("Резерв (код 55)")]
    Reserved55 = 55,

    [Description("Резерв (код 56)")]
    Reserved56 = 56,

    [Description("Резерв (код 57)")]
    Reserved57 = 57,

    [Description("Резерв (код 58)")]
    Reserved58 = 58,

    [Description("Пиротехнические изделия")]
    pyrotechnics = 59,
}


public enum UserRole : byte
{
    [Description("Оператор")]
    LineOperator,
    [Description("Оператор агрегации")]
    AggregationOperator,
    /// <summary>
    /// Все доступно (кроме view для администраторов и админа)
    /// </summary>
    [Description("Старший оператор")]
    SeniorOperator,
    [Description("Оператор ЦРПТ")]
    OperatorCRPT,
    [Description("Системыный инженер")]
    SystemEngineer,
    [Description("Администратор")]
    Admin,
}

/// <summary>
/// Тип данных - отбраковка / пропуск [БЛОК ДАННЫХ PLC AGGREGATION V_7 PROFINET]
/// </summary>
public enum Rejection_Aggregation_DataType : short
{
    /// <summary>
    ///  Нет поддержка связи
    /// </summary>
    None = 0,
    /// <summary>
    /// Пропуск
    /// </summary>
    Miss = 1,
    /// <summary>
    ///  Отбраковка - в проекте по агр
    /// </summary>
    Reject = 2,
}

///<summary>
/// Статусы отчетов
///</summary>
public enum ReportStatus
{

    #region Статусы отчетов СУЗ

    /// <summary>
    /// Пусто
    /// </summary>
    [Description("Не задан")]
    NULL,

    [Description("Отчёт обработан с ошибкой")]
    FAILED,

    /// <summary>
    /// В ПРОЕКТЕ
    /// </summary>
    [Description("В проекте")]
    DRAFT,

    /// <summary>
    /// РАССМАТРИВАЕМЫЙ
    /// </summary>
    [Description("Рассматривается")]
    PENDING,

    /// <summary>
    /// ОБРАБОТАННЫЙ
    /// </summary>
    [Description("Обработанный")]
    Processed,

    /// <summary>
    /// ПРОВЕРЯЕТСЯ
    /// </summary>
    [Description("Проверяется")]
    CHECK,

    /// <summary>
    /// Готов к отправке
    /// </summary>
    [Description("Готов к отправке")]
    ReadyToSend,

    /// <summary>
    /// Отклонен
    /// </summary>
    [Description("Отклонен")]
    REJECTED,

    /// <summary>
    /// Отправлен
    /// </summary>
    [Description("Отправлен")]
    SENT,

    /// <summary>
    /// Отправлен
    /// </summary>
    [Description("Отчёт обработан успешно")]
    SUCCESS,

    /// <summary>
    /// Отправлен
    /// </summary>
    [Description("Отчёт обрабатывается")]
    IN_PROGRESS,

    #endregion
    #region Статусы документов ГИС МП

    /// <summary>
    /// Проверяется
    /// </summary>
    [Description("Проверяется")]
    InProgress,

    /// <summary>
    /// Обработан
    /// </summary>
    [Description("Обработан")]
    CheckedOk,

    /// <summary>
    /// Обработан с ошибками
    /// </summary>
    [Description("Обработан с ошибками")]
    CheckedFail,

    /// <summary>
    /// Техническая ошибка
    /// </summary>
    [Description("Техническая ошибка")]
    ProcessingError,

    /// <summary>
    /// Принят (Только для документа "Отгрузка")
    /// </summary>
    [Description("Принят (отгрузка)")]
    Accepted,

    /// <summary>
    /// Аннулирован (Только для документа "Отгрузка" и документов ЭДО)
    /// </summary>
    [Description("Аннулирован (отгрузка / ЭДО)")]
    Cancelled,

    /// <summary>
    /// Ожидает приемку (Только для документа "Отгрузка". Устанавливается при успешной обработке документа "Отгрузка")
    /// </summary>
    [Description("Ожидает приемку (отгрузка)")]
    WaitAcceptance,

    /// <summary>
    /// Обработан с ошибками (Только для документа "Отгрузка" и документов ЭДО)
    /// </summary>
    [Description("Обработан с ошибками (отгрузка / ЭДО)")]
    ParseError,

    /// <summary>
    ///Ожидает регистрации участника в ГИС МТ (Только для документа "Отгрузка". Устанавливается при успешной обработке документа "Отгрузка товара" в сторону незарегистрированного участника)
    /// </summary>
    [Description("Ожидает регистрации участника в ГИС МТ (отгрузка)")]
    WaitParticipantRegistration,

    /// <summary>
    /// Ожидает продолжения обработки документа
    /// </summary>
    [Description("Ожидает продолжения обработки документа")]
    WaitForContinuation
    #endregion
}


public enum AlarmOrWarning_Aggregation
{

    [Description("Аварии отсутствуют")]
    None,
    [Description("Камера SSCC не считала код")]
    NoRead_CamSSCC,
    [Description("Ошибка группового считывания")]
    Error_CamGroup,
    [Description("Непредвиденная внутреняя ошибка приложения, создан ЛОГ, см. в сообщениях")]
    InternalException,
    [Description("Обнаружено повторное чтение кода DataMatrix")]
    DuplicateDetected_DataMatrix,
    [Description("Обнаружено повторное считывание, ранее напечатанного кода")]
    DuplicateDetected_SSCC,
    [Description("Очередь решений нарушена, данные с камеры SSCC не ожидались")]
    SSCC_QUEUE_ERROR,
    [Description("Нет свободных кодов агрегаций для коробов")]
    NO_SSCC_CODES_BOX,
    [Description("Нет свободных кодов агрегаций для паллет")]
    NO_SSCC_CODES_PALLET,
    [Description("Код DataMatrix не верифицирован")]
    NOT_VERIFIED_DATAMATRIX,
    [Description("Код агрегации не верефицирован")]
    NOT_VERIFIED_SSCC,
    [Description("Сервер верификации не подключен")]
    NOT_CONNECTED_SERVER_VERIFICATION,
    [Description("Авария ПЧ Конвейера")]
    Alarm_ConveyorPCH,
    [Description("Авария работы Конвейера")]
    Alarm_Conveyor,
    [Description("Нажат аварийный стоп")]
    Alarm_Stop_Detected,
    [Description("Залипание сигнала датчика схода в лоток")]
    Sensor_Signal_Stuck_In_The_Tray,
    [Description("Авария ПЧ Делителя")]
    Frequency_Converter_Failure,
    [Description("Переполнение шутов")]
    ShootsOverflow,
    [Description("Пауза системы")]
    SystemOnPause,
    [Description("Ошибка подключения к камере (ответ от ПЛК)")]
    CamPLC_ERROR,

    [Description("Время цикла нарушено")]
    TimeCycle_ERROR,
}

/// <summary>
/// Тип отчета
/// </summary>
public enum ReportType
{
    /// <summary>
    /// Не задано
    /// </summary>
    [Description("Не задан")]
    Null,
    ///<summary>
    ///Константа к типу отчета (Агрегация)
    ///</summary>
    [Description("Агрегация")]
    Aggregation,
    ///<summary>
    ///Константа к типу отчета (Утилизации)
    ///</summary>
    [Description("Нанесение")]
    Utilisation,
    ///<summary>
    ///Константа к типу отчета (Нанесение и ввод в оборот)
    ///</summary>
    [Description("Ввод в оборот")]
    SendIntoTurnover,
    [Description("Вывод из оборота")]
    IntroducedFromTurnover,
    ///<summary>
    ///Константа к типу отчета (Отбраковка)
    ///</summary>
    [Description("Отбраковка")]
    Dropout,
}

/// <summary>
/// Тип URL адреса (СУЗ, TrueApi...) используется в наименовании директории
/// </summary>
public enum TypeUrlAddress : byte
{
    Suz,
    TrueApi,
    GisMP
}

/// <summary>
/// Тип операции (Авторизация, ввод в оборот, запрос статусов КМ...) используется в наименовании директории
/// </summary>
public enum TypeHTTPOperation : byte
{
    GetVersion,
    Auth,
    Ping,
    CreateOrder,
    StatusOrders,
    StatusBuffer,
    CloseBuffer,
    GetCodesMark,
    GetBlocksCodesMark,
    GetKMRetry,
    SendUtilisationReport,
    SendDropoutReport,
    SendAggregationReport,
    GetAggregationInfo,
    GetReportStatus,
    GetCisesInfo,
    LpIntroduceGoods,
    IntegrationConnection,
    CloseOrder,
    GetReceiptOfReport,
    GetInfoOfProduct,
    GetGtinsWithINN
}

public enum DataMatrixType : byte
{

    [Description("Единичный КМ")]
    Single,
    [Description("Групповой КМ (КИГУ)")]
    Group,
    [Description("КМ Набора")]
    Set,
    [Description(@"Требуется синхронизация с ЛК ""ГИС МТ""")]
    RequiedSyncronizationInGisMT,
}

/// <summary> 
/// Статусы DataMatrix кода 
/// </summary>
public enum DataMatrixStatus : byte
{

    /// <summary>
    /// Значение отсутствует - 0
    /// </summary>
    [Description("Не задан")]
    Null,

    /// <summary>
    /// Свободен - 1
    /// </summary>
    [Description("Свободен")]
    Free,

    /// <summary>
    /// На принтере (либо отправлен в полиграфию) - 2
    /// </summary>
    [Description("Отправлен на печать")]
    Printer,

    /// <summary>
    /// Верифицирован
    /// </summary>
    [Description("Верифицирован")]
    Applied,

    /// <summary>
    /// не верифицирован
    /// </summary>
    [Description("Не верифицирован")]
    NotApplied,

    /// <summary>
    /// Не соответствует дата зашитая в коде и дата завершения срока годности
    /// </summary>
    [Description("Ошибка при валидации")]
    ErrorDate,

    /// <summary>
    /// Списан
    /// </summary>
    [Description("Списан СУЗом")]
    Dropout,

    /// <summary>
    /// Отправлен в СУЗ
    /// </summary>
    [Description("Отправлен в СУЗ")]
    PostedToSuz,

    /// <summary>
    /// Получен СУЗом (Принят в отчете о нанесении)
    /// </summary>
    [Description("Получен СУЗом")]
    TakedSuz,

    /// <summary>
    /// Отправлен в ГИС МП
    /// </summary>
    [Description("Отправлен в ГИС МТ")]
    PostedToGisMp,

    /// <summary>
    /// В товарообороте
    /// </summary>
    [Description("В товарообороте")]
    TradeTurnover,

    /// <summary>
    /// Выведен из товарооборота
    /// </summary>
    [Description("Выведен из товарооборота")]
    ReturnTradeTurnover,

    [Description("Отклонён СУЗ")]
    RejectedOfSuz,

    [Description("Закрыт ГИС МТ")]
    Closed,

    [Description("Отклонён ГИС МТ")]
    RejectedHonestSign,

    [Description(@"Требуется синхронизация с ЛК ""ГИС МТ""")]
    RequiedSynchronizationInGisMT,
}

/// <summary> 
/// Статусы очереди агрегаций 
/// </summary>
public enum AggregationQueueStatus : byte
{

    /// <summary>
    /// Значение отсутствует
    /// </summary>
    [Description("Не задан")]
    Null,
    /// <summary>
    /// Значение отсутствует
    /// </summary>
    [Description("Свободна")]
    Free,
    /// <summary>
    ///  Агрегация собирается
    /// </summary>
    [Description("Собирается")]
    Meeting,
    /// <summary>
    /// На принтере (либо отправлен в полиграфию)
    /// </summary>
    [Description("Собрана, в очереди на присвоение SSCC")]
    ReadyToGetSSCC,

    [Description("Собрана, присвоен SSCC , ждет печати")]
    ReadyToPrintSSCC,
    /// <summary>
    /// На принтере (либо отправлен в полиграфию)
    /// </summary>
    [Description("Собрана, в очереди на присвоение SSCC со сканнера")]
    ReadyToGetSSCC_FromScanner,
    /// <summary>
    /// Агрегация собрана
    /// </summary>
    [Description("Агрегация собрана")]
    Completed,
}

public enum AggregationType : byte
{
    /// <summary>
    /// Не задан
    /// </summary>
    [Description("Не задан")]
    None = 0,

    /// <summary>
    /// Контейнер
    /// </summary>
    [Description("Контейнер")]
    Container = 1,
    /// <summary>
    /// Паллет
    /// </summary>
    [Description("Паллет")]
    Pallet = 2,

    /// <summary>
    /// Коробка
    /// </summary>
    [Description("Коробка")]
    Box = 3,

    /// <summary>
    /// Код маркировки
    /// </summary>
    [Description("Код маркировки")]
    DataMatrix = 4,

    [Description("Групповая упаковка")]
    Group = 5,

    [Description("Набор")]
    Set = 6,

    [Description("Таможенный код")]
    ATK = 7,
}

public enum PalletAggregationType : byte
{
    /// <summary>
    /// Не задан
    /// </summary>
    [Description("Не задан")]
    None = 0,
    /// <summary>
    /// SSCC
    /// </summary>
    [Description("SSCC")]
    SSCC = 1,
    /// <summary>
    /// Код маркировки
    /// </summary>
    [Description("Код маркировки")]
    DataMatrix = 2,
}

 
public enum AggregationStatus : byte
{
    /// <summary>
    /// Значение отсутствует
    /// </summary>
    [Description("Не задан")]
    Null,

    [Description("Собирается")]
    Meeting,

    /// <summary>
    /// Агрегация собрана
    /// </summary>
    [Description("Собрана")]
    Complited,

    /// <summary>
    /// Отправлен в ГИС МП
    /// </summary>
    [Description("Отправлен в СУЗ")]
    PostedToSUZ,

    /// <summary>
    /// Отправлен в ГИС МП
    /// </summary>
    [Description("Отправлен в ГИС МТ")]
    PostedToGisMp,

    /// <summary>
    /// Принят СУЗ-ом
    /// </summary>
    [Description("Принят СУЗ")]
    AppliedSUZ,

    /// <summary>
    /// Принят честным знаком
    /// </summary>
    [Description("Принят честным знаком")]
    AppliedHonestSign,
}

///<summary> 
///Статусы бизнес заказа 
///</summary>
public enum OrderStatus
{
    /// <summary>
    /// Пусто
    /// </summary>
    [Description("Не задан")]
    NULL,
    ///<summary>
    ///Константа к orderStatus (Создан)
    ///</summary>
    [Description("Создан")]
    CREATED,
    ///<summary>
    ///Константа к orderStatus (Рассматривается)
    ///</summary>
    [Description("Рассматривается")]
    PENDING,
    ///<summary>
    ///Константа к orderStatus (Отклонен)
    ///</summary>
    [Description("Отклонен")]
    DECLINED,
    ///<summary>
    ///Константа к orderStatus (Одобрен)
    ///</summary>
    [Description("Одобрен")]
    APPROVED,
    ///<summary>
    ///Константа к orderStatus (Готов)
    ///</summary>
    [Description("Обработан успешно")]
    READY,
    /// <summary>
    /// ИСТЕКШИЙ
    /// </summary>
    [Description("Истек")]
    EXPIRED,
    ///<summary>
    ///Константа к orderStatus (Закрыт)
    ///</summary>
    [Description("Закрыт")]
    CLOSED
}

///<summary> 
///Статус буфера бизнес заказа 
///</summary>
public enum BufferStatus
{
    /// <summary>
    /// Пусто
    /// </summary>
    [Description("Не задан")]
    NULL,
    ///<summary>
    ///Ожидает
    ///</summary>
    [Description("Ожидает")]
    PENDING,
    ///<summary>
    ///Активный
    ///</summary>
    [Description("Активный")]
    ACTIVE,
    ///<summary>
    ///Израсходован
    ///</summary> 
    [Description("Израсходован")]
    EXHAUSTED,
    ///<summary>
    ///Отклонен
    ///</summary>
    [Description("Отклонен")]
    REJECTED,
    ///<summary>
    ///Закрыт
    ///</summary>
    [Description("Закрыт")]
    CLOSED
}


public enum SSCCPartyBinding : byte
{

    [Description("Не задан")]
    NULL,
    [Description("Короб")]
    Box,
    [Description("Паллет")]
    Pallet,
    [Description("Короб и паллет")]
    Full,
}

// SELECT* FROM "Aggregations"
// WHERE '000462016998200002227365' = ANY("InternalCodes");

// AggregationStatus == 2  (Собрана) 
// Коды Маркировки 000462016998200002227365 не найден(ы) (в 1099 ввел) 
// Коды Маркировки 000462016998200002227389 не найден(ы) (в 1099 ввел)  
// 000462016998200002226252 (В 1096)  - не найдены при (отправке 1099!!! ПАЛЛЕТЫ ) 

/// <summary>
/// Статус партии
/// </summary>
public enum PartyStatus : byte
{

    [Description("Не задан")]
    NULL,   // 0

    [Description("Создана")]
    Create,    // 1

    [Description("Получение кодов")]
    Prepare,   // 2

    [Description("Бизнес заказ отклонён")]
    Reject,    // 3

    [Description("Готова к производству")]
    ReadyToProduction,    // 4

    [Description("Производится")]
    Production,    // 5

    [Description("Производство завершено")]
    ProductionEnd,    // 6

    [Description("Готова к отправке в ЧЗ")]
    ReadyToSend,   // 7

    [Description("Отправлена в СУЗ")]
    SendedToSuz,   // 8

    [Description("Принята СУЗ")]
    AppliedOfSUZ,   // 9

    [Description("Отклонена СУЗ")]
    RejectedOfSUZ,     // 10

    [Description("Отклонена ГИС МТ")]
    RejectedOfGIZMP,   // 11

    [Description("В товарообороте [Единичные КМ]")]
    Turnover,   // 12

    [Description("Закрыта")]
    Closed,    // 13

    [Description("Производство (Эмуляция)")]
    EmulationOfProductLine,    // 14

    [Description("Отправка в СУЗ")]
    PartiallyPostedToSUZ,   // 15

    [Description("Частично принят СУЗ")]
    PartiallyTakedToSUZ,   // 16

    [Description("Отправка в ГИС МТ")]
    PartiallyPostedToGizMP,   // 17

    [Description("Частично принят ГИС МТ")]
    PartiallyTakedToGizMP,    // 18

    [Description("Обработка СУЗ/ ГИС МТ")]
    Processing,     // 19

    [Description("В типографии")]
    OnPrint, // 20

    [Description("Выведена из оборота")]
    IntroducedFromCirculation,  // 21 

    [Description("Архивирована")]
    Archived,  // 22

    [Description("В товарообороте [Единичные КМ + Агрегации]")]
    TurnoverFull,  // 23 

    [Description(@"Требуется синхронизация с ЛК ""ГИС МТ""")]
    RequiedSynchronizationInGisMT,
}


public enum SSCCStatus
{
    [Description("Нет")]
    No,
    [Description("Свободен")]
    Free,
    [Description("Занят")]
    Busy,
    [Description("На принтере")]
    OnPrinter,
    [Description("Нанесен")]
    InFlicted,
    [Description("Отправлен на устройство")]
    SendedToDevice,
}

/// <summary>
/// Спецификация
/// </summary>
public enum Specification : byte
{
    /// <summary>
    /// Сервер
    /// </summary>
    [Description("Спецификация 1")]
    Specification1 = 0,
    /// <summary>
    /// Линия 1
    /// </summary>
    [Description("Спецификация 2")]
    Specification2 = 1,
}

/// <summary>
/// Бронирование местоположения
/// </summary>
public enum Reservation : sbyte
{
    /// <summary>
    /// Местоположение не задано
    /// </summary>
    [Description("Не задано")]
    None = -1,
    /// <summary>
    /// Сервер
    /// </summary>
    [Description("Сервер")]
    Server = 0,
    /// <summary>
    /// Линия 1
    /// </summary>
    [Description("Линия 1")]
    Line1,
    /// <summary>
    /// Линия 2
    /// </summary>
    [Description("Линия 2")]
    Line2,
    /// <summary>
    /// Линия 3
    /// </summary>
    [Description("Линия 3")]
    Line3,
    /// <summary>
    /// Линия 4
    /// </summary>
    [Description("Линия 4")]
    Line4,
    /// <summary>
    /// Линия 5
    /// </summary>
    [Description("Линия 5")]
    Line5,
    /// <summary>
    /// Линия 6
    /// </summary>
    [Description("Линия 6")]
    Line6,
    /// <summary>
    /// Линия 7
    /// </summary>
    [Description("Линия 7")]
    Line7,
    /// <summary>
    /// Линия 8
    /// </summary>
    [Description("Линия 8")]
    Line8,
    /// <summary>
    /// Линия 9
    /// </summary>
    [Description("Линия 9")]
    Line9,
    /// <summary>
    /// Линия 10
    /// </summary>
    [Description("Линия 10")]
    Line10,
    /// <summary>
    /// Линия 11
    /// </summary>
    [Description("Линия 11")]
    Line11,
    /// <summary>
    /// Линия 12
    /// </summary>
    [Description("Линия 12")]
    Line12,

    #region 2.1.6 ADDED LINE SUBSD
    // rejected

    [Description("Линия 13")]
    Line13,
    [Description("Линия 14")]
    Line14,
    [Description("Линия 15")]
    Line15,
    [Description("Линия 16")]
    Line16,
    [Description("Линия 17")]
    Line17,
    [Description("Линия 18")]
    Line18,
    [Description("Линия 19")]
    Line19,
    [Description("Линия 20")]
    Line20,
    [Description("Линия 21")]
    Line21,
    [Description("Линия 22")]
    Line22,
    [Description("Линия 23")]
    Line23,
    [Description("Линия 24")]
    Line24,
    [Description("Линия 25")]
    Line25,
    [Description("Линия 26")]
    Line26,
    [Description("Линия 27")]
    Line27,
    [Description("Линия 28")]
    Line28,
    [Description("Линия 29")]
    Line29,
    [Description("Линия 30")]
    Line30,
    [Description("Линия 31")]
    Line31,
    [Description("Линия 32")]
    Line32,
    [Description("Линия 33")]
    Line33,
    [Description("Линия 36")]
    Line36,
    [Description("Линия 37")]
    Line37,
    [Description("Линия 38")]
    Line38,
    [Description("Линия 39")]
    Line39,
    [Description("Линия 40")]
    Line40,
    [Description("Линия 41")]
    Line41,
    [Description("Линия 42")]
    Line42,
    [Description("Линия 43")]
    Line43,
    [Description("Линия 44")]
    Line44,
    [Description("Линия 45")]
    Line45,
    [Description("Линия 46")]
    Line46,
    [Description("Линия 47")]
    Line47,
    [Description("Линия 48")]
    Line48,
    [Description("Линия 49")]
    Line49,
    [Description("Линия 50")]
    Line50,
    #endregion
    /// <summary>
    ///  Стадия отправки отчета СУЗ 
    /// </summary>
    [Description("Отправка отчетов в [СУЗ]")]
    SendedReportToSUZ,
    /// <summary>
    ///  Стадия отправки отчета СУЗ/True API
    /// </summary>
    [Description("Отправка отчетов в [ГИС МТ]")]
    SendedReportToGIZ_MP,
    /// <summary>
    ///  Стадия отправки отчета СУЗ 
    /// </summary>   
    [Description("[ГИС МТ]")]
    TakedGizMP,

    [Description("Резервация КМ")]
    RESERVATION,
}


//db884a8e-4687-44fc-af66-bb936a01cbbf
//34c34fe2-14fd-4253-8366-5bdadb6fad60
//ed0315f7-dc24-4ddc-9b2d-1ca29e0ec354
//464becd0-0d1b-47f1-b043-3efc409745e6
//06cba422-1b28-4dba-974a-56a471e35888
//7ffa2ef2-23d0-4f4a-a3ba-bf9fcd378c2a
//f21b12e9-d1e1-4e45-a571-f78da2c80392
//93ee9742-443b-47c5-9d5a-aebb8dee27dc
//d8e8a9c2-d28f-4dba-83e8-432169b2c40a
//1f8148e9-b0b9-4df5-afe8-23d7b61dfd59
//93d14f4c-a737-4319-ad0c-71f7590e1fed
//5c2442d1-70a1-4c6c-84f5-9c7b312eb40c
//a1c4cf8f-0bf5-429f-a056-5266a15f19e9


// 10
// 39 


//   SELECT "Code", "DateProduction", "ParrentCode", "ReportId_SUZ", "ReportId_TrueApi", "DateExpiration", "DateTimeEnd", "Reserved", "Status", "StatusReason", "Gtin", "VeterinaryAccompanyingDocument", "OrderId", "PartyId", "AggregationId", "AggregationCode_BOX", "AggregationCode_Pallet", "DM_Type"
//FROM public."DataMatrices" where "ReportId_TrueApi" = 'ed0315f7-dc24-4ddc-9b2d-1ca29e0ec354' 
// // or    "ReportId_TrueApi" = 'a1c4cf8f-0bf5-429f-a056-5266a15f19e9'
//or   "ReportId_TrueApi" ='93ee9742-443b-47c5-9d5a-aebb8dee27dc'
//or "ReportId_TrueApi" ='93d14f4c-a737-4319-ad0c-71f7590e1fed'
//or "ReportId_TrueApi" = '464becd0-0d1b-47f1-b043-3efc409745e6'


public enum DirectoryType : byte
{

    [Description("Удаленные директории")]
    RemoteDirectories,

    [Description("Расположение файлов с заказами")]
    ToProduction,

    [Description("Расположение файлов с отчётами")]
    FromProduction,

    [Description("Расположение резервных копий загруженных файлов")]
    UploadedFiles,

    [Description("Расположение резервных копий отправленных файлов")]
    Reports,

    [Description("CSV файлы")]
    CSVs,

    [Description("SSCC коды")]
    SSCCs,

    [Description("Сервис пром.контроллеров")]
    PlcService,

    [Description("Блоки данных")]
    DataBlocks,

    [Description("Расположение файлов с изображениями")]
    CamImages,

    [Description("Расположение файлов с кодами коробов")]
    BoxesCodes,
    [Description("Расположение файлов с кодами паллет")]
    PalletsCodes,

    [Description("Расположение файлов с отчётом (данные кол-во)")]
    ReportCounters,

    [Description("Расположение файлов с шаблонами IKAMark")]
    IKAMarkTemplates,
}

public enum DirectoryCategory : byte
{
    [Description("Не категории")]
    None,

    [Description("Удаленные")]
    Remote,

    [Description("Локальные")]
    Local,
}

public enum LogType : byte
{
    [Description("Событие")]
    Debug = 0,
    [Description("Уведомление")]
    Event = 1,
    [Description("Ошибка")]
    Error = 2,
    [Description("Авария")]
    Alarm = 3,
}

public enum LogSource : byte
{
    [Description("ARM")]
    ARM = 0,
    [Description("ПЛК")]
    PLK = 1,
    [Description("Камера")]
    Camera = 2,
    [Description("Сканер")]
    Scanner = 3,
    [Description("Принтер")]
    Printer = 4,
}

public enum ButtonType : byte
{
    Ok,
    YesNo,
}

public enum ServerUrlType : byte
{
    TestAuth,
    TestData,
    ProdAuth,
    ProdData
}

public enum CameraFunctionType : byte
{
    [Description("Функция не задана")]
    None,

    [Description("Верификация DataMatrix")]
    VerificationDataMatrix,


    [Description("Агрегирование DataMatrix")]
    GroupAggregationOfDataMatrix,

    [Description("{резерв}")]
    VerificationOfAllDataMatrix,

    [Description("Верификация и отбраковка")]
    VerificationAndRejectDataMatrix,

    [Description("Верефикация SSCC")]
    VerificationSSCC,

    [Description("Сортировка DataMatrix")]
    SortingDataMatrix,
}

/// <summary>
/// Функция сканнера
/// </summary>
public enum ScannerFunctionType : byte
{
    /// <summary>
    /// Функция не задана
    /// </summary>
    [Description("Не задано")]
    None,

    /// <summary>
    /// Верификация кода
    /// </summary>
    [Description("Идентификация кода SSCC")]
    IdentificationSSCC_Code,

    /// <summary>
    /// Добавление кода
    /// </summary>
    [Description("Добавление кода")]
    AddCode,

    /// <summary>
    /// Повтороная печать
    /// </summary>
    [Description("Repeat print")]
    RepeatPrint,

    /// <summary>
    /// Удаление агрегации
    /// </summary>
    [Description("Удаление кода")]
    DeleteCode,

    /// <summary>
    /// Удаление всех агрегаций
    /// </summary>
    [Description("Удаление всех кодов")]
    DeleteAllCodes,

    #region DataMatrix
    /// <summary>
    /// Верификация нанесения существующих в системе DataMatrix
    /// </summary>
    [Description("Верификация кодов DataMatrix")]
    VerificationDataMatrix,

    /// <summary>
    /// Верификация нанесения DataMatrix и запись в систему
    /// </summary>
    [Description("Верификация любого кода маркировки")]
    VerificationOfAllDataMatrix,

    /// <summary>
    /// Удаление DataMatrix
    /// </summary>
    [Description("Отбраковка кодов DataMatrix")]
    DeleteDataMatrix,

    /// <summary>
    /// Агрегация DataMatrix
    /// </summary>
    [Description("Агрегация DataMatrix")]
    AggregationOfDataMatrix,

    /// <summary>
    /// Идентификация DataMatrix
    /// </summary>
    [Description("Идентификация кода маркировки")]
    IdentificationOfDataMatrix,
    #endregion

    #region SSCC
    /// <summary>
    /// Полная дезагрегация SSCC номера
    /// </summary>
    [Description("Полная дезагрегация короба")]
    FullDezagregationCorob,

    /// <summary>
    /// Агрегация SSCC кодов
    /// </summary>
    [Description("Агрегация SSCC кодов")]
    AggregationOfSSCC,

    /// <summary>
    /// Верификация SSCC кода
    /// </summary>
    [Description("Верификация SSCC кода")]
    VerificationSSCC,

    /// <summary>
    /// Дезагрегация
    /// </summary>
    [Description("Дезагрегация")]
    DesaggregateSSCC,
    #endregion

    [Description("Подтверждение")]
    ConfirmationSSCC,
    [Description("Подтверждение кода Паллета")]
    ConfirmationLevel2Code,
    [Description("Сканирование кодов агрегации [Окно ручной дезагрегации]")]
    ScanAggregation_ManualDesagregationWindow,

    [Description("Пополнение буфера [Вывод из оборота]")]
    BufferRepleshment,

    [Description("Выбрать агрегацию по коду DataMatrix")]
    SelectAggregationInAggregationQueuesByDataMatrix,

    [Description("Присвоить выбранной агрегации код КИТУ/ КИГУ")]
    SetAggregationCodeAtSelectedAggregationInAggregationQueues,

    [Description("Удаление кода из сортировочного лотка")]
    DeleteCodeInShoot,

    /// <summary>
    /// Агрегация SSCC кодов
    /// </summary>
    [Description("Агрегация КИГУ cортировочн. системы")]
    AggregationOfDataMatrixGroup_Sorting,

    /// <summary>
    /// Агрегация SSCC кодов
    /// </summary>
    [Description("Агрегация КИТУ cортировочн. системы")]
    AggregationOfSSCC_Sorting,

    /// <summary>
    /// Функция не задана
    /// </summary>
    [Description("Добавление кода в слот")]
    AddCodeToShoot_Sorting,

    /// <summary>
    /// Функция не задана
    /// </summary>
    [Description("Идентификация кода в системе сортировки")]
    IdentificationCode_Sorting,

    /// <summary>
    /// Функция не задана
    /// </summary>
    [Description("Удаление товара из очереди агрегирования")]
    DeleteDataMatrixFronqQueue,
    /// <summary>
    /// Функция не задана
    /// </summary>
    [Description("Добавление товара из очереди агрегирования")]
    AddDataMatrixFronqQueue,

}

/// <summary>
/// Цвет сканнера
/// </summary>
public enum ScannerColorType : byte
{
    None,
    Red,
    Green,
    Blue,
    Yellow
}

/// <summary>
/// Тип кода
/// </summary>
public enum CodeType : byte
{

    None,
    DataMatrix,
    SSCC,
}

public enum CmdSolution : byte
{
    None,
    Reject,
    Miss,
}

/// <summary>
/// функция PLC
/// </summary>
public enum PlcFunctionType : byte
{
    [Description("Функция не задана")]
    None,

    [Description("Единичная маркировка")]
    Verification,

    [Description("Агрегация")]
    Aggregation,

    [Description("Сортировка")]
    Sorting,
}

/// <summary>
/// Функция принтера
/// </summary>
public enum PrinterFunctionType : byte
{
    [Description("Функция не задана")]

    None,
    [Description("Нанесение DataMatrix")]

    PrintDataMatrix,
    [Description("Нанесение SSCC")]
    PrintSSCC,
}

/// <summary>
/// Тип шаблона принтера
/// </summary>
public enum PrinterTemplateType : byte
{

    [Description("Шаблон не выбран")]
    None,
    [Description("DataMatrix (стандартн. 31) с датой производства и номером партии")]
    DataMatrix31_WithDateProductionAndPartyId,
    [Description("DataMatrix (стандартн. 31) с датой производства")]
    DataMatrix31_WithDateProduction,
    [Description("DataMatrix (стандартн. 31) с датой производства и окончанием срока годности")]
    DataMatrix31_WithDateProductionAndDateTimeEnd,
    [Description("DataMatrix (стандартн. 31) с номером партии")]
    DataMatrix31_WithPartyNumber,
    [Description("SSCC с датой производства и с номером партии")]
    SSCC_WithDateProductionAndPartyId,
    [Description("SSCC с датой производства")]
    SSCC_WithDateProduction,
    [Description("SSCC с номером партии")]
    SSCC_WithPartyNumber,
    [Description("DataMatrix (Полный 78 Conserve)")]
    DataMatrix78,
    [Description("DataMatrix (Полный 85 Groccery)")]
    DataMatrix85,
    [Description("DataMatrix (Универсальный 31 (+ 3 строки) ))")]
    DataMatrix31ThreeLines,
    [Description("Кастомный шаблон")]
    CustomTemplate,
}

public enum PrinterProtocolType : byte
{
    [Description("Протокол не задан")]
    None,
    [Description("Ethernet/Tcp: EZPL (Godex)")]
    EZPL,
    [Description("Ethernet/Tcp: ZTC (VideoJet)")]
    ZTC,
    [Description("Serial: EZPL (Godex)")]
    EZPL_COM,
    [Description("Driver: EZPL (Godex - Windows)")]
    EZPL_Driver
}

public enum CameraProtocolType : byte
{
    [Description("Протокол не задан")]
    None,
    [Description("TCP/IP")]
    TcpIp,
    [Description("UDP сервер")]
    UdpIp,
    [Description("Modbus TCP/IP")]
    ModbusTcpIp,
}


public enum CameraGroupAggregatorSolution : byte
{
    None,
    BellSieren,
    GetRepeatedTriggerAndBellSieren,
    SendRepeatedTrigger,
}

public enum PlcProtocolType : byte
{
    [Description("Протокол не задан")]
    None,
    [Description("S7Net")]
    S7Net,
    [Description("MODBUS TCP")]
    ModbusTcpIp,
    [Description("TCP/IP")]
    TcpIp,
    [Description("S7Net + SOCKET")]
    S7Net_WithTcpIp,
}


public enum CurrentPrinterType : byte
{

    None = 0,
    Godex = 1,
    VideoJet = 2,
}


public enum CurrentPlcType : byte
{

    None = 0,
    Siemens = 1,
}


public enum CurrentCameraType : byte
{

    None = 0,
    All_TcpCams = 1,
    HikRobot = 2,
}

/// <summary>
/// Перечисление данных команды на отбраковщик в ПЛК
/// </summary>
public enum CmdReject
{
    /// <summary>
    /// Незадано
    /// </summary>
    [Description("Незадано")]
    Null = 0,
    /// <summary>
    /// Сброс
    /// </summary>
    [Description("Отбраковать")]
    Reject = 1,
    /// <summary>
    /// Пропуск
    /// </summary>
    [Description("Пропустить")]
    Miss = 2
}

/// <summary>
/// Аварии в ПЛК
/// </summary>
public enum AlarmInPLC
{
    /// <summary>
    /// Аварии отсутствуют
    /// </summary>
    [Description("Аварии отсутствуют")]
    NotAlarm = 0,
    /// <summary>
    /// Нажат аварийный стоп
    /// </summary>
    [Description("Нажат аварийный стоп")]
    AlarmStop = 1,
    /// <summary>
    /// Авария ПЧ
    /// </summary>
    [Description("Авария ПЧ")]
    Alarm_Ph = 2,

    /// <summary>
    /// Переполнение очереди отбраковщика
    /// </summary>
    [Description("Переполнение очереди отбраковщика")]
    OverFlowQueueRejector = 3,
    /// <summary>
    /// Отсутствие решения на отбраковщике
    /// </summary>
    [Description("Отсутствие решения на отбраковщике")]
    NotResultOnRejector = 4,

    /// <summary>
    /// Отсутствует лена на принтере
    /// </summary>
    [Description("Предупреждение: Отсутствует лента на принтере")]
    NotTapeOnPronter = 5,
    /// <summary>
    /// Отсутствует риббон на принтере
    /// </summary>
    // [Description("Предупреждение: Отсутствует риббон на принтере")]
    [Description("Авария принтера")]
    NotRibbonOnPrinter = 6,

    /// <summary>
    /// Зафиксирован трёхкратный сброс на отбраковке
    /// </summary>
    [Description("Зафиксирован пятикратный сброс на отбраковке")]
    FixNResetOnRejector = 7,
    /// <summary>
    /// Зафиксирован короткий сигнал на датчике печати
    /// </summary>
    [Description("Зафиксирован короткий сигнал на датчике печати")]
    SmallSignalBL1 = 8,

    /// <summary>
    /// Зафиксирован короткий сигнал на датчике камеры
    /// </summary>
    [Description("Зафиксирован короткий сигнал на датчике камеры")]
    SmallSignalBL2 = 9,
    /// <summary>
    /// Зафиксирован короткий сигнал на датчике отбраковки
    /// </summary>
    [Description("Зафиксирован короткий сигнал на датчике отбраковки")]
    SmallSignalBL3 = 10,
    /// <summary>
    /// Зафиксирован короткий сигнал на датчике контроля отбраковки
    /// </summary>
    [Description("Зафиксирован короткий сигнал на датчике контроля отбраковки")]
    SmallSignalBL4 = 11,
    /// <summary>
    /// Зафиксирован длинный сигнал на датчике печати
    /// </summary>
    [Description("Зафиксирован длинный сигнал на датчике печати")]
    BigSignalBL1 = 12,
    /// <summary>
    /// Зафиксирован длинный сигнал на датчике камеры
    /// </summary>
    [Description("Зафиксирован длинный сигнал на датчике камеры")]
    BigSignalBL2 = 13,
    /// <summary>
    /// Зафиксирован длинный сигнал на датчике отбраковки
    /// </summary>
    [Description("Зафиксирован длинный сигнал на датчике отбраковки")]
    BigSignalBL3 = 14,
    /// <summary>
    /// Зафиксирован длинный сигнал на датчике контроля отбраковки
    /// </summary>
    [Description("Зафиксирован длинный сигнал на датчике контроля отбраковки")]
    BigSignalBL4 = 15,
    /// <summary>
    /// Затор. Датчик BL5
    /// </summary>
    [Description("Затор. Датчик BL5")]
    GridlockBL5 = 16,
    /// <summary>
    /// Ошибка. Датчик BL6
    /// </summary>
    [Description("Ошибка. Датчик BL6")]
    BL6 = 17,
    /// <summary>
    /// Авария. не сработал датчик BL4 контроля отбраковки
    /// </summary>
    [Description("Авария. не сработал датчик BL4 контроля отбраковки")]
    RejectorNotWorkBl4 = 18,
    /// <summary>
    /// Авария. ПЛК зафиксировал отсутствие связи с ПО
    /// </summary>
    [Description("Авария. ПЛК зафиксировал отсутствие связи с ПО")]
    PLCNotConnectWithPO = 19,
    /// <summary>
    /// Предупреждение: Малое кол-во ленты
    /// </summary>
    [Description("Предупреждение: Количество ленты меньше 500 шт")]
    WarningSmallLent = 20, //В ПЛК задается минимальный приоритет
    /// <summary>
    /// Предупреждение: Малое кол-во риббона
    /// </summary>
    [Description("Предупреждение: Количество риббона меньше 500 шт")]
    WarningSmallRibbon = 21, //В ПЛК задается минимальный приоритет

    /// <summary>
    /// ("Предупреждение: Нет решения на отбраковке")]
    /// </summary>
    [Description("Предупреждение: Нет решения на отбраковке")]
    WarningOneNotComand = 22,
    /// <summary>
    /// Сдвиг очереди
    /// </summary>
    [Description("Авария. Очередь решений нарушена. Необходимо убрать товар с конвейера и сбросить аварии")]
    ErrorQueue = 23,
    /// <summary>
    /// Пауза системы
    /// </summary>
    [Description("Пауза системы")]
    Pause = 24,
    /// <summary>
    /// Блокировка системы маркировки
    /// </summary>
    [Description("Система маркировки заблокирована")]
    LockMark = 25,

    [Description("Авария на датчике BL1 [ложное срабатывание]")]
    AlarmBl1_ShortSignal = 26,

    [Description("Авария на датчике BL1 [ошибка большой длины сигнала]")]
    AlarmBl1_BigSignal = 27,

    [Description("Авария на датчике BL2 [ошибка малой длины сигнала]")]
    AlarmBl2_ShortSignal = 28,

    [Description("Авария на датчике BL2 [ошибка большой длины сигнала]")]
    AlarmBl2_BigSignal = 29,

    [Description("Авария на датчике BL3 [ошибка малой длины сигнала]")]
    AlarmBl3_ShortSignal = 30,

    [Description("Авария на датчике BL3 [ошибка большой длины сигнала]")]
    AlarmBl3_BigSignal = 31,

    [Description("Предупреждение! Зафиксировано повторное считывание кода.")]
    Alarm_DuplicationCodes = 32, // МАМИР

    [Description("Предупреждение! Нет давления воздуха")]
    Alarm_NotPressure = 33, // Элит Групп

    [Description("Предупреждение! Остановка конвейера. В связи с отбраковкой товара.")]
    Alarm_Rejection = 34, // Гам энд Кенди
}

/// <summary>
/// Действие груповой камеры при успешном считывании
/// </summary>
public enum CameraGroupTrueActionType
{
    [Description("Действие не задано")]
    None = 0,
    [Description("Отправка команды в PLC на пропуск ряда")]
    SendToPlcCmdOnMiss = 1,
}

/// <summary>
/// Действие при неуспешном считывании группы DataMatrix
/// </summary>
public enum CameraGroupFalseActionType
{
    [Description("Действие не задано")]
    None = 0,

    [Description("Включить сирену")]
    BeilSieren = 1,

    [Description("Повторное считывание (repeated cam trigger)")]
    SendRepeatedTrigger = 2,
}

/// <summary>
/// Тип работы групповой камеры при успешном считывании
/// </summary>
public enum CameraGroupTrueStatusType
{
    [Description("Действие не задано")]
    None = 0,
    /// <summary>
    /// Отправить задание TCS принтеру 
    /// </summary>
    [Description("Отправка команды на принтер (моментальное присваивание SSCC)")]
    SendToTCScommand,
    /// <summary>
    ///  Отправить в ожидающую очередь на присвоении SSCC (требуется камера SSCC)
    ///  Реализация под Нижний Кисляй
    /// </summary>
    [Description("Отправка в ожидающую очередь (присвоение SSCC, при считывании камерой SSCC)")]
    SendToQueueReadyOnGetSSCC,


    [Description("Агрегирование без подтверждения")]
    Aggregate,
}


public enum PartyType : sbyte
{
    [Description("Единичные КМ")]
    SingleCodes,
    [Description("Агрегационные коды")]
    AggregationCodes,
    [Description("Полная партия (коды агрегаций + Единичные КМ)")]
    Full,
    [Description("Нет данных")]
    NotData,
}
