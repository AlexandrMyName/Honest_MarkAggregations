using System.Text;


namespace rabbit_lib.HonestsignDTOs.dtos.trueApiDatas
{

    public class TrueApi_datas
    {

        #region Получение информации о отчёте TRUE API (ВВОД В ОБОРОТ)


      
        public class ResultOfGettingReportStatus
        {

            public string? number;
            public string? docDate;
            public string? receivedAt;
            public string? type;  
            public string? status;
            public string? senderInn;
            public string? senderName;
            public string? receiverInn;
            public string? receiverName;
            public string? invoiceNumber;
            public string? invoiceDate;
            public string? relatedDocId;
            public bool input;
            public string? body; // что это за хуета
            
            public List<string>? errors;
            public List<CommonErrorsResultOfGettingReportStatus>? commonErrors;

            public List<string>? productGroup;
            public List<int>? productGroupId;
              
        }


        public class CommonErrorsResultOfGettingReportStatus
        {

            public string? errorCode;
            public string? errorMessage;
            public string? errorObject; 
        }
        

        public class BodyResultOfGettingReportStatus
        {

            public string? number;
            public string? docDate;
            public string? receivedAt;
            public string? type;
            public string? status;
            public string? senderInn;
            public string? senderName;
            public string? receiverInn;
            public string? receiverName;
            public string? invoiceNumber;
            public string? invoiceDate;
            public string? relatedDocId;
            public string? body;




        } 

        //curl -X GET "<url стенда v3>/receipt/documents?id=000000000000000001"-H "Authorization: Bearer <ТОКЕН>"
        //public class OperationTrueApiReportStatus
        //{

        //    public string? operationId;
        //    public string? operationType;
        //    public string? operationDate;
        //    public DetailsOperationTrueApiReportStatus details;



        //}

        //public class DetailsOperationTrueApiReportStatus
        //{
        //    public string? ofdInn;
        //    public bool successful;
        //    public string? documentType;
        //    public long documentNumber;
        //    public string? documentDateTime;
        //    public List<string> productGroups;

        //}

        //public class ResultTrueApiReportStatus
        //{

        //    public string? resultDocId;
        //    public string? resultDocDate;
        //    public string? sourceDocId;
        //    public string? sourceDocDate;
        //    public string? state;
        //    public int code;
        //    public string? description;
        //    public List<OperationTrueApiReportStatus> operations;
        //}
        #endregion




        public class SetGtinDto
        {

            public string? gtin;
            public int quantity;
        }


        public class ForeignProducerDto
        {
            public string? name;
            public string? inn;
            public string? kpp;
            public string? gcp;
            public string? gln;
            public string? address;
        }


        public class ExporterDto
        {
            /// <summary>
            /// Имя заявителя
            /// </summary>
            public string? exporterName;

            /// <summary>
            ///  ИНН
            /// </summary>
            public string? exporterTaxpayerId;

            public string? kpp;

            /// <summary>
            /// Глобальный идентификатор компании в GS1
            /// </summary>
            public string? gcp;

            public string? gln;

            /// <summary>
            /// Адрес производственной площадки
            /// </summary>
            public string? manufactureAddress;



        }


        public class ReasonCertMissingDetailsDto
        {
            /// <summary>
            /// Значение атрибута
            /// </summary>
            public string? value;

            /// <summary>
            /// Тип атрибута
            /// </summary>
            public string? type;

            /// <summary>
            /// кто придумывал названия - Тип атрибута
            /// </summary>
            public bool typeBool;


        }

        public class StorageCondition
        {
            /// <summary>
            /// Условия хранения
            /// </summary>
            public string? storageConditionName;

            /// <summary>
            /// Идентификатор хранения
            /// </summary>
            public int storageConditionId;



        }


        public class GetProductsInfoResult
        {
            // public int id; // В СТАРОЙ ВЕРСИИ !!!  УДАЛИТЬ В НОВОЙ  (V4 7 мес) Честный знак так решил , плевать им на все
            public string? name;
            public string? gtin;

            /// <summary>
            /// Брэнд
            /// </summary>
            public string? brand;

            public string? packageType;
            public int innerUnitCount;
            public string? model;

            public string? inn;

            public ExporterDto? exporter;

            public List<string>? permittedInns;

            /// <summary>
            /// ID товарной группы
            /// </summary>
            public int productGroupId;

            /// <summary>
            /// Признак подписания карточки товара в НКМТ ( Важно! ) стоит проверять
            /// </summary>
            public bool goodSignedFlag;

            /// <summary>
            /// Признак готовности к маркировки
            /// </summary>
            public bool goodMarkFlag;

            /// <summary>
            /// Признак готовности к обороту
            /// </summary>
            public bool goodTurnFlag;

            /// <summary>
            /// Признак «Комплект» в карточке товара в  НКМТ
            /// </summary>
            public bool isKit;

            /// <summary>
            /// Признак «Технологический» в карточке товара в НКМТ
            /// </summary>
            public bool isTechGtin;

            /// <summary>
            /// Ошибка заполнения атрибутов и подписания карточки товара в НКМТ
            /// </summary>
            public string? explain;

            ///Объект с данными о производителе
            public ForeignProducerDto? foreignProducer;

            /// <summary>
            /// Признак «Набор» в НКМТ
            /// </summary>
            public bool isSet;

            /// <summary>
            /// Массив кодов товара, входящих в состав набора
            /// 
            /// </summary>
            public List<SetGtinDto>? setGtin; // пока не знаю 

            /// <summary>
            /// «trade-unit» — единица товара; «inner-pack» — групповая упаковка
            /// Надо ли
            /// </summary>
            public string? level;

            /// <summary>
            /// Код товара вложения в
            ///упаковку(GTIN
            ///потребительской
            ///упаковки).
            ///Параметр
            ///является
            ///обязательным,
            ///если значение
            ///параметра «level"
            ///(«Уровень
            ///упаковки») не
            ///равно «trade-unit»
            ///(«Единица
            ///товара»
            /// </summary>
            public long mainGtin;

            /// <summary>
            /// Кол-во вложений в упаковку
            /// </summary>
            public int multiplier;

            /// <summary>
            /// Требования подтверждения соответствия отсутствуют; основание
            /// </summary>
            public string? reasonCertMissing;

