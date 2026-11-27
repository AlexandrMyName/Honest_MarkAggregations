using rabbit_lib.HonestsignDTOs.dtos.suzDatas;
using System.Diagnostics.CodeAnalysis;  


namespace rabbit_lib.HonestsignDTOs.dtos
{

    public class SendingPartyToCirculationRequest
    {

        [NotNull]
        public string PartyId { get; set; }

        /// <summary>
        /// Флаг - автоматический ввод в оборот
        /// </summary>
        public bool IsAutomaticSendingReportsIntoTunover { get; set; }
         
        /// <summary>
        /// Флаг - Импортное производство
        /// </summary>
        public bool IsImportProductionUsed { get; set; }

        [NotNull]
        rabbit_lib.HonestsignDTOs.dtos.suzDatas.DataMatrix.UtilisationReportDto_Conserve UtilisationReportDto { get; set; }
    }
}