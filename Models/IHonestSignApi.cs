using System.Collections.Generic; 
using System.Threading.Tasks;
using Refit;


namespace IKAMark.Utils.Aggregations.Models;


public interface IHonestSignApi
{
    [Post("/api/parties/check")]
    Task<CheckPartyResponse> CheckParty([Body] CheckPartyRequest request);

    [Post("/api/parties/send")]
    Task<SendPartyResponse> SendParty([Body] SendPartyRequest request);

    [Post("/api/codes/parents")]
    Task<ParentCodesResponse> GetParentCodes([Body] ParentCodesRequest request);

    [Post("/api/aggregations/disband")]
    Task<DisbandResponse> DisbandAggregations([Body] DisbandRequest request);

    [Post("/api/codes/cises-info")]
    Task<List<CisesInfoResponseDto>> GetCisesInfo([Body] CisesInfoRequestDto request);
}


public class CheckPartyRequest
{
    public string PartyId { get; set; } = string.Empty;
    public List<AggregationApiDto> Aggregations { get; set; } = new();
}


public class SendPartyRequest
{
    public string PartyId { get; set; } = string.Empty;
    public string Gtin { get; set; } = string.Empty;
    public string? Name { get; set; }
    public List<AggregationApiDto> Aggregations { get; set; } = new();
}


public class AggregationApiDto
{
    public string Code { get; set; } = string.Empty;
    public List<string> InternalCodes { get; set; } = new();
}

