using static rabbit_lib.HonestsignDTOs.dtos.suzDatas.Order.OrderDto;


namespace rabbit_lib.HonestsignDTOs.dtos.suzDatas
{

    public class ReceiptOperationDetail
    {

        public string? state;
        public int participantId;
        public string? omsId;
        public long createDocDate;
        public int quantity;
        public List<int>? productGroupIds;
    }


    public class ReceiptOperation
    {
        public string? operationId;
        public string? operationType;
        public long operationDate;
        public string? docId;
        public long docDate;
        public string? docHash;
        public List<ReceiptOperationDetail>? details;
        public string? gtin;
        public int processed;
        public int total;
    }


    public class ReceiptSuccessResult
    {

        public string? resultDocId;
        public long resultDocDate;
        public string? sourceDocId;
        public string? sourceDocDate;
        public string? state;
        public int code;
        public string? description;
        public string? workflow;
        public int workflowVersion;
        public ReceiptDetails? details;

    }

    public class ReceiptDetails
    {
        public long participantInn;
        public long createDocDate;
        public List<int>? productGroupIds;
        public string? txType;
        public long startDocDate;
        public List<ReceiptOperation>? operations;
    }


    public class ReceiptSuccessResponse
    {
        //Id = 11004, Status = RanToCompletion, Method = "{null}", Result =
        //{"results":[{  "details":{   "startDocDate":1730272343663},"operations":[{"operationId":"d2d7ac03-9ff9-419e-98d1-70ee28d83a25","operationType":"REPORT_UTILIZE_RECEIVED","operationDate":1730272235580,"docId":"4d447f1a-3e7d-4853-835f-de136fdd6e53","docDate":1730272343644,"docHash":"21ac6253ff2a7398ae1af1173f277b9e29857f9316edac50b0b86acae33254e2","details":{"products":[{"gtin":"01014233302588","quantity":18}],"state":"SUCCESS","participantId":"600001281","omsId":"91151430-76d9-42c5-9157-4e9dfc5bdc6a","createDocDate":1730272235576,"quantity":18}},{ "operationId":"256390c9-49d1-4da1-a8c0-e43dd935d663","operationType":"REPORT_UTILIZE_EMISSION_SEND","operationDate":1730272403710,"details":{ "state":"SUCCESS"} },{ "operationId":"06e382d6-a380-4eaa-b429-6ba9cbd3f130","operationType":"RNMS_GIS_ROUTED","operationDate":1730272337221,"details":{ "state":"SUCCESS","productGroupIds":[32]} },{ "operationId":"51a51294-482d-469a-a9ce-6a42caa23be0","operationType":"RNMS_GIS_PROCESSED","operationDate":1730272339391,"docId":"06e382d6-a380-4eaa-b429-6ba9cbd3f130","docDate":1730272337221,"docHash":"gost3411-2012-256:0c0d5a80d20affa864596ed9a92cefae8d1868eb010662da7e3b5dc73500f97b","details":{ "state":"SUCCESS","productGroupIds":[32],"gtin":"01014233302588","processed":18,"total":18} }]}]}

        public List<ReceiptSuccessResult>? results;
    }


    public class RecieptError
    {

        public string? errorCode;
        public string? error;
    }


    public class GetReceiptErrorResponse
    {
        public bool success;
        public List<RecieptError>? globalErrors;
    }


    public class IntegrationConnectionResponse
    {
        public string status;
        public string omsConnection;
        public string name;

        //public long globalErrors;
        //public bool success;

        //public string? errorCode;
        //public string? error;
    }



    public class CloseOrderRequest
    {
        public string orderId;
        public string gtin;
    }


    public class CloseOrderResponse
    {
        public string omsId;
    }


    /// <summary>
    /// Класс ответа на запрос авторизации (Получение токена)
    ///Тип - GET
    ///Запрос - https://ismp.crpt.ru/api/v3/auth/cert/key
    ///Запрос - https://ismp.crpt.ru/api/v4/auth/cert/key
    /// </summary>
    public class DataKey
    {
        /// <summary>
        /// UUID подписываемой строки
        /// </summary>
        public string uuid;
        /// <summary>
        /// Подписываемая строка
        /// </summary>
        public string data;
    }


    public class SUZ_INTERNAL_DATA
    {
        public bool IsSuccess { get; set; }

        public string Data { get; set; }

        public string Title { get; set; }

    }

    ///<summary>
    ///Класс для получения версий СУЗ и СУЗ API
    ///Тип - GET
    ///Запрос - https://intuot.crpt.ru:12011/api/v2/milk/version?
    ///Параметры: отсутствуют
    ///Заголовки: отсутствуют
    ///Контент - отсутствует
    ///Контент ответа - DataResponseVersion
    ///</summary>
    public class Version
    {
        /// <summary>
        /// Версия API
        /// </summary>
        public string apiVersion;
        /// <summary>
        /// Версия СУЗ
        /// </summary>
        public string omsVersion;
    }