            /// <summary>
            /// Требования подтверждения соответствия отсутствуют; основание (раздельный)
            /// </summary>
            public ReasonCertMissingDetailsDto? reasonCertMissingDetails; // OBJECT
             
            /// <summary>
            /// Статус карточки товара из НКМТ
            /// </summary>
            public string? goodStatus;

            public string? productGroup;

            /// <summary>
            /// Номер регламента  / стандарта
            /// </summary>
            public string? standardNumber;

            /// <summary>
            /// Группа тнвЭД 
            /// </summary>
            public string? tnVedCode;

            /// <summary>
            /// КОД ТНВЭД
            /// </summary>
            public string? tnVedCode10;

            /// <summary>
            /// Номер разрешительного документа
            /// beaches
            /// </summary>
            public string? authDocNumber;

            /// <summary>
            /// Код ОКПД2 . 
            /// </summary>
            public string? okpd2Group;

            /// <summary>
            /// Код ОКПД2 (опционально)
            /// </summary>
            public string? okpd2Code;

            /// <summary>
            /// Количество
            /// единиц
            /// употребления в
            /// потребительской
            ///упаковке
            ///(«Альтернативная
            ///табачная
            ///продукция»,
            ///«Антисептики и
            ///дезинфицирующи
            ///е средства»,
            ///«Биологически
            ///активные добавки
            ///к пище»);
            ///Заявленный
            ///объём(«Духи и 
            ///туалетная вода»)
            /// </summary>
            public decimal quantityInPack;

            /// <summary>
            /// Неважно
            /// </summary>
            public string? quantityInPackType;

            /// <summary>
            /// Базовая единица измерения
            /// </summary>
            public string? basicUnit;

            /// <summary>
            /// Состав набора
            /// </summary>
            public string? setDescription;

            /// <summary>
            /// Полное наименование товара
            /// </summary>
            public string? fullName;

            /// <summary>
            /// Способ (вид) производства / обработки
            /// </summary>
            public string? methodProduction;

            /// <summary>
            /// Форма выпуска
            /// </summary>
            public string? releaseForm;

            /// <summary>
            /// Условия хранения
            /// </summary>
            public string? storageConditions;

            ///Идентификатор и условия хранения
            public List <StorageCondition>? storageCondition;

            /// <summary>
            /// Признак переменного веса
            /// </summary>
            public bool isVarQuantity;

            /// <summary>
            /// Заявленный объём / вес нетто
            /// </summary>
            public string? volumeWeight;

            /// <summary>
            /// Диапазон веса, от
            /// </summary>
            public string? weightMin;

            /// <summary>
            /// Диапазон веса, до
            /// </summary>
            public string? weightMax;

            /// <summary>
            /// Вычисленный объём продукта в мл
            /// </summary>
            public int coreVolume;

            /// <summary>
            /// Вычисленный вес (средний вес) продукта в  граммах
            /// </summary>
            public int coreWeight;

            /// <summary>
            /// Объём потребительской единицы
            /// </summary>
            public string? volumeTradeUnit;

            /// <summary>
            /// Срок годности товара
            /// </summary>
            public string? expireDuration;

            /// <summary>
            /// Массив  уникальных значений цветов изделия
            /// </summary>
            public List<string>? colors;

            /// <summary>
            /// Список идентификаторов сертификатов соответствия
            /// </summary>
            public List<string>? conformityCertificate;

            /// <summary>
            /// Список идентификаторов деклараций соответствия
            /// </summary>
            public string ? conformityDeclaration;

            /// <summary>
            /// Список идентификаторов регистрационных удостоверений
            /// </summary>
            public List<string>? registrationCertificate;



            /// <summary>
            /// Список идентификаторов регистрационных удостоверений
            /// </summary>
            // public List<string>? stateRegistrationCertificate;
             
            /// <summary>
            /// Список идентификаторов регистрационных удостоверений
            /// </summary>
            public string? stateRegistrationCertificate;

            /// <summary>
            /// Сведения о разрешительной документации
            /// </summary>
            public GetProductsInfoPermits? permits;


        }

        public class GetProductsInfoPermits
        {

            /// <summary>
            /// Список идентификаторов сертификатов соответствия
            /// </summary>
            public List<string>? conformityCertificate;

            /// <summary>
            /// Список идентификаторов деклараций соответствия
            /// </summary>
            public List<string>? conformityDeclaration;

            /// <summary>
            /// Список идентификаторов регистрационных удостоверений
            /// </summary>
            public List<string>? registrationCertificate;

            /// <summary>
            /// Список свидетельств о государственной регистрации удостоверений
            /// </summary>
            public List<string>? stateRegistrationCertificate;

        }

        public class GetProductsInfoResponse
        {

            public List<GetProductsInfoResult>? results;
            public int total;
            public string? errorCode;
        }

        public class GetProductsInfoRequest
        {
            public List<string>? gtins;
        }

        public class ResultSetGtin
        {
            public string? gtin;
            public int quantity;
        }


        public class ResultOfGettingGtins
        {

            public string? gtin;
            public string? goodStatus;
            public bool isKit;
            public bool isSet;
            public bool isGtinSubaccount;
            public List<ResultSetGtin>? setGtin;
            public string? setDescription;
        }


        public class GetGtinsSuccessRespone
        {
            public List<ResultOfGettingGtins>? results;
            public int total;
            public string? errorCode;
        }


        public class GetGtinsUnsuccessRespone { public string? error_message; }

        /// <summary>
        /// Формат документа - ВЫВОД ИЗ ОБОРОТА
        /// Тип документа - LK_RECEIPT
        /// {
        //  "inn": "1111111111",
        //  "buyer_inn": "7777777777",
        //  "action": "OTHER",
        //  "withdrawal_type_other": "Any text up to 255 characters",
        //  "action_date": "2000-00-00",
        //  "document_type": "OTHER",
        //  "document_number": "00000",
        //  "document_date": "2000-00-20",
        //  "primary_document_custom_name": "Also any text up to 255 characters",
        //  "fias_id": "0bcec0d0-00bc-0e00-b00c-ba0c6f0a0c00",
        //  "products": [
        //  {
        //  "cis": "010111111111111111lBEtVuGyhA0HO",
        //  "product_cost": 10000
        //  },
        //  {
        //  "cis": "010111111111111111JUbiOuE9=NuEG",
        //  "product_cost": 200000
        //  },
        //  {
        //    "cis": "010111111111111111%IfhPcJ/fQxsS",
        //  "product_cost": 300000
        //  },
        //  {
        //    "cis": "0101111111111111110unznYOtprzN,",
        //  "product_cost": 70000
        //  }
        //  ]
        //}
        /// </summary>
        public class LK_RECEIPT
        {
            /// <summary>
            /// ИНН участника оборота товаров 
            /// </summary>
            public string inn;

