using IKAMark.Utils.Aggregations.Models;
 

namespace IKAMark.Utils.Aggregations.Mapping;


public static class TypeMappings
{

    public static string MapTypeName(AggregationType type) => type switch
    {

        AggregationType.None => "Не задан",
        AggregationType.Container => "Контейнер",
        AggregationType.Pallet => "Паллет",
        AggregationType.Box => "Короб",
        AggregationType.DataMatrix => "Код маркировки",
        AggregationType.Group => "Групповая упаковка",
        AggregationType.Set => "Набор",
        AggregationType.ATK => "Таможенный код",
        _ => ((short)type).ToString()
    };
}