    /// <summary>
    /// Класс для проверка доступности СУЗ
    /// Тип - GET
    /// Запрос - https://intuot.crpt.ru:12011/api/v2/milk/ping?
    /// Параметры: omsId
    /// Заголовки: clientToken 
    /// Контент - отсутствует
    /// Контент ответа - DataResponsePing
    /// </summary>
    public class Ping
    {
        /// <summary>
        /// Идентификатор СУЗ
        /// </summary>
        public string omsid;
    }




    /// <summary>
    /// Класс атрибутов (СУЗ v.3.0)
    /// ---------------------------
    /// СОЗДАНИЕ БИЗНЕС ЗАКАЗОВ
    /// </summary>
    public class AttributesForCreationOrder
    {

        public AttributesForCreationOrder(
            ReleaseMethodType releaseMethodType,
            СreateMethodType createMethodType,
            PaymentType paymentType = PaymentType.Utilization,
            string contactPerson = "api-v3-user",
            string productionOrderId = null) // или API
        {
            this.releaseMethodType = releaseMethodType.ToString();
            this.createMethodType = createMethodType.ToString();

            // в экземплярах - эксперимента нельзя указывать тип оплаты (Консервы как раз к таким относятся) 
            // this.paymentType = (int)paymentType; 
            this.contactPerson = contactPerson;
            this.productionOrderId = productionOrderId;
        }

        ///<summary>
        ///Контактное лицо
        ///</summary>
        public string contactPerson;
        ///<summary>
        ///Способ выпуска товара в оборот (задается константами)
        ///</summary>
        public string releaseMethodType;
        ///<summary>
        ///Способ изготовления DataMatrix (Задается константой)
        ///</summary>
        public string createMethodType;
        ///<summary>
        ///Способ оплаты (1-по созданию DM; 2 - По нанесению)
        ///</summary>


        //public int paymentType;


        ///<summary>
        ///Идентификатор производственного заказа (Задавать не обязательно)
        ///</summary>
        public string productionOrderId;

    }

    /// <summary>
    /// Класс атрибутов (СУЗ v.3.0)
    /// ---------------------------
    /// ОТЧЕТ ОБ УТИЛИЗАЦИИ
    /// </summary>
    public class AttributesForUtilizationOrder_Milk
    {
        public string expDate;
        public string expDate72;
        public int usedInProduction;

    }

    public class AttributesForUtilizationOrder_Conserve
    {

        public string? expirationDate;
        public string? expDate72;  
        public string? productionDate;
         
        // public int usedInProduction; 

        public string? alcoholVolume;  // <<< Указывать в товаре (При ТГ. Косметика и бытовая химия) 
        public string? kpp; // Только для ТГ <Строительные материалы> 
        public string? fiasId;
        public string? batchNumber; // номер партии . Только для Молока

        // (|) 
        // Код причины постановки на учет 
        // места осуществления деятельности.
        // Обязателен только для
        // юридического лица.Для
        // физического лица заполнение
        // игнорируется. 
    }

    //public AttributesForUtilizationOrder(
    ///*  string expDate, string expDate72, int usedInProduction, string expDateConditions = null, string productionDate = null, string batchNumber = null*/)
    //{ // или API
     
    //}
     
    ///<summary>
    /// Класс для работы с бизнес заказами
    /// 1) Создание |orderDtoMilk>OrderResult|
    /// 2) Статус бизнес заказов |Контент отсутствует>OrdersSummaries|
    /// 3) Статус буфера бизнес заказа |Контент отсутствует>BufferStatus|
    /// 4) Закрытие подзаказа (по товару) в бизнес заказе |Контент отсутствует>OMSIdentifier|
    /// 5) Закрытие самого бизнес заказа????? нету в API
    ///</summary>
    public class Order
    {
        ///<summary>
        ///Класс cоздания заказа на эмиссию кодов маркировки
        ///Тип - POST
        ///Запрос - https://intuot.crpt.ru:12011/api/api/v2/milk/orders?
        ///Параметры: omsId
        ///Заголовки: clientToken
        ///Контент - orderDtoMilk
        ///Контент ответа - OrderResult
        ///</summary>
        public class OrderDto
        {
            /// <summary>
            /// Конструктор
            /// </summary>
            public OrderDto(AttributesForCreationOrder attributes, string productGroup, string serviceProviderId = null, List<OrderProduct> products = null)
            {
                if (products == null)
                {
                    this.products = new List<OrderProduct>();
                }
                else
                {
                    this.products = products;
                }


                this.attributes = attributes;

                this.productGroup = productGroup;

                this.serviceProviderId = serviceProviderId;
            }

            //productGroup == "milk" товарная группа должна быть СУЗ v.3

            public string productGroup;

            ///<summary>
            ///Список товаров
            ///</summary>
            public List<OrderProduct> products = new List<OrderProduct>();

            /// <summary>
            /// Список атрибутов v 3.0
            /// </summary>
            public AttributesForCreationOrder attributes;

            /// <summary>
            /// 
            /// </summary>
            public string serviceProviderId;