            /// <summary>
            /// ИНН покупателя (Если есть action == DONATION)
            /// Если причина (action) OWN_USE или PRODUCTION_USE - не обязательный
            /// </summary>
            public string buyer_inn;

            /// <summary>
            /// Дата вывода
            /// </summary>
            public string action_date;

            /// <summary>
            /// Причина выбытия
            /// </summary>
            public string action;

            /// <summary>
            /// Описание причины (Если action == OTHER)
            /// </summary>
            public string withdrawal_type_other;

            /// <summary>
            /// Тип документа 
            /// Обязательный, если в массиве
            //«products» («Массив,
            //содержащий список КИ / КиЗ»)
            //не заполнен параметр
            //«primary_document_type» («Тип
            //первичного документа»). 
            /// </summary>
            public string document_type;

            /// <summary>
            // Обязательный, если заполнен
            //«document_type» («Тип
            //первичного документа») 
            /// </summary>
            public string document_number;

            /// <summary>
            /// Обязательный, если заполнен
            //«document_type» («Тип
            //первичного документа»).
            //Формат:
            //dd.MM.yyyy;
            //yyyy-MM-dd
            /// </summary>
            public string document_date;

        }


        #region Тело
        /// <summary>
        /// Параметры тела запроса
        /// Тип - POST
        /// Запрос - https://ismp.crpt.ru/api/v3/lk/documents/create
        /// Параметры:?pg=Товарная группа
        /// </summary>
        public class Body
        {
            /// <summary>
            /// Тип документа (перечисление DocumentFormat)
            /// Обязательно
            /// Задается преобразованием соответствующего Enum
            /// </summary>
            public string document_format;
            /// <summary>
            /// Тело формируемого документа, переведённое в Base64
            /// Обязательно
            /// </summary>
            public string product_document;
            /// <summary>
            /// Открепленная подпись(УКЭП) в формате Base64
            /// Обязательно
            /// </summary>
            public string signature;
            /// <summary>
            /// Код типа документа (Перечисление Type)
            /// Обязательно
            /// Задается преобразованием соответствующего Enum
            /// См. Справочник "Типы документов"
            /// </summary>
            public string type;


            
        }
        #endregion

        #region КИ
        /// <summary>
        /// Получить информацию о списке КМ
        /// </summary>
        [Serializable]
        public class GetInfoOfCises
        {
            /// <summary>
            /// Список КИ (Без кода проверки)
            /// </summary>
            public List<string> cises = new List<string>();
        }

        /// <summary>
        /// Объект списка информации по КМ
        /// </summary>
        public class CisesInfo
        {
            /// <summary>
            /// Словарь информации по КМ
            /// </summary>
            public CisInfo cisInfo = new CisInfo();
            /// <summary>
            /// Сообщение об ошибке
            /// </summary>
            public string errorMessage;
            /// <summary>
            /// Код ошибки
            /// </summary>
            public string errorCode;
        }

        /// <summary>
        /// Информация о КМ
        /// </summary>
        public class CisInfo
        {
            /// <summary>
            /// Код
            /// </summary>
            public string cis;
            /// <summary>
            /// Товар
            /// </summary>
            public string gtin;
            /// <summary>
            /// Производитель
            /// </summary>
            public string producerName;
            /// <summary>
            /// ИНН производителя
            /// </summary>
            public string producerInn;
            /// <summary>
            /// Статус кода (Соответствует перечислению: StatusCis)
            /// </summary>
            public string status;
            /// <summary>
            /// Дата выпуска КИ (Формат: yyyy-MMddTHH:mm:ss.SSS’Z )
            /// </summary>
            public string emissionDate;
            /// <summary>
            /// Тип выпуска КИ (Сооветствует перечислению: EmissionType)
            /// </summary>
            public string emissionType;
            /// <summary>
            /// Дата нанесения КИ (Формат: yyyy-MMddTHH:mm:ss.SSS’Z )
            /// </summary>
            public string producedDate;
            /// <summary>
            /// Тип упаковки (Соответствует перечислению: PackType)
            /// </summary>
            public string packType;
            /// <summary>
            /// Наименование собственника товара
            /// </summary>
            public string ownerName;
            /// <summary>
            /// ИНН собственника товара
            /// </summary>
            public string ownerInn;
            /// <summary>
            /// Название продукта
            /// </summary>
            public string productName;
            /// <summary>
            /// Бренд
            /// </summary>
            public string brand;
            /// <summary>
            /// Предыдущие номера КИ
            /// </summary>
            public List<string> prevCises;
            /// <summary>
            /// Следующие номера КИ 
            /// </summary>
            public List<string> nextCises;
            /// <summary>
            /// Актуальные особые состояния КИ (Соответствует перечислению: StatusEx)
            /// </summary>
            public string statusEx;
            /// <summary>
            /// КИ в агрегате
            /// </summary>
            public List<CisInfo> children;
            /// <summary>
            /// Количество дочерних КИ
            /// </summary>
            public int countChildren;
            /// <summary>
            /// КИТУ вышестоящего уровня
            /// </summary>
            public string parent;
            /// <summary>
            /// Последний регистрационный номер  документа, зафиксированный в ГИС МТ по этому КИ
            /// </summary>
            public string lastDocId;
            /// <summary>
            /// Дата истечения срока годности (Формат: е yyyy-MMddTHH:mm:ss.SSS’Z (обязательный для ТГ "Молочная продукция"))
            /// </summary>
            public string expireDate;
            /// <summary>
            /// ID производственного ВСД (для продукции, произведённой в РФ) или ID транспортного ВСД(для продукции, произведённой вне РФ)
            /// </summary>
            public string prVetDocument;
            /// <summary>
            /// Дата ввода в оборот с КИ в оборот (Формат: yyyy-MMddTHH:mm:ss.SSS’Z)
            /// </summary>
            public string introducedDate;
            /// <summary>
            /// Наименование экспортёра
            /// </summary>
            public string exporterName;
            /// <summary>
            /// Уникальный идентификатор экспортёра в национальной системе учёта налогоплательщиков
            /// </summary>
            public string exporterTaxpayerId;
            /// <summary>
            /// ИНН текущего владельца товара
            /// </summary>
            public string agentInn;
            /// <summary>
            /// Наименование текущего владельца товара
            /// </summary>
            public string agentName;
            /// <summary>
            /// Дата последнего изменения статуса (Формат: yyyy-MMddTHH:mm:ss.SSS’Z)
            /// </summary>
            public string lastStatusChangeDate;
            /// <summary>
            /// Вид товарооборота (Соответствует перечислению: TurnoverType)
            /// </summary>
            public string turnoverType;
            /// <summary>
            /// Товарная группа (Соответствует перечислению Pg)
            /// </summary>
            public string productGroup;
            /// <summary>
            /// Код ТН ВЭД (10 знаков)
            /// </summary>
            public string tnVed10;
            /// <summary>
            /// Зафиксирована розничная продажа по чеку от невладельца КИ
            /// </summary>
            public bool markWithdraw;
            /// <summary>
            /// Сертификат
            /// </summary>
            public CertDoc certDoc;
        }
        #endregion