public class CheckPartyResponse
{
    public bool CanSend { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class SendPartyResponse
{
    public string Status { get; set; } = string.Empty;
    public string PartyId { get; set; } = string.Empty;
    public int Accepted { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class ParentCodesRequest
{
    public List<string> Codes { get; set; } = new();
}

 
public class ParentCodesResponse
{
    public Dictionary<string, string> Parents { get; set; } = new();
}

public class DisbandRequest
{
    public List<string> ParentCodes { get; set; } = new();
}

public class DisbandResponse
{
    public string Status { get; set; } = string.Empty;
    public int Disbanded { get; set; }
    public List<string> Errors { get; set; } = new();
}


public class CisesInfoRequestDto
{
    public List<string> Codes { get; set; } = new();
}

#region Response для кодов (TrueAPI: cises/short/list)


/// <summary>
/// Обёртка ответа о коде маркировки.
/// В «сыром» ответе TrueAPI result — массив; здесь оставлен одиночный объект
/// под текущую схему клиента (одна запись = один код).
/// </summary>
public class CisesInfoResponseDto
{
    /// <summary>Результат (обяз.). Сведения по одному КИ.</summary>
    public ResultResponseCis? result { get; set; }

    /// <summary>КИ в нормализованном виде (обяз.).</summary>
    public string? requestedCis { get; set; }
}


public class ResultResponseCis
{
    // ── Базовые сведения ──────────────────────────────────────────────

    /// <summary>КИ в нормализованном виде (обяз.).</summary>
    public string? cis { get; set; }

    /// <summary>Тип упаковки. См. справочник «Типы упаковки».
    /// Если = «BOX» (транспортная упаковка) — параметр applicationDate не возвращается;
    /// если = «ATK» / «BOX» — не возвращается gtin.</summary>
    public string? extendedPackageType { get; set; }

    /// <summary>Устаревший атрибут, планируется к исключению из ответа.
    /// Вместо него использовать extendedPackageType.</summary>
    public string? packageType { get; set; }

    /// <summary>Статус КИ (обяз.). См. справочник «Статусы КИ».</summary>
    public string? status { get; set; }

    /// <summary>Расширенный статус КИ, КИН, КИГУ.</summary>
    public string? statusEx { get; set; }

    /// <summary>Родительский КИ. Если пусто/не задан — код без родительской упаковки.</summary>
    public string? parent { get; set; }

    /// <summary>Список дочерних КИ в агрегате. Возвращаются КИ только верхнего уровня.</summary>
    public List<string>? children { get; set; }

    // ── Товар и производство ──────────────────────────────────────────

    /// <summary>Код товара (обяз.). Если менее 14 символов — дополняется ведущими нулями.
    /// Не возвращается для extendedPackageType = «ATK» или «BOX».</summary>
    public string? gtin { get; set; }

    /// <summary>Страна производства.</summary>
    public string? country { get; set; }

    /// <summary>ИНН владельца КИ.</summary>
    public string? ownerInn { get; set; }

    /// <summary>ИНН производителя. Не возвращается для агрегатов ряда товарных групп
    /// (велосипеды, духи, лёгкая промышленность, медизделия, молочная продукция,
    /// обувь, пиво, упакованная вода, фотокамеры, шины).</summary>
    public string? producerInn { get; set; }

    /// <summary>ИНН производителя товара.</summary>
    public string? manufacturerInn { get; set; }

    /// <summary>ИНН импортёра товара вне ЕАЭС.</summary>
    public string? importerInn { get; set; }

    /// <summary>ИНН стороннего производителя. Возвращается, если КМ введён в оборот
    /// документом «Ввод в оборот. Контрактное производство»
    /// (LK_CONTRACT_COMMISSIONING, LK_CONTRACT_COMMISSIONING_XML).</summary>
    public string? contractInn { get; set; }

    /// <summary>Товарная группа. См. справочник «Список поддерживаемых товарных групп».</summary>
    public string? productGroup { get; set; }

    /// <summary>ID товарной группы.</summary>
    public string? productGroupId { get; set; }

    /// <summary>10-значный код ТН ВЭД (КИ, КИН, КИГУ).</summary>
    public string? tnVedEaes { get; set; }

    /// <summary>4-значный код ТН ВЭД (КИ, КИН, КИГУ).</summary>
    public string? tnVedEaesGroup { get; set; }

    // ── Даты ─────────────────────────────────────────────────────────

    /// <summary>Дата нанесения. Формат yyyy-MM-ddTHH:mm:ss.SSS’Z.
    /// Не возвращается для КИТУ и АТК.</summary>
    public string? applicationDate { get; set; }

    /// <summary>Дата эмиссии. Формат yyyy-MM-ddTHH:mm:ss.SSS’Z.</summary>
    public string? emissionDate { get; set; }

    /// <summary>Тип эмиссии. См. справочник «Типы эмиссии КИ».</summary>
    public string? emissionType { get; set; }

    /// <summary>Дата производства. Формат yyyy-MM-ddTHH:mm:ss.SSS’Z.
    /// Не возвращается для КИТУ и АТК (кроме АТП, НСП, табачная продукция).</summary>
    public string? producedDate { get; set; }

    /// <summary>Дата вывода из оборота. Формат yyyy-MM-ddTHH:mm:ss.SSS’Z.
    /// Возвращается для КИ, КИН, КИГУ, КИК.</summary>
    public string? receiptDate { get; set; }

    /// <summary>Дата ввода товара в оборот или формирования агрегата.
    /// Формат yyyy-MM-ddTHH:mm:ss.SSS’Z.</summary>
    public string? introducedDate { get; set; }

    // ── Блокировки и выбытие ─────────────────────────────────────────

    /// <summary>Органы госвласти, установившие блокировку на КМ.
    /// Возможные значения: RAR, FTS, FNS, RSHN, RPN, MVD, RZN, MZ,
    /// VETRF, RD, FSSP.</summary>
    public List<string>? ogvs { get; set; }

    /// <summary>Причина выбытия. См. справочник «Причины выбытия».</summary>
    public string? withdrawReason { get; set; }

    // ── Партия и серия ───────────────────────────────────────────────

    /// <summary>Номер партии товара. Возвращается, если соответствующее значение
    /// указано в отчёте о нанесении КМ в СУЗ.</summary>
    public string? partyNumber { get; set; }

    /// <summary>Номер серии товара.</summary>
    public string? batchNumber { get; set; }

    // ── Вложенные сущности ───────────────────────────────────────────

    /// <summary>Дополнительные атрибуты КИ (потребительские / групповые /
    /// транспортные упаковки).</summary>
    public SpecialAttributesResponseData? specialAttributes { get; set; }

    /// <summary>Массив лицензий на пользование недрами.
    /// Возвращается для товарной группы «Упакованная вода».</summary>
    public List<LicenceDto>? licences { get; set; }

    /// <summary>Массив сроков годности. Возвращается, если в карточке товара в НКМТ
    /// и в отчёте о нанесении КМ в СУЗ указано несколько сроков годности.</summary>
    public List<ExpirationDto>? expirations { get; set; }

    /// <summary>Сведения о сертификатах и декларациях соответствия.</summary>
    public ApprovementDocumentDto? approvementDocument { get; set; }

    /// <summary>Сведения о текущем месте осуществления деятельности.
    /// Только для товарной группы «Пиво, напитки на основе пива, слабоалкогольные напитки».</summary>
    public OwnerModDto? ownerMod { get; set; }

    // ── Прочие признаки ─────────────────────────────────────────────

    /// <summary>Дата подключения кега к оборудованию для розлива.
    /// Только для товарной группы «Пиво…».</summary>
    public string? connectDate { get; set; }

    /// <summary>Признак множественных продаж.
    /// true — КИ выводился из оборота несколько раз владельцем и/или не владельцем;
    /// false — не выводился или выведен один раз.</summary>
    public bool? isMultipleSales { get; set; }

    /// <summary>Признак прослеживаемости кода.
    /// true — код прослеживается; false — не прослеживается или прослеживается условно.</summary>
    public bool? isTracking { get; set; }

    /// <summary>Разделённый КМ: исходный КИ, от которого отделён текущий код
    /// при разделении продукции с переменными характеристиками.</summary>
    public string? splitSource { get; set; }

    // ── Ошибки ──────────────────────────────────────────────────────

    /// <summary>Сообщение об ошибке. См. справочник «Статусы ответов».
    /// Возвращается при наличии ошибки.</summary>
    public string? errorMessage { get; set; }

    /// <summary>Код ошибки. Возвращается при наличии ошибки.</summary>
    public string? errorCode { get; set; }
}

public class SpecialAttributesResponseData
{
    /// <summary>Максимальная цена розничной продажи. Возвращается только для единицы
    /// товара и групповой упаковки (расформированные агрегаты — для групповых
    /// упаковок «Табачной продукции»).</summary>
    public decimal? maxRetailPrice { get; set; }

    /// <summary>Срок годности. Возвращается только для товарной группы
    /// «Молочная продукция».</summary>
    public string? expirationDate { get; set; }

    /// <summary>Идентификатор ВСД.</summary>
    public string? prVetDocument { get; set; }

    /// <summary>Объём. Возвращается только для товарной группы
    /// «Молочная продукция».</summary>
    public string? capacity { get; set; }

    /// <summary>Следующие КИ, после перемаркировки.</summary>
    public string? nextCis { get; set; }

    /// <summary>Предыдущие КИ, до перемаркировки.</summary>
    public string? prevCis { get; set; }

    /// <summary>Длина товара в упаковке, мм. Значение в миллиметрах без ведущих нулей.</summary>
    public string? productLengthMm { get; set; }

    /// <summary>Вид товарооборота. Возможные значения:
    /// «SELLING» — продажа; «CONTRACT» — передача по АКС.</summary>
    public string? turnoverType { get; set; }

    /// <summary>Тип возврата в оборот.</summary>
    public string? retType { get; set; }

    /// <summary>ИНН / УНБ экспортёра.</summary>
    public string? expNum { get; set; }

    /// <summary>Наименование экспортёра.</summary>
    public string? expName { get; set; }

    /// <summary>Признак импортного товара, ввезённого в РФ после 01.07.2020.</summary>
    public string? remainsImport { get; set; }

    /// <summary>Код принятого решения из ДТ (декларации на товары).</summary>
    public string? ftsDecisionCode { get; set; }

    /// <summary>Количество единиц употребления в потребительской упаковке /
    /// заявленный объём.</summary>
    public string? quantityInPack { get; set; }

    /// <summary>Счётчик проданного и возвращённого товара участниками оборота.</summary>
    public string? soldCount { get; set; }

    /// <summary>Описание другой причины вывода из оборота.</summary>
    public string? eliminationReasonOther { get; set; }

    /// <summary>Вес выпущенной продукции. Спецификация declares integer, но значение
    /// приходит строкой с ведущими нулями: «001234» = 1234 г = 1,234 кг.
    /// Первые три цифры — кг, последние три — граммы. Поэтому тип — string,
    /// чтобы не потерять формат.</summary>
    public string? productWeightGr { get; set; }

    /// <summary>Заводской серийный номер.</summary>
    public string? manufacturerSerialNumber { get; set; }
}

/// <summary>Лицензия на пользование недрами (товарная группа «Упакованная вода»).</summary>
public class LicenceDto
{
    /// <summary>Номер лицензии на пользование недрами.</summary>
    public string? licenceNumber { get; set; }

    /// <summary>Дата выдачи лицензии. Формат yyyy-MM-ddTHH:mm:ss.SSS’Z.</summary>
    public string? licenceDate { get; set; }
}

/// <summary>Элемент массива сроков годности.</summary>
public class ExpirationDto
{
    /// <summary>Дата срока годности. Возвращается, если в отчёте о нанесении в СУЗ
    /// указано несколько сроков годности. Формат yyyy-MM-ddTHH:mm:ss.SSS’Z.</summary>
    public string? expirationStorageDate { get; set; }

    /// <summary>Идентификатор условия хранения. Возвращается, если в карточке товара
    /// в НКМТ указан идентификатор условия хранения.</summary>
    public int? storageConditionId { get; set; }
}

/// <summary>Сведения о сертификатах и декларациях соответствия.</summary>
public class ApprovementDocumentDto
{
    /// <summary>Дата ДТ (декларации на товары).</summary>
    public string? declarationDate { get; set; }

    /// <summary>Регистрационный номер ДТ.</summary>
    public string? declarationId { get; set; }

    /// <summary>ID ДТ.</summary>
    public string? declarationRegNumber { get; set; }

    /// <summary>Сертификаты / декларации соответствия.</summary>
    public List<CertDocDto>? certDoc { get; set; }
}

/// <summary>Сертификат или декларация соответствия.</summary>
public class CertDocDto
{
    /// <summary>Тип сертификата. См. справочник «Виды разрешительной документации».</summary>
    public string? type { get; set; }

    /// <summary>Номер сертификата.</summary>
    public string? number { get; set; }

    /// <summary>Дата сертификата. Формат yyyy-MM-ddTHH:mm:ss.SSS’Z.</summary>
    public string? date { get; set; }

    /// <summary>Номер скважины. Возвращается для товарной группы «Упакованная вода».</summary>
    public string? wellNumber { get; set; }
}

/// <summary>Текущее место осуществления деятельности (товарная группа «Пиво…»).</summary>
public class OwnerModDto
{
    /// <summary>Идентификатор текущего места осуществления деятельности.</summary>
    public int? modId { get; set; }
}

#endregion