            ///<summary>
            ///Перечисление к параметру СreateMethodType
            ///</summary>
            public enum СreateMethodType
            {
                ///<summary>
                ///Константа к createMethodType (Самостоятельно).
                ///Задается если не указан serviceProviderId
                ///</summary>
                SELF_MADE,
                ///<summary>
                ///Константа к createMethodType (ЦЭМ - центр этикировки и маркировки).
                ///Задается если указан serviceProviderId
                ///</summary>
                CEM,
                ///<summary>
                ///Константа к createMethodType (Контрактное производство).
                ///Задается если указан serviceProviderId
                ///</summary>
                СM,
                ///<summary>
                ///Константа к createMethodType (Логистический склад).
                ///Задается если указан serviceProviderId
                ///</summary>
                CL,
                ///<summary>
                ///Константа к createMethodType (Комиссионная площадка).
                ///Задается если указан serviceProviderId
                ///</summary>
                CA
            }
            ///<summary>
            ///Перечисление к параметру ReleaseMethodType
            ///</summary>
            public enum ReleaseMethodType
            {
                ///<summary>
                ///Константа к releaseMethodType (Производство в РФ)
                ///</summary>
                PRODUCTION,
                ///<summary>
                ///Константа к releaseMethodType (Импорт)
                ///</summary>
                IMPORT,
                ///<summary>
                ///Константа к releaseMethodType (Маркировка остатков, для обувников)
                ///</summary>
                REMAINS,
                ///<summary>
                ///Константа к releaseMethodType (Ввезен в РФ из стран ЕАЭС, для обувников)
                ///</summary>
                CROSSBORDER,
                ///<summary>
                ///Константа к releaseMethodType (???)
                ///</summary>
                REMARK,
                ///<summary>
                ///Константа к releaseMethodType (???)
                ///</summary>
                COMMISSION,
                ///<summary>
                ///Константа к releaseMethodType (???)
                ///</summary>
                CONTRACT_PRODUCTION
            }
            /// <summary>
            /// Перечисление к параметру PaymentType (Приведение к INT32)
            /// </summary>
            public enum PaymentType
            {
                ///<summary>
                ///Константа к PaymentType (Оплата по эмиссии)
                ///</summary>
                Emission = 1,
                ///<summary>
                ///Константа к PaymentType (Оплата по нанесению)
                ///</summary>
                Utilization = 2
            }
        }

        ///<summary>
        ///Класс ответа на запрос (создание заказа на эмиссию кодов маркировки) 
        ///</summary>
        public class OrderResult
        {
            ///<summary>
            ///Уникальный идентификатор СУЗ
            ///</summary>
            public string omsId;
            ///<summary>
            ///Уникальный идентификатор бизнес заказа на эмиссию КМ
            ///</summary>
            public string orderId;
            ///<summary>
            ///Время планируемого выполнения заказа (мс)
            ///</summary>
            public long expectedCompleteTimestamp;
        }

        ///<summary>
        ///Структура статусов бизнес-заказов  
        ///Тип - GET
        ///Запрос - https://intuot.crpt.ru:12011/api/v2/milk/orders?
        ///Параметры: omsId
        ///Заголовки: clientToken
        ///Контент - отсутствует
        ///Контент ответа - OrdersSummaries
        ///</summary>
        public class OrdersSummaries
        {
            ///<summary>
            ///Уникальный идентификатор СУЗ
            ///</summary>
            public string omsId;
            ///<summary>
            ///Список бизнес-заказов с их статусами
            ///</summary>
            public List<OrderSummaryDto> orderInfos = new List<OrderSummaryDto>();
        }



        ///<summary>
        /// Класс объекта статусов бизнес заказов
        ///</summary>
        public class OrderSummaryDto
        {
            ///<summary>
            ///Время создания заказа
            ///</summary>
            public long createdTimestamp;
            ///<summary>
            ///Причина отклонения заказа
            ///</summary>
            public string declineReason;
            ///<summary>
            ///Идентификатор бизнес-заказа
            ///</summary>
            public string orderId;
            ///<summary>
            ///Статус бизнес-заказа (Константа)
            ///</summary>
            public string orderStatus;
            ///<summary>
            ///Список информации о статусе буферов
            ///</summary>
            public List<BufferInfo> buffers = new List<BufferInfo>();
        }




        //"leftInBuffer": 20,
        //"totalCodes": 20,
        //"unavailableCodes": 0,
        //"gtin": "01334567894339",
        //"bufferStatus": "ACTIVE",
        //"templateId": 50

        //[{"leftInBuffer":0,
        //    "totalCodes":70,
        //    "poolsExhausted":false,
        //    "unavailableCodes":0,
        //    "availableCodes":0,
        //    "gtin":"04605454000482",
        //    "bufferStatus":"PENDING",
        //    "totalPassed":0,
        //    "expiredDate":1722577805967,
        //    "cisType":"UNIT",
        //    "templateId":20}]



