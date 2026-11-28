using System.ComponentModel; 


namespace IKAMark.Utils.Aggregations.Models;


public sealed class User
{ 
    public long? RefId { get; set; }
    public UserRole Role { get; set; }
    public string Name { get; set; } = default!;
    public string Surname { get; set; } = default!;
    public string? Patronymic { get; set; }
    public string Login { get; set; } = default!;
    public string Password { get; set; } = default!;
    public Reservation Reservation { get; set; } 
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