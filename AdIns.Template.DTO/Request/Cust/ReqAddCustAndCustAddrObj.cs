using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddCustAndCustAddrObj : BaseRequestObj
    {
        public string CustFullName { get; set; }
        public DateTime Dob { get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string BankAccountNo { get; set; }
        public string IdNo { get; set; }
        public string Gender { get; set; }
        public string IsMarried { get; set; }
        public long RefIdentityTypeId { get; set; }
        public List<ReqAddCustAddrObj> listCustAddr { get; set; }

    }
}