        ///<summary>
        /// Класс объекта буфера бизнес заказа
        ///</summary>
        public class BufferInfo
        {
            ///<summary>
            ///Остаток КМ в буфере СУЗ
            ///</summary>
            public int leftInBuffer;
            ///<summary>
            ///Общее кол-во заказанных КМ для товара
            ///</summary>
            public int totalCodes;

            ///<summary>
            ///Закончились КМ в пулах РЭ
            ///</summary>
            public bool poolsExhausted;

            ///<summary>
            ///Общее кол-во недоступных КМ для товара в связи с техническими причинами
            ///</summary>
            public int unavailableCodes;

            ///<summary>
            ///Общее кол-во доступных КМ для товара в буфере и пулах регистратора
            ///</summary>
            public int availableCodes;

            ///<summary>
            ///GTIN товара
            ///</summary>
            public string gtin;

            ///<summary>
            ///Статус буфера (Константа)
            ///</summary>
            public string bufferStatus;

            ///<summary>
            ///Суммарное кол-во КМ полученных из буфера
            ///</summary>
            public int totalPassed;
            /// <summary>
            /// Дата истечения срока годности КМ в Unix time. Равна нулю если срок годности не ограничен.
            /// </summary>
            public long expiredDate;

            // public string cisType;

            //====================================================== СУЗ 3.0
            /// <summary>
            /// Тип кода маркировки. 
            ///  Допустимые значения указаны в
            ///справочнике «Тип кода
            ///маркировки» (см.раздел
            /// 5.3.1.10)
            /// </summary>
            public int templateId;


            public string rejectionReason;
            //=======================================================

        }

        ///<summary>
        /// Класс объекта информации пулов буфера
        ///</summary>
        public class PoolInfo
        {
            ///<summary>
            ///Готовность РЭ (регистратора эмиссий)
            ///</summary>
            public bool isRegistrarReady;
            ///<summary>
            ///Метка времени последней наблюдавшейся ошибки РЭ
            ///</summary>
            public long lastRegistrarErrorTimestamp;
            ///<summary>
            ///Оставшеесе кол-во КМ в пуле
            ///</summary>
            public int leftInRegistrar;
            ///<summary>
            ///Заказанное кол-во КМ в пуле
            ///</summary>
            public int quantity;
            ///<summary>
            ///Количество ошибок РЭ
            ///</summary>
            public int registrarErrorCount;
            ///<summary>
            ///Номер РЭ
            ///</summary>
            public string registrarId;
            ///<summary>
            ///Причина отказа
            ///</summary>
            public string rejectionReason;
            ///<summary>
            ///Статус пула (Константа на основе PoolStatusEnum)
            ///</summary>
            public string status;
        }

        ///<summary>
        ///Класс статуса буфера бизнес-заказа по заданному GTIN  
        ///Тип - GET
        ///Запрос - https://intuot.crpt.ru:12011/api/v2/milk/buffer/status?
        ///Параметры: omsId, orderId
        ///Заголовки: clientToken
        ///Контент - отсутствует
        ///Контент ответа - BufferStatus
        ///</summary>
        public class ResponseBufferStatus
        {
            /// <summary>
            /// Буфер бизнес заказа 
            /// </summary>
            public BufferInfo bufferInfo;
        }

        ///<summary>
        ///Класс закрытия подзаказа по заданному GTIN  
        ///Тип - POST
        ///Запрос - https://intuot.crpt.ru:12011/api/v2/milk/buffer/close?
        ///Параметры: omsId, gtin, lastBlockId, orderId
        ///Заголовки: clientToken
        ///Контент - отсутствует
        ///Контент ответа - OMSIdentifier
        ///</summary>
        public class OMSIdentifier
        {
            ///<summary>
            ///Идентификатор СУЗ
            ///</summary>
            public string OmsId { get; set; }
        }

        /// <summary>
        /// Класс объекта продукта в бизнес заказе
        /// </summary>
        public class OrderProduct
        {

            /// <summary>
            /// Конструктор
            /// </summary>
            /// <param name="gtin"> GTIN товара </param>
            /// <param name="quantity"> Кол-во КМ </param>
            /// <param name="serialNumberType"></param>
            /// <param name="templateId"></param>
            /// <param name="cisType"></param>
            /// <param name="exporterTaxpayerId"></param>
            /// <param name="serialNumbers"></param>
            public OrderProduct(string gtin, int quantity, SerialNumberType serialNumberType, TemplateId templateId, CisType cisType, string exporterTaxpayerId = null, List<string> serialNumbers = null)
            {
                this.serialNumbers = serialNumbers;                         // 1
                this.gtin = gtin;                                           // 1
                this.quantity = quantity;                                   // 1
                this.serialNumberType = serialNumberType.ToString();        // 1
                this.templateId = (int)templateId;                          // 1
                this.cisType = cisType.ToString();                          // 1
                this.exporterTaxpayerId = exporterTaxpayerId;               // 0 - null
            }
            /// <summary>
            /// Тип кода (задается константой CisType)
            /// </summary>
            public string cisType;
            /// <summary>
            /// ИНН/УНБ (или аналог) экспортера
            /// </summary>
            public string exporterTaxpayerId;
            ///<summary>
            ///GTIN продукта String(14)
            ///</summary>
            public string gtin;
            ///<summary>
            ///Количество кодов маркировки (Макс 150000)
            ///</summary>
            public int quantity;
            ///<summary>
            ///Способ генерации серийных номеров (задается константой SerialNumberType)
            ///</summary>
            public string serialNumberType;
            ///<summary>
            ///Лист серийных номеров (Поле указывается если способ генерации КМ serialNumberType="SELF_MADE"
            ///</summary>
            public List<string> serialNumbers;
            ///<summary>
            ///Идентификатор шаблона КМ (для молока шаблон №6)
            ///</summary>
            public int templateId;

