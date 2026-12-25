using System.Collections.Generic;
using System;


namespace IKAMark.Utils.Aggregations.Models.Aggregations;


/// <summary>
/// Справочники ЧЗ для отображения кодов по-русски в таблице.
/// Если код не найден — возвращается сам код (чтобы ячейка не была пустой).
/// </summary>
public static class CisDictionaries
{

    // Статусы КИ
    private static readonly Dictionary<string, string> Statuses = new(StringComparer.OrdinalIgnoreCase)
    {
        ["EMITTED"] = "Эмитирован",
        ["APPLIED"] = "Нанесён",
        ["INTRODUCED"] = "В обороте",
        ["WRITTEN_OFF"] = "Списан",
        ["RETIRED"] = "Выбыл",
        ["WITHDRAWN"] = "Выбыл",            // только табачные группы
        ["DISAGGREGATION"] = "Расформирован",
        ["DISAGGREGATED"] = "Расформирован",    // только табачные группы
        ["APPLIED_NOT_PAID"] = "Не оплачен",       // только табачные группы
    };

    // Особые состояния (statusEx)  

    private static readonly Dictionary<string, string> StatusExes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["IN_GRAY_ZONE"] = "В серой зоне",
        ["EMPTY"] = "", // «значение отсутствует» — показываем пустую ячейку
        ["RESERVED_NOT_USED"] = "Зарезервировано (не использовать)",
        ["INDIVIDUAL"] = "КиЗ индивидуализирован",
        ["NON_INDIVIDUAL"] = "Не индивидуализирован",
        ["WAIT_SHIPMENT"] = "Ожидает приёмку товара",
        ["EXPORTED"] = "Экспорт",
        ["LOAN_RETIRED"] = "Выведен из оборота (рассрочка)",
        ["LOST_INVENTORY"] = "Не найден по итогу инвентаризации",
        ["REMARK_RETIRED"] = "Перемаркирован",
        ["WAIT_TRANSFER_TO_OWNER"] = "Ожидает передачу собственнику",
        ["WAIT_REMARK"] = "Ожидает перемаркировку",
        ["RETIRED_CANCELLATION"] = "Списан / аннулирован",
        ["FTS_RESPOND_NOT_OK"] = "Отрицательное решение ФТС",
        ["FTS_RESPOND_WAITING"] = "Ожидает подтверждение ФТС",
        ["FTS_CONTROL"] = "На контроле ФТС",
        ["EAS_RESPOND_NOT_OK"] = "Отрицательное решение ЕАЭС",
        ["EAS_RESPOND_WAITING"] = "Ожидает подтверждение ЕАЭС",
        ["CONNECT_TAP"] = "Подключён к оборудованию для розлива",
        ["PRIM_RESPONSE_WAITING"] = "Обрабатывается",
        ["MOVING_BY_UD"] = "Отгружен",
        ["TECH_FEE_RESPONSE_WAITING"] = "Обработка технологического сбора",
    };

    // Типы упаковки  

    private static readonly Dictionary<string, string> PackageTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["UNIT"] = "Единица товара (КИ)",
        ["GROUP"] = "Групповая упаковка (КИГУ)",
        ["SET"] = "Набор (КИН)",
        ["BUNDLE"] = "Комплект (КИК)",
        ["BOX"] = "Транспортная упаковка (КИТУ)",
        ["ATK"] = "Агрегированный таможенный код",
        ["LEVEL1"] = "Транспортная упаковка 1-го уровня",
        ["LEVEL2"] = "Транспортная упаковка 2-го уровня (короб)",
        ["LEVEL3"] = "Транспортная упаковка 3-го уровня (палета)",
        ["LEVEL4"] = "Транспортная упаковка 4-го уровня",
        ["LEVEL5"] = "Транспортная упаковка 5-го уровня",
    };

    // Типы эмиссии / производства  

    private static readonly Dictionary<string, string> EmissionTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["LOCAL"] = "Производство РФ",
        ["FOREIGN"] = "Ввезён в РФ",
        ["REMAINS"] = "Маркировка остатков",
        ["CROSSBORDER"] = "Ввезён из стран ЕАЭС",
        ["REMARK"] = "Перемаркировка",
        ["COMMISSION"] = "Принят на комиссию от физлица",
        ["REAPPLY"] = "Маркировка вне производства или импорта",
    };

    // Вид товарооборота  

    private static readonly Dictionary<string, string> TurnoverTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SELLING"] = "Продажа",
        ["CONTRACT"] = "Передача по АКС",
    };

    // Доступ с фолбэком  

    public static string Status(string? code) => Lookup(Statuses, code);
    public static string StatusEx(string? code)     => Lookup(StatusExes, code);
    public static string PackageType(string? code)  => Lookup(PackageTypes, code);
    public static string EmissionType(string? code) => Lookup(EmissionTypes, code);
    public static string TurnoverType(string? code) => Lookup(TurnoverTypes, code);

    private static string Lookup(Dictionary<string, string> dict, string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return "—";
        return dict.TryGetValue(code, out var text) ? text : code;
    }

    /// <summary>
    /// Дата из ЧЗ (yyyy-MM-ddTHH:mm:ss.SSSZ) → dd.MM.yyyy HH:mm.
    /// Не распарсилась — возвращаем исходную строку.
    /// </summary>
    public static string FormatDate(string? isoDate){
        if (string.IsNullOrWhiteSpace(isoDate)) return "—";

        return DateTime.TryParse(isoDate, out var dt)
            ? dt.ToString("dd.MM.yyyy HH:mm")
            : isoDate;
    }
}