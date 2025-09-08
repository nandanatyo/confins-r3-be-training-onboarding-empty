using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.CustomObj;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddCustAndListCustAddrObj : BaseRequestObj
    {
        public string CustFullName { get; set; }
        public DateTime Dob { get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string BankAccountNo { get; set; }
        public string IdNo { get; set; }
        public string Gender { get; set; }
        public Boolean IsMarried { get; set; }
        public long RefIdentityTypeId { get; set; }
        public ReqListCustAddrObj ListCustAddrs { get; set; }
    }
}