            /// <summary>
            /// Перечисление к параметру SerialNumberType
            /// </summary>
            public enum SerialNumberType
            {
                ///<summary>
                ///Константа к serialNumberType (самостоятельно)
                ///</summary>
                SELF_MADE,
                ///<summary>
                ///Константа к serialNumberType (оператором ИС МП)
                ///</summary>
                OPERATOR
            }

            /// <summary>
            /// Шаблоны кода под разные товары (Приведение к INT)
            /// </summary>
            public enum TemplateId
            {
                Null = 0,
                /// <summary>
                /// Обувь
                /// </summary>
                Boots = 1,
                /// <summary>
                /// Табак (блоки)
                /// </summary>
                TobaccoBlock = 3,
                /// <summary>
                /// Табачная продукция (пачки)
                /// </summary>
                TobaccoBox = 4,
                /// <summary>
                /// Лекарственные препараты для медицинского применения
                /// </summary>
                Medicinal = 5,
                /// <summary>
                /// Шины и покрышки пневматические резиновые новые
                /// </summary>
                Tires = 7,
                /// <summary>
                /// Фотокамеры (кроме кинокамер), фотовспышки и лампы-вспышки
                /// </summary>
                Cameras = 8,
                /// <summary>
                /// Духи и туалетная вода
                /// </summary>
                Perfume = 9,
                /// <summary>
                /// Предметы одежды, белье постельное, столовое, туалетное и кухонное
                /// </summary>
                Lp = 10,
                /// <summary>
                /// Велосипеды и велосипедные рамы
                /// </summary>
                Bicycles = 11,
                /// <summary>
                /// Кресла коляски 
                /// </summary>
                Wheelchairs = 12,
                /// <summary>
                /// Упакованная вода  
                /// </summary>
                Water = 16,
                /// <summary>
                /// Пиво, напитки, изготавливаемые на основе пива и слабоалкогольные напитки
                /// </summary>
                Beer = 18,
                /// <summary>
                /// Молочная продукция 
                /// </summary> 
                Milk = 20,
                /// <summary>
                /// Консервы
                /// </summary>
                Conserve_FULL = 48,

                /// <summary>
                /// Консервы
                /// </summary>
                Conserve_MINI = 49,
            }

            /// <summary>
            /// Перечисление к параметру CisType
            /// </summary>
            public enum CisType
            {
                /// <summary>
                /// Единица товара
                /// </summary>
                UNIT,
                /// <summary>
                /// Комплект
                /// </summary>
                BUNDLE,
                /// <summary>
                /// Групповая потребительская упаковка
                /// </summary>
                GROUP,
                /// <summary>
                /// Набор
                /// </summary>
                SET
            }
        }

        ///<summary>
        ///Статус бизнес-заказа (Константа)
        ///</summary>
        public enum OrderStatusEnum
        {
            /// <summary>
            /// Нет значения
            /// </summary>
            NULL,
            /// <summary>
            /// Создан
            /// </summary>
            CREATED,
            /// <summary>
            /// Ожидание
            /// </summary>
            PENDING,
            /// <summary>
            /// Отклонен
            /// </summary>
            DECLINED,
            /// <summary>
            /// Одобрен
            /// </summary>
            APPROVED,
            /// <summary>
            /// Готов
            /// </summary>
            READY,
            /// <summary>
            /// Израсходован
            /// </summary>
            EXPIRED,
            /// <summary>
            /// Закрыт
            /// </summary>
            CLOSED
        }

        /// <summary>
        /// Статус пула
        /// </summary>
        public enum PoolStatusEnum
        {
            ER_NOT_AVAILABLE,
            REQUEST_ERROR,
            REQUESTED,
            IN_PROCESS,
            READY,
            CLOSED,
            DELETED,
            REJECTED
        }

        /// <summary>
        /// Способ формирования индивидуального серийного номера
        /// </summary>
        public enum SerialNumberType
        {
            SELF_MADE,
            OPERATOR
        }
    }

    ///<summary>
    ///Классы агрегаций
    /// 1) Отчет об агрегации |AggregationReportDtoMilk>ReportResult|
    /// 2) Статус отчета об агрегации (нет полезной информации)
    ///</summary>
    public class Aggregation
    {
        ///<summary>
        ///Класс отчета об агрекации КМ
        ///Тип - POST
        ///Запрос - https://intuot.crpt.ru:12011/api/api/v2/milk/utilisation?
        ///Параметры: omsId
        ///Заголовки: clientToken, userName
        ///Контент - utilisationReportDto 
        ///Контент ответа - ReportResult
        ///</summary>
        public class AggregationReportDtoMilk
        {