        #region Статус документа
        /// <summary>
        /// Информация о документе
        /// </summary>
        public class DocInfo
        {
            /// <summary>
            /// Номер документа
            /// </summary>
            public string number;
            /// <summary>
            /// Дата документа
            /// </summary>
            public string docDate;
            /// <summary>
            /// Время получения документа
            /// </summary>
            public string receivedAt;
            /// <summary>
            /// Тип документа (оответствует перечислению:  Type)
            /// </summary>
            public string type;
            /// <summary>
            /// Статус обработки документа(Соответствует перечислению: StatusDoc)
            /// </summary>
            public string status;
            /// <summary>
            /// ID документа во внешней системе ЭДО
            /// </summary>
            public string externalId;
            /// <summary>
            /// Наименование отправителя документа
            /// </summary>
            public string senderName;
            /// <summary>
            /// Наименование получателя документа
            /// </summary>
            public string receiverName;
            /// <summary>
            /// Номер счёта-фактуры, УКД
            /// </summary>
            public string invoiceNumber;
            /// <summary>
            /// Дата счёта-фактуры, УКД
            /// </summary>
            public string invoiceDate;
            /// <summary>
            /// Общая сумма в документе
            /// </summary>
            public decimal total;
            /// <summary>
            /// Сумма НДС в документе
            /// </summary>
            public decimal vat;
            /// <summary>
            /// Статус загрузки документа (Соответствует перечислению: StatusDoc)
            /// </summary>
            public string downloadStatus;
            /// <summary>
            /// Описание загрузки документа
            /// </summary>
            public string downloadDesc;
            /// <summary>
            /// Тело документа
            /// </summary>
            public Body body;
            /// <summary>
            /// Содержимое документа
            /// </summary>
            public string content;
            /// <summary>
            /// Признак того, что документ является входящим/исходящим
            /// </summary>
            public bool input;
            /// <summary>
            /// Ссылка на PDF-файл
            /// </summary>
            public string pdfFile;
            /// <summary>
            /// Ошибки. Параметр возвращается при наличии ошибки
            /// </summary>
            public List<string> errors;
            /// <summary>
            /// Список ошибок обработки документа
            /// </summary>
            public List<string> docErrors; //Возможно Ключ-значение!
            //public Dictionary<string, string> docErrors;
            /// <summary>
            /// Отправитель
            /// </summary>
            public Company sender;
            /// <summary>
            /// Получатель
            /// </summary>
            public Company receiver;
        }
        #endregion

        #region Остальное 
        /// <summary>
        /// Сертификат
        /// </summary>
        public class CertDoc
        {
            /// <summary>
            /// Дата сертификата (Формат: yyyy-MMddTHH:mm:ss.SSS’Z)
            /// </summary>
            public string date;
            /// <summary>
            /// Номер сертификата
            /// </summary>
            public string number;
            /// <summary>
            /// Тип сертификата
            /// </summary>
            public string type;
        }
        /// <summary>
        /// Компания (отправитель/получатель)
        /// </summary>
        public class Company
        {
            /// <summary>
            /// Наименование
            /// </summary>
            public string name;
            /// <summary>
            /// Адрес
            /// </summary>
            public string address;
            /// <summary>
            /// ИНН
            /// </summary>
            public string inn;
            /// <summary>
            /// КПП (Код причины постановки на учет)
            /// </summary>
            public string kpp;
        }
        #endregion

        #region Ввод в оборот
  
        public class LP_INTRODUCE_GOODS
        {
            ///<summary>
            /// ИНН участника, осуществившего эмиссию КИ
            /// Обязательно
            ///</summary>
            public string participant_inn;
            ///<summary>
            /// Дата производства товара
            /// Обязательно
            /// Задаётся в формате yyyy-MM-dd. Диапазон допустимых значений: от даты создания документа минус пять лет по дату создания документа
            ///</summary>
            public string production_date;
            ///<summary>
            /// ИНН производителя товара
            /// Обязательно
            ///</summary>
            public string producer_inn;
            ///<summary>
            /// ИНН собственника товара
            /// Обязательно
            ///</summary>
            public string owner_inn;
            ///<summary>
            /// Тип производственного заказа
            /// Обязательно
            ///</summary>
            public string production_type;
            /// <summary>
            /// Перечень товаров
            /// Обязательно
            /// </summary>
            public List<Product> products;
             
        }



