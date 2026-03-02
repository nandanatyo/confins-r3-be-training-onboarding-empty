using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustAddr;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddCustAndListCustAddrObj : BaseRequestObj
    {
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string BankAccountNo { get; set; }
        public string IdNo { get; set; }
        public string Gender { get; set; }
        public bool Is_Married { get; set; }
        public long RefIdentityTypeId { get; set; }
        public ReqListClassAddrObj ListCustAddr {  get; set; }
    }
}