            /// <summary>
            /// Товарная группа 
            /// </summary>
            public string productGroup;

            ///<summary>
            ///ИНН компании
            ///</summary>
            public string participantId;

            // Атрибутов в молочной продукции нет (Не является обязательным) 

            ///<summary>
            ///Лист аграгрекации
            ///</summary>
            public List<AggregationUnit> aggregationUnits = new List<AggregationUnit>();



        }

        ///<summary>
        ///Класс отчета об агрекации КМ
        ///Тип - POST
        ///Запрос - https://intuot.crpt.ru:12011/api/api/v2/milk/utilisation?
        ///Параметры: omsId
        ///Заголовки: clientToken, userName
        ///Контент - utilisationReportDto 
        ///Контент ответа - ReportResult
        ///</summary>
        public class AggregationInfo
        {
            ///<summary>
            ///Аграгрекация
            ///</summary>
            public AggregationUnit aggregationUnit = new AggregationUnit();
            ///<summary>
            ///ИНН компании
            ///</summary>
            public string participantId;
            /// <summary>
            /// Информация о продукте
            /// </summary>
            public ProductInfo productsInfo = new ProductInfo();
        }

        ///<summary>
        ///Структура агрегации
        ///</summary>
        public class AggregationUnit
        {

            ///<summary>
            ///Фактическое количество штук в агрегации
            ///</summary>
            public int aggregatedItemsCount;

            ///<summary>
            ///Тип агрегации (задается константами AggregationType)
            ///</summary>
            public string aggregationType;

            ///<summary>
            ///Емкость агрегации (упаковки)
            ///Параметры Enum
            ///</summary>
            public int aggregationUnitCapacity;

            ///<summary>
            ///Лист агрегированных КМ, товарная номенклатура + серийный номер
            ///</summary>
            public List<string> sntins = new List<string>();

            ///<summary>
            ///Идентификационный штрих код агрегации GS128 (SSID)
            ///</summary>
            public string unitSerialNumber;

        }

        /// <summary>
        /// Информация о продукте
        /// </summary>
        public class ProductInfo
        {
            /// <summary>
            /// Gtin
            /// </summary>
            public string gtin;
            /// <summary>
            /// Название
            /// </summary>
            public string name;
        }

        /// <summary>
        /// Тип агрегации
        /// </summary>
        public enum AggregationType
        {
            /// <summary>
            /// Отсутствует
            /// </summary>
            Null,
            ///<summary>
            ///Новая агрегация
            ///</summary>
            AGGREGATION,
            ///<summary>
            ///Обновление агрегации
            ///</summary>
            UPDATE
        }



    }

    /// <summary>
    /// Классы отчетов
    /// </summary>
    public class Report
    {
        ///<summary>
        ///Классы информации о статусе отчета по его идентификатору
        ///Тип - GET
        ///Запрос - https://intuot.crpt.ru:12011/api/v2/milk/report/info?
        ///Параметры: omsId, reportId
        ///Заголовки: clientToken 
        ///Контент - отсутствует
        ///Контент ответа - ReportStatusDto
        ///</summary>
        public class ReportStatusDto
        {
            /// <summary>
            /// Идентификатор СУЗ
            /// </summary>
            public string omsid;
            /// <summary>
            /// Идентификатор отчета
            /// </summary>
            public string reportId;
            ///<summary>
            ///Статус отчета (константы)
            ///</summary>
            public string reportStatus;
            /// <summary>
            /// Причина отклонения отчета (обнаруженная ошибка)
            /// </summary>
            public string errorReason;
        }

        ///<summary>
        ///Класс ответа (отправка отчета об агрекации КМ) 
        ///</summary>
        public class ReportResult
        {
            ///<summary>
            ///Идентификатор СУЗ
            ///</summary>
            public string omsId;
            ///<summary>
            ///Идентификатор отчета
            ///</summary>
            public string reportId;
        }

        ///<summary>
        ///Статус отчета (константы)
        ///</summary>
        public enum ReportStatusEnum
        {
            /// <summary>
            /// Пусто
            /// </summary>
            NULL,
            /// <summary>
            /// В ПРОЕКТЕ
            /// </summary>
            DRAFT,
            /// <summary>
            /// РАССМАТРИВАЕМЫЙ
            /// </summary>
            PENDING,
            /// <summary>
            /// ПРОВЕРЯЕТСЯ
            /// </summary>
            CHECK,
            /// <summary>
            /// Готов к отправке
            /// </summary>
            READY_TO_SEND,
            /// <summary>
            /// Отклонен
            /// </summary>
            REJECTED,
            /// <summary>
            /// Отправлен
            /// </summary>
            SENT,
            /// <summary>
            /// Обработка
            /// </summary>
            PROCESSED
        };
    }


    public class DataForRegistrationClientResponse
    {

