using AdIns.DataModel.Base;

namespace AdIns.Prototype.DTO.Response.Journal
{
    public class ResAgrmntInfoForJournalObj : BaseResponseObj
    {
        public string AgrmntNo { get; set; }
        public string ProdOfferingCode { get; set; }
        public string OfficeCode { get; set; }
        public string CoaSchemeCode { get; set; }
        public string ProdCode { get; set; }
        public string CustName { get; set; }
    }
}
