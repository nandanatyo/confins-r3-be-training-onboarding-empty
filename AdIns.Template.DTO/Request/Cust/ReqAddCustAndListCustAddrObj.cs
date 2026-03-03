using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustAddr;
using DocumentFormat.OpenXml.Office2013.Word;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.cust
{
    public class ReqAddCustAndListCustAddrObj : BaseRequestObj
    {
        public string CustFullName { get; set; }
        public DateTime Dob {  get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string BankAccountNo { get; set; }
        public string IdNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public long RefIdentityTypeId { get;set; }
        public ReqListCustAddrObj ListCustAddrs { get; set; }

    }
}