        /// <summary>
        /// STATUS 
        /// </summary>
        public string status;

        /// <summary>
        /// Подключение СУЗ. Внешнее
        /// </summary>
        public string omsConnection;

        /// <summary> 
        /// Наименование экземпляра  
        /// интеграционного решения(внешнего подключения). 
        /// Содержится в ответе, если status = SUCCESS  
        /// </summary>
        public string name;

        /// <summary>
        /// Причина отклонения запроса на  регистрацию установки экземпляра интеграционного решения. 
        /// Содержится в ответе, если status = REJECTED
        /// </summary>
        public string rejectionReason;
    }

    public class DataForRegistrationClientRequest
    {

        public string address;
        public string name;


    }

    ///<summary>
    /// Классы для работы с кодами маркировки 
    /// 1) Получить КМ |Контент отсутствует>CodesDtoFast|
    /// 2) Получить КМ повторно |Контент отсутствует>CodesDtoRetry|
    /// 3) Отправить отчет о нанесении (утилизации) |UtilisationReportDto>ReportResult|
    /// 4) Отправить отчет об использовании и автоматическом вводе в оборот (Не реализовано, в pdf документации на СУЗ этого вообще нету)
    /// 5) Запрос номера документа отчета о вводе в оборот (Не реализовано, в pdf документации на СУЗ этого вообще нету)
    ///</summary>
    public class DataMatrix
    {
        ///<summary>
        ///Класс для получения кодов маркировки для заданного товара
        ///Тип - GET 
        ///Запрос - https://intuot.crpt.ru:12011/api/v2/milk/codes?
        ///Параметры: lastBlockId, gtin, omsId, orderId, quantity
        ///Заголовки: clientToken
        ///Контент - Отсутствует
        ///Контент ответа - CodesDtoFast
        ///</summary>
        public class CodesDto
        {
            ///<summary>
            ///Идентификатор блока кодов
            ///</summary>
            public string blockId;
            ///<summary>
            ///Коды маркировки
            ///</summary>
            public List<string> codes;
            ///<summary>
            ///Идентификатор СУЗ
            ///</summary>
            public string omsId;
        }

        ///<summary>
        /// Класс ответа на получение идентификационных блоков кодов маркировки для заданного товара 
        ///Тип - GET
        ///Запрос - https://intuot.crpt.ru:12011/api/v2/milk/codes/blocks?
        ///Параметры: omsId, gtin, orderId
        ///Заголовки: clientToken
        ///Контент - отсутствует
        ///Контент ответа - BlocksDto
        ///</summary>
        public class BlocksDto
        {
            ///<summary>
            ///Список блоков
            ///</summary>
            public List<BlockDto> blocks;
            ///<summary>
            ///Уникальный идентификатор бизнес-заказа на эмиссию КМ
            ///</summary>
            public string orderId;
            ///<summary>
            ///Идентификатор СУЗ
            ///</summary>
            public string omsId;
            ///<summary>
            ///GTIN товара
            ///</summary>
            public string gtin;
        }

        ///<summary>
        ///Класс блока кодов маркировки
        ///</summary>
        public class BlockDto
        {
            ///<summary>
            ///Дата, время создания пакета кодов маркировки
            ///</summary>
            public long blockDateTime;
            ///<summary>
            ///Уникальный идентификатор блока бизнес-заказа на эмиссию КМ
            ///</summary>
            public string blockId;
            ///<summary>
            ///Количество КМ в блоке
            ///</summary>
            public int quantity;
        }

        /// <summary>
        /// Класс. Отчет о выбытии/отбраковке
        /// </summary>
        public class DropoutReportDto
        {

            public string productGroup;

            /// <summary>
            /// Причина выбытия. (Задается константой DropoutReason)
            /// </summary>
            public string dropoutReason;

            ///<summary>
            /// Массив выбывших КМ – полные коды маркировки (включая код проверки)
            ///</summary>
            public List<string> sntins;
        }

        /////<summary>
        /////Класс отправки отчета об утилизации кодов маркировки в СУЗ
        /////Тип - POST
        /////Запрос - https://intuot.crpt.ru:12011/api/v2/milk/utilisation?
        /////Параметры: omsId
        /////Заголовки: clientToken, userName
        /////Контент - UtilisationReportDto
        /////Контент ответа - ReportResult
        /////</summary>
        //public class UtilisationReportDtoMilk
        //{

        //    public string productGroup;
        //    ///<summary>
        //    ///Емкость упаковки (Внимательно формировать!)
        //    ///</summary>
        //    public string capacity;
        //    /// <summary>
        //    /// Тип кода (Константа CisType
        //    /// <summary>
        //    public string cisType;

        //    ///<summary>
        //    ///Список строк КМ (полный код маркировки, включая код проверки) (Максимум 30000)
        //    ///</summary>
        //    public List<string> sntins;
        //    ///<summary>
        //    ///Тип использования (Константа UsageType)
        //    ///</summary>
        //    public string usageType; 