        /// <summary>
        /// Класс товара передоваемого в документах
        /// </summary>
        public class Product
        {
            ///<summary>
            /// Дата производства товара из общих сведениях о вводе товаров в оборот
            /// Условно - Обязательно
            /// Задаётся в формате yyyy-MM-dd. Диапазон допустимых значений: от даты создания документа минус пять лет по дату создания документа. Параметр указывается, если его значение отличается от значения параметра "production_date"
            ///</summary>
            public string production_date;
            ///<summary>
            /// Уникальный КИ/КИН
            /// Условно - Обязательно
            /// При агрегации, осуществлённой до ввода в оборот, необходимо указывать КИ агрегатов
            ///</summary>
            public string uit_code;
            ///<summary>
            /// Уникальный идентификатор транспортной упаковки
            /// Условно - Обязательно
            /// Обязательный, если не указан "uit_code"
            ///</summary>
            public string uitu_code; 
            public string tnved_code;

            public string vsd_number;

            #region 2.1.8 Изменено
            /// <summary>
            /// Массив сведений о разрешительной документации
            /// </summary>
            public List<certificate_document_data>? certificate_document_data;
            // public List<certificate_document_data> 
            /// <summary>
            /// Код вида документа обязательной сертификации
            /// Необязательно
            /// Задается преобразованием соответствующего Enum
            /// </summary>
            //public string certificate_document;
            /// <summary>
            /// Номер документа обязательной сертификации
            /// Необязательно
            /// </summary>
            // public string certificate_document_number;
            /// <summary>
            /// Дата документа обязательной сертификации
            /// Необязательно
            /// Задается в формате yyyy-MM-dd.Диапазон даты, начиная с 2000-01-01 по дату создания документа
            /// </summary>
            // public string certificate_document_date;

            #endregion
            // public List<Product>? children;
            /// <summary>
            /// Присвоить уровень вложенности
            /// </summary>
            // public void SetChildrens(List<Product> childrens) => children = childrens;
             
        }

         
        public class certificate_document_data
        {
            public string? certificate_type;   // CONFORMITY_CERTIFICATE
            public string? certificate_number; // RU С-ХХ.АА00.B.00001/21
            public string? certificate_date;   // 2021-07-07
        }



        #region Ввод в оборот. Импорт

        public class LP_FTS_INTRODUCE
        {
            ///<summary>
            /// ИНН  участника оборота товаров
            /// Обязательно
            ///</summary>
            public string trade_participant_inn;

            // trade_participant_kpp    Для Пива и др.


            /// <summary>
            /// Формат: XXXXXXXX/XXXXXX/XXXXXXX(23 цифры (8, 6 и 7),разделённых символом «/»)
            /// </summary>
            public string declaration_number; //Регистрационный номер ДТ


            /// <summary>
            /// Формат: YYYY-MM-DD.
            /// </summary>
            public string declaration_date; // Дата регистрации ДТ
             
            ///<summary>
            /// Дата производства товара
            /// Обязательно
            /// Задаётся в формате yyyy-MM-dd. Диапазон допустимых значений: от даты создания документа минус пять лет по дату создания документа
            ///</summary>
            public string production_date;


            public List<Product_FTS> products_list;
        }


        public class Product_FTS
        {

            public string cis; 
            public string vsd_number; // Если не подлежит - строго отсутствует. С нулями не прокатит 
            public string production_date; 
        }


// После обработки документа к каждому КИ будет указано решение о выпуске, полученное от
//ФТС.Возможные значения:
//• FTS_RESPONSE_OK — положительное решение, товар введён в оборот;
//• FTS_RESPONSE_NOT_OK — отрицательное решение, товар не введён в оборот.


        #endregion


        #endregion

        #region Ответы
        public static class ResponseOk
        {
            /// <summary>
            /// Успешный ответ
            /// </summary>
            public class DocumentId
            {
                /// <summary>
                /// Идентификатор документа
                /// </summary>
                public string documentId;
            }
        }
        /// <summary>
        /// Класс ответов с ошибкой
        /// </summary>
        public static class ResponseError
        {
            /// <summary>
            /// Ответ с ошибкой
            /// </summary>
            public class Error
            {
                /// <summary>
                /// Сообщение об ошибке
                /// </summary>
                public string error_message;
            }
            /// <summary>
            /// Ответ с ошибкой авторизации
            /// </summary>
            public class UnauthorizedException
            {
                /// <summary>
                /// Ошибке
                /// </summary>
                public string error;
                /// <summary>
                /// Сообщение об ошибке
                /// </summary>
                public string error_description;
            }
        }
        #endregion

        #region Перечисления

