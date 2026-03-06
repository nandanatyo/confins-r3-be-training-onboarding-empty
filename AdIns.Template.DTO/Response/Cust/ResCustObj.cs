using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.CustAddr;
using AdIns.Template.DTO.Response.CustAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResCustObj : BaseResponseObj
    {
        public long CustId { get; set; }
        public string CustFullName { get; set; }
        public DateTime Dob { get; set; }
        public long RefIdentityTypeName { get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string BankAccountNo { get; set; }
        public string IdNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        //public string Address { get; set; }
        public ResListCustAddrObj ListCustAddrs { get; set; }
    }
}