        //    /// <summary>
        //    /// Класс атрибутов
        //    /// </summary>
        //    public AttributesForUtilizationOrder attributes; // to => expDate,  expDate72,  usedInProduction
        //}

        ///<summary>
        ///Класс отправки отчета об утилизации кодов маркировки в СУЗ
        ///Тип - POST
        ///Запрос - https://intuot.crpt.ru:12011/api/v2/milk/utilisation?
        ///Параметры: omsId
        ///Заголовки: clientToken, userName
        ///Контент - UtilisationReportDto
        ///Контент ответа - ReportResult
        ///</summary>
        public class UtilisationReportDto_Milk
        {

            public string productGroup;

            ///<summary>
            ///Список строк КМ (полный код маркировки, включая код проверки) (Максимум 30000)
            ///</summary>
            public List<string> sntins;

            /// <summary>
            /// Класс атрибутов
            /// </summary>
            public AttributesForUtilizationOrder_Milk attributes; // to => expDate,  expDate72,  usedInProduction
        }


        public class UtilisationReportDto_Conserve
        {

            public string productGroup;

            ///<summary>
            ///Список строк КМ (полный код маркировки, включая код проверки) (Максимум 30000)
            ///</summary>
            public List<string> sntins;

            /// <summary>
            /// Класс атрибутов
            /// </summary>
            public AttributesForUtilizationOrder_Conserve attributes; // to => expDate,  expDate72 
        }

        /// <summary>
        /// Причина выбытия
        /// </summary>
        public enum DropoutReason
        {
            /// <summary>
            /// брак
            /// </summary>
            DEFECT,
            /// <summary>
            /// истек срок годности
            /// </summary>
            EXPIRY,
            /// <summary>
            /// лабораторные образцы
            /// </summary>
            QA_SAMPLES,
            /// <summary>
            /// отзыв с рынка
            /// </summary>
            PRODUCT_RECALL,
            /// <summary>
            /// рекламация
            /// </summary>
            COMPLAINTS,
            /// <summary>
            /// тестирование продукта
            /// </summary>
            PRODUCT_TESTING,
            /// <summary>
            /// демонстрационные образецы
            /// </summary>
            DEMO_SAMPLES,
            /// <summary>
            /// дугие причины
            /// </summary>
            OTHER,
            /// <summary>
            /// утрата товара
            /// </summary>
            DAMAGE_LOSS,
            /// <summary>
            /// уничтожение товара
            /// </summary>
            DESTRUCTION,
            /// <summary>
            /// ликвидация предприятия
            /// </summary>
            LIQUIDATION,
            /// <summary>
            /// конфискация товара
            /// </summary>
            CONFISCATION
        }

        /// <summary>
        /// Тип использования кодов
        /// </summary>
        public enum UsageType
        {
            /// <summary>
            /// КМ был передан на производственную линию (данное значение не используется) 
            /// </summary>
            USED_FOR_PRODUCTION,
            /// <summary>
            /// Производственная линия отправила КМ на принтер (данное значение не используется) 
            /// </summary>
            SENT_TO_camera,
            /// <summary>
            /// КМ был напечатан
            /// </summary>
            PRINTED,
            /// <summary>
            /// Подтверждённая потеря КМ принтером (данное значение не используется)
            /// </summary>
            PRINTER_LOST,
            /// <summary>
            /// Нанесение КМ подтверждено
            /// </summary>
            VERIFIED
        }
    }

    /// <summary>
    /// Класс результатов обработки запроса
    /// </summary>
    public class Result
    {

        ///<summary>
        ///Структура ответа с ошибкой 
        ///</summary>
        public class OmsRestResult
        {
            ///<summary>
            ///Список полевых ошибок
            ///</summary>
            public List<OmsApiFieldError> fieldErrors;
            ///<summary>
            ///Список глобальных ошибок
            ///</summary>
            public List<OmsApiGlobalError> globalErrors;
            ///<summary>
            ///Результат (true/False)
            ///</summary>
            public bool success;
        }

        ///<summary>
        ///Класс полевой ошибки
        ///</summary>
        public class OmsApiFieldError
        {
            /// <summary>
            /// Номер ошибки
            /// </summary>
            public int errorCode;
            ///<summary>
            ///Ошибка
            ///</summary>
            public string fieldError;
            ///<summary>
            ///Имя
            ///</summary>
            public string fieldName;
        }

        ///<summary>
        ///Класс глобальной ошибки
        ///</summary>
        public class OmsApiGlobalError
        {
            /// <summary>
            /// Номер ошибки
            /// </summary>
            public int errorCode;
            ///<summary>
            ///Ошибка
            ///</summary>
            public string error;
        }
    }

    /// <summary>
    /// Тип кода
    /// </summary>
    public enum CisType
    {
        /// <summary>
        /// Единица товара
        /// </summary>
        UNIT,
        /// <summary>
        /// Комплект
        /// </summary>
        BUNDLE,
        /// <summary>
        /// Групповая потребительская упаковка
        /// </summary>
        SET,
        /// <summary>
        /// Набор
        /// </summary>
        GROUP
    }
}