        /// <summary>
        /// Формат документа
        /// </summary>
        public enum DocumentFormat
        {
            /// <summary>
            /// Формат Json
            /// </summary>
            MANUAL,
            /// <summary>
            /// Не реализовано
            /// </summary>
            XML,
            /// <summary>
            /// Не реализовано
            /// </summary>
            CSV
        }
        /// <summary>
        /// Тип документа
        /// </summary>
        public enum DocumentType
        {
            /// <summary>
            /// Агрегация
            /// </summary>
            AGGREGATION_DOCUMENT,
            /// <summary>
            /// Агрегация
            /// </summary>
            AGGREGATION_DOCUMENT_CSV,
            /// <summary>
            /// Агрегация
            /// </summary>
            AGGREGATION_DOCUMENT_XML,
            /// <summary>
            /// Формирование наборов 
            /// </summary>
            SETS_AGGREGATION,
            /// <summary>
            /// Формирование наборов 
            /// </summary>
            SETS_AGGREGATION_CSV,
            /// <summary>
            /// Формирование наборов 
            /// </summary>
            SETS_AGGREGATION_XML,
            /// <summary>
            /// Расформирование агрегата 
            /// </summary>
            DISAGGREGATION_DOCUMENT,
            /// <summary>
            /// Расформирование агрегата 
            /// </summary>
            DISAGGREGATION_DOCUMENT_CSV,
            /// <summary>
            /// Расформирование агрегата 
            /// </summary>
            DISAGGREGATION_DOCUMENT_XML,
            /// <summary>
            /// Трансформация агрегата 
            /// </summary>
            REAGGREGATION_DOCUMENT,
            /// <summary>
            /// Трансформация агрегата 
            /// </summary>
            REAGGREGATION_DOCUMENT_XML,
            /// <summary>
            /// Трансформация агрегата 
            /// </summary>
            REAGGREGATION_DOCUMENT_CSV,
            /// <summary>
            /// Ввод в оборот. Производство РФ
            /// </summary>
            LP_INTRODUCE_GOODS,
            /// <summary>
            /// Ввод в оборот. Производство РФ
            /// </summary>
            LP_INTRODUCE_GOODS_CSV,
            /// <summary>
            /// Ввод в оборот. Производство РФ
            /// </summary>
            LP_INTRODUCE_GOODS_XML,
            /// <summary>
            /// Отгрузка
            /// </summary>
            LP_SHIP_GOODS,
            /// <summary>
            /// Отгрузка
            /// </summary>
            LP_SHIP_GOODS_CSV,
            /// <summary>
            /// Отгрузка
            /// </summary>
            LP_SHIP_GOODS_XML,
            /// <summary>
            /// Отгрузка с выводом из оборота
            /// </summary>
            LP_SHIP_RECEIPT,
            /// <summary>
            /// Отгрузка с выводом из оборота
            /// </summary>
            LP_SHIP_RECEIPT_CSV,
            /// <summary>
            /// Отгрузка с выводом из оборота
            /// </summary>
            LP_SHIP_RECEIPT_XML,
            /// <summary>
            /// Отгрузка при трансграничной торговле
            /// </summary>
            LP_SHIP_GOODS_CROSSBORDER,
            /// <summary>
            /// Приемка
            /// </summary>
            LP_ACCEPT_GOODS,
            /// <summary>
            /// Приемка
            /// </summary>
            LP_ACCEPT_GOODS_XML,
            /// <summary>
            /// Перемаркировка
            /// </summary>
            LK_REMARK,
            /// <summary>
            /// Перемаркировка
            /// </summary>
            LK_REMARK_CSV,
            /// <summary>
            /// Перемаркировка
            /// </summary>
            LK_REMARK_XML,
            /// <summary>
            /// Ввод в оборот. Импорт
            /// </summary>
            LP_GOODS_IMPORT,
            /// <summary>
            /// Ввод в оборот. Импорт
            /// </summary>
            LP_GOODS_IMPORT_CSV,
            /// <summary>
            /// Ввод в оборот. Импорт
            /// </summary>
            LP_GOODS_IMPORT_XML,
            /// <summary>
            /// Отмена отгрузки
            /// </summary>
            LP_CANCEL_SHIPMENT,
            /// <summary>
            /// Отмена отгрузки при трансграничной торговле
            /// </summary>
            LP_CANCEL_SHIPMENT_CROSSBORDER,
            /// <summary>
            /// Списание не нанесённых КИ
            /// </summary>
            LK_KM_CANCELLATION,
            /// <summary>
            /// Списание не нанесённых КИ
            /// </summary>
            LK_KM_CANCELLATION_XML,
            /// <summary>
            /// Списание не нанесённых КИ
            /// </summary>
            LK_KM_CANCELLATION_CSV,
            /// <summary>
            /// Списание нанесённых КИ
            /// </summary>
            LK_APPLIED_KM_CANCELLATION,
            /// <summary>
            /// Списание нанесённых КИ
            /// </summary>
            LK_APPLIED_KM_CANCELLATION_XML,
            /// <summary>
            /// Списание нанесённых КИ
            /// </summary>
            LK_APPLIED_KM_CANCELLATION_CSV,
            /// <summary>
            /// Ввод в оборот товара. Контрактное производство РФ
            /// </summary>
            LK_CONTRACT_COMMISSIONING,
            /// <summary>
            /// Ввод в оборот товара. Контрактное производство РФ
            /// </summary>
            LK_CONTRACT_COMMISSIONING_CSV,
            /// <summary>
            /// Ввод в оборот товара. Контрактное производство РФ
            /// </summary>
            LK_CONTRACT_COMMISSIONING_XML,
            /// <summary>
            /// Ввод в оборот товара. Полученных от физических лиц
            /// </summary>
            LK_INDI_COMMISSIONING,
            /// <summary>
            /// Ввод в оборот товара. Полученных от физических лиц
            /// </summary>
            LK_INDI_COMMISSIONING_CSV,
            /// <summary>
            /// Ввод в оборот товара. Полученных от физических лиц
            /// </summary>
            LK_INDI_COMMISSIONING_XML,
            /// <summary>
            /// Возврат в оборот
            /// </summary>
            LP_RETURN,
            /// <summary>
            /// Возврат в оборот
            /// </summary>
            LP_RETURN_CSV,
            /// <summary>
            /// Возврат в оборот
            /// </summary>
            LP_RETURN_XML,
            /// <summary>
            /// Описание остатков товара
            /// </summary>
            OST_DESCRIPTION,
            /// <summary>
            /// Описание остатков товара
            /// </summary>
            OST_DESCRIPTION_CSV,
            /// <summary>
            /// Описание остатков товара
            /// </summary>
            OST_DESCRIPTION_XML,
            /// <summary>
            /// Ввод в оборот. Маркировка остатков
            /// </summary>
            LP_INTRODUCE_OST,
            /// <summary>
            /// Ввод в оборот. Маркировка остатков
            /// </summary>
            LP_INTRODUCE_OST_CSV,
            /// <summary>
            /// Ввод в оборот. Маркировка остатков
            /// </summary>
            LP_INTRODUCE_OST_XML,
            /// <summary>
            /// Ввод в оборот. Трансграничная торговля
            /// </summary>
            CROSSBORDER,
            /// <summary>
            /// Ввод в оборот. Трансграничная торговля
            /// </summary>
            CROSSBORDER_CSV,
            /// <summary>
            /// Ввод в оборот. Трансграничная торговля
            /// </summary>
            CROSSBORDER_XML,
            /// <summary>
            /// Вывод из оборота
            /// </summary>
            LK_RECEIPT,
            /// <summary>
            /// Вывод из оборота
            /// </summary>
            LK_RECEIPT_CSV,
            /// <summary>
            /// Вывод из оборота
            /// </summary>
            LK_RECEIPT_XML,
            /// <summary>
            /// Ввод в оборот. На территории стран ЕАЭС (контрактное производство)
            /// </summary>
            LP_INTRODUCE_GOODS_CROSSBORDER_CSD_JSON,
            /// <summary>
            /// Ввод в оборот. На территории стран ЕАЭС (контрактное производство)
            /// </summary>
            LP_INTRODUCE_GOODS_CROSSBORDER_CSD_XML,
            /// <summary>
            /// Ввод в оборот. На территории стран ЕАЭС (контрактное производство)
            /// </summary>
            LP_INTRODUCE_GOODS_CROSSBORDER_CSD_CSV,
            /// <summary>
            /// Ввод в оборот. Импорт с ФТС
            /// </summary>
            LP_FTS_INTRODUCE_JSON,
            /// <summary>
            /// Ввод в оборот. Импорт с ФТС
            /// </summary>
            LP_FTS_INTRODUCE_XML,
            /// <summary>
            /// Ввод в оборот. Импорт с ФТС
            /// </summary>
            LP_FTS_INTRODUCE_CSV,
            /// <summary>
            /// Декларация на товары
            /// </summary>
            LP_FTS_INTRODUCE_RESPONSE,
            /// <summary>
            /// Формирование АТК
            /// </summary>
            ATK_AGGREGATION,
            /// <summary>
            /// Формирование АТК
            /// </summary>
            ATK_AGGREGATION_CSV,
            /// <summary>
            /// Формирование АТК
            /// </summary>
            ATK_AGGREGATION_XML,
            /// <summary>
            /// Трансформация АТК
            /// </summary>
            ATK_TRANSFORMATION,
            /// <summary>
            /// Трансформация АТК
            /// </summary>
            ATK_TRANSFORMATION_CSV,
            /// <summary>
            /// Трансформация АТК
            /// </summary>
            ATK_TRANSFORMATION_XML,
            /// <summary>
            /// Расформирование АТК 
            /// </summary>
            ATK_DISAGGREGATION,
            /// <summary>
            /// Расформирование АТК 
            /// </summary>
            ATK_DISAGGREGATION_CSV,
            /// <summary>
            /// Расформирование АТК 
            /// </summary>
            ATK_DISAGGREGATION_XML,
            /// <summary>
            /// Чек 
            /// Формируется оператором фискальных данных
            /// </summary>
            RECEIPT,
            /// <summary>
            /// Чек возврата 
            /// Формируется оператором фискальных данных
            /// </summary>
            RECEIPT_RETURN
        }
        /// <summary>
        /// Код вида документа обязательной сертификации
        /// </summary>
        public enum CertificateDocument
        {
            /// <summary>
            /// Сертификат соответствия
            /// </summary>
            CONFORMITY_CERTIFICATE,
            /// <summary>
            /// Декларация соответствия
            /// </summary>
            CONFORMITY_DECLARATION
        }
        /// <summary>
        /// Перечисление статуса КМ в ГИС МП
        /// </summary>
        public enum StatusCis
        {
            /// <summary>
            /// Эмитирован. Выпущен
            /// </summary>
            EMITTED,
            /// <summary>
            /// Эмитирован. Получен
            /// </summary>
            APPLIED,
            /// <summary>
            /// В обороте
            /// </summary>
            INTRODUCED,
            /// <summary>
            /// КИ списан
            /// </summary>
            WRITTEN_OFF,
            /// <summary>
            /// Выбыл
            /// </summary>
            RETIRED,
            /// <summary>
            /// Расформирован (только для упаковок)
            /// </summary>
            DISAGGREGATION
        }
        /// <summary>
        /// Перечисление статуса обработки документа в ГИС МП
        /// </summary>
        public enum StatusDoc
        {
            /// <summary>
            /// Проверяется
            /// </summary>
            IN_PROGRESS,
            /// <summary>
            /// Обработан
            /// </summary>
            CHECKED_OK,
            /// <summary>
            /// Обработан с ошибками
            /// </summary>
            CHECKED_NOT_OK,
            /// <summary>
            /// Техническая ошибка
            /// </summary>
            PROCESSING_ERROR,
            /// <summary>
            /// Принят (Только для документа "Отгрузка")
            /// </summary>
            ACCEPTED,
            /// <summary>
            /// Аннулирован (Только для документа "Отгрузка" и документов ЭДО)
            /// </summary>
            CANCELLED,
            /// <summary>
            /// Ожидает приемку (Только для документа "Отгрузка". Устанавливается при успешной обработке документа "Отгрузка")
            /// </summary>
            WAIT_ACCEPTANCE,
            /// <summary>
            /// Обработан с ошибками (Только для документа "Отгрузка" и документов ЭДО)
            /// </summary>
            PARSE_ERROR,
            /// <summary>
            ///Ожидает регистрации участника в ГИС МТ (Только для документа "Отгрузка". Устанавливается при успешной обработке документа "Отгрузка товара" в сторону незарегистрированного участника)
            /// </summary>
            WAIT_PARTICIPANT_REGISTRATION,
            /// <summary>
            /// Ожидает продолжения обработки документа
            /// </summary>
            WAIT_FOR_CONTINUATION
        }
        /// <summary>
        /// Перечисление типа упаковки
        /// </summary>
        public enum PackType
        {
            /// <summary>
            /// Единица товара
            /// </summary>
            UNIT,
            /// <summary>
            /// Групповая упаковка
            /// </summary>
            GROUP,
            /// <summary>
            /// Упаковка 1-го уровня
            /// </summary>
            LEVEL1,
            /// <summary>
            /// Упаковка 2-го уровня
            /// </summary>
            LEVEL2,
            /// <summary>
            /// Упаковка 3-го уровня
            /// </summary>
            LEVEL3,
            /// <summary>
            /// Упаковка 4-го уровня
            /// </summary>
            LEVEL4,
            /// <summary>
            /// Упаковка 5-го уровня
            /// </summary>
            LEVEL5,
            /// <summary>
            /// Комплект
            /// </summary>
            BUNDLE,
            /// <summary>
            /// Агрегированный таможенный код
            /// </summary>
            АТК,
            /// <summary>
            /// Набор
            /// </summary>
            SET
        }
        /// <summary>
        /// Перечисление расширенного статуса КМ в ГИС МП
        /// </summary>
        public enum StatusEX
        {
            /// <summary>
            /// Эмитирован. Выпущен
            /// </summary>
            EMITTED,
            /// <summary>
            /// Эмитирован. Получен
            /// </summary>
            APPLIED,
            /// <summary>
            /// В обороте
            /// </summary>
            INTRODUCED,
            /// <summary>
            /// КИ списан
            /// </summary>
            WRITTEN_OFF,
            /// <summary>
            /// Выбыл
            /// </summary>
            RETIRED,
            /// <summary>
            /// Выбыл
            /// </summary>
            WITHDRAWN,
            /// <summary>
            /// Возвращён в оборот
            /// </summary>
            INTRODUCED_RETURNED,
            /// <summary>
            /// Расформирован (только для упаковок)
            /// </summary>
            DISAGGREGATION,
            /// <summary>
            /// Расформирован
            /// </summary>
            DISAGGREGATED,
            /// <summary>
            /// Значение отсутствует
            /// </summary>
            EMPTY,
            /// <summary>
            /// Зарезервировано. Не использовать
            /// </summary>
            RESERVED_NOT_USED,
            /// <summary>
            /// ИДИОТЫ......
            /// </summary>
            //INTRODUCED_RETURNED,
            /// <summary>
            /// Ожидает подтверждения приёмки 
            /// </summary>
            WAIT_SHIPMENT,
            /// <summary>
            /// Используется для документов экспорта
            /// </summary>
            EXPORTED,
            /// <summary>
            /// Выведен из оборота по договору рассрочки
            /// </summary>
            LOAN_RETIRED,
            /// <summary>
            /// Выведен из оборота при перемаркировке
            /// </summary>
            REMARK_RETIRED,
            /// <summary>
            /// Ожидает передачу собственнику (контрактное производство)
            /// </summary>
            WAIT_TRANSFER_TO_OWNER,
            /// <summary>
            /// Товар ожидает перемаркировку или КИ списан после  нанесения на товар
            /// </summary>
            WAIT_REMARK,
            /// <summary>
            /// Списание
            /// </summary>
            RETIRED_CANCELLATION,
            /// <summary>
            /// Безвозмездная передача, применяется в документе "Отгрузка"
            /// </summary>
            RETIRED_DONATION,
            /// <summary>
            /// Приобретение государственным предприятием, применяется в документе "Отгрузка"
            /// </summary>
            RETIRED_STATE_ENTERPRISE,
            /// <summary>
            /// Использование для собственных нужд покупателем, применяется в документе "Отгрузка"
            /// </summary>
            RETIRED_NO_RETAIL_USE,
            /// <summary>
            /// Экспорт за пределы стран ЕАЭС, применяется в документе Вывод из оборота
            /// </summary>
            RETIRED_BEYOND_EEC_EXPORT,
            /// <summary>
            /// Продажа по образцам, дистанционный способ продажи, применяется в документе "Вывод из оборота"
            /// </summary>
            RETIRED_REMOTE_SALE,
            /// <summary>
            /// Экспорт в страны ЕАЭС, применяется в документе "Вывод из оборота"
            /// </summary>
            RETIRED_EEC_EXPORT,
            /// <summary>
            /// Возврат физическому лицу, применяется в документе "Вывод из оборота"
            /// </summary>
            RETIRED_RETURN,
            /// <summary>
            /// Утрата или повреждение, применяется в документе "Вывод из оборота"
            /// </summary>
            RETIRED_DAMAGE_LOSS,
            /// <summary>
            /// Уничтожение, применяется в документе "Вывод из оборота"
            /// </summary>
            RETIRED_DESTRUCTION,
            /// <summary>
            /// Конфискация, применяется в документе "Вывод из оборота"
            /// </summary>
            RETIRED_CONFISCATION,
            /// <summary>
            /// Ликвидация предприятия, применяется в документе "Вывод из оборота"
            /// </summary>
            RETIRED_LIQUIDATION,
            /// <summary>
            /// Использование для собственных нужд
            /// </summary>
            RETIRED_ENTERPRISE_USE,
            /// <summary>
            /// Положительное решение ФТС
            /// </summary>
            FTS_RESPONSE_OK,
            /// <summary>
            /// Отрицательное решение ФТС 
            /// </summary>
            FTS_RESPOND_NOT_OK,
            /// <summary>
            /// Ожидает подтверждение ФТС 
            /// </summary>
            FTS_RESPOND_WAITING,
            /// <summary>
            /// На контроле ФТС 
            /// </summary>
            FTS_CONTROL,
            /// <summary>
            /// Находится в Серой зоне
            /// </summary>
            IN_GRAY_ZONE,
            /// <summary>
            /// Запрос статуса ВСД отправлен во ФГИС “ВетИС”
            /// </summary>
            VSD_STATUS_REQUEST,
            /// <summary>
            /// Проверка статуса ВСД во ФГИС “ВетИС” пройдена с ошибкой
            /// </summary>
            VSD_RESPONSE_NOT_OK,
            /// <summary>
            /// Проверка статуса ВСД во ФГИС “ВетИС” успешно пройдена
            /// </summary>
            VSD_RESPONSE_OK
        }
        /// <summary>
        /// Тип товарооборота
        /// </summary>
        public enum TurnoverType
        {
            /// <summary>
            /// Продажа
            /// </summary>
            SELLING,
            /// <summary>
            /// Комиссия
            /// </summary>
            COMMISSION,
            /// <summary>
            /// Aгент
            /// </summary>
            AGENT
        }
        #endregion

        #region Объекты возвращаемые из методов обращения к API
        /// <summary>
        /// Возврат из метода проверки статусов в ГИС МП
        /// </summary>
        public class RespCodes
        {
            #region Свойства
          
            /// <summary>
            /// Данные ответа, при успешном обращении к сервису ГИС МП
            /// </summary>
            public List<CisesInfo> СisesInfo { get; set; }
            #endregion

            #region Конструкторы
            /// <summary>
            /// Конструктор при ошибки запроса к API 
            /// </summary>
            /// <param name="result"></param>
            public RespCodes(   )
            { 
                СisesInfo = new List<CisesInfo>();
            }
            /// <summary>
            /// Конструктор при успешном обращении к API 
            /// </summary>
            /// <param name="result"></param>
            public RespCodes(  List<CisesInfo> cisesInfo)
            {
               
                СisesInfo = cisesInfo;
            }
            #endregion
        }
        #endregion
    }
}
