using System.ComponentModel;


namespace rabbit_lib.HonestsignDTOs
{

    public enum HonestSignRequestType
    {

        [Description("Получение КМ")]
        GettingPartyWithCodes,

        [Description("Ввод в оборот")]
        SendingPartyToCirculation,

        [Description("Подписать данные")]
        SignData,

        [Description("Обновить список товаров")]
        UpdateProductList,

        [Description("Регистрация установки интеграционного решения")]
        RegisterIntegrationConnection,
         
        [Description("Аварийный метод проверки отчётов СУЗ")]
        AlarmMthdGettingPartySUZ, 
        [Description("Аварийный метод проверки отчётов ГИС МТ")]
        AlarmMthdGettingPartyTrueApi,
         
        [Description("Закрытие заказа")]
        CloseOrder,

        [Description("Вывод партии из оборота")]
        TakePartyFromCirculation,

        [Description("Отправка отчётов о агрегации")]
        SendAggregationReportsToGisMT,


        [Description("Метод резервации номера партии")]
        ReservationPartyTradeNumber,
    }
}
