using System.Collections.Generic;

namespace AdIns.Prototype.DTO.CustomObj.Journal
{
    public class JrDisbursementObj
    {
        public string OfficeFrom { get; set; }
        public string OfficeTo { get; set; }
        public string Destination { get; set; }
        public string TrxNo { get; set; }
        public decimal TrxAmt { get; set; }
        public string CurrCode { get; set; }
        public string OfficeBankAccCode { get; set; }

        public List<PaymentDetailDto> PayD { get; set; }

    }

    public class PaymentDetailDto
    {
        public string Descr { get; set; }
        public string ProductCode { get; set; }
        public string ApCode { get; set; }
        public string ApNo { get; set; }
        public decimal OutAmt { get; set; }
    }
}
