using AdIns.DataModel.Base;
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
        public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string BankAccountNo { get; set; }
        public string Id_No { get; set; }
        public string Gender { get; set; }
        public string IsMarried { get; set; }
        public long RefIdentityType { get; set; }
    }
}
