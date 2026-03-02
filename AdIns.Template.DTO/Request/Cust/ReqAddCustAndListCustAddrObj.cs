using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddCustAndListCustAddrObj : BaseRequestObj
    {
        public string CustFullName { set; get; }
        public DateTime Dob { set; get; }
        public string BankName { set; get; }
        public string BankBranch { set; get; }
        public string BankAccountNo { set; get; }
        public string IdNo { set; get; }
        public string Gender { set; get; }
        public bool IsMarried { set; get; }
        public long RefIdentityTypeId { set; get; }

        public ReqListCustAddrObj ListCustAddrs { set; get; }
    }
}
