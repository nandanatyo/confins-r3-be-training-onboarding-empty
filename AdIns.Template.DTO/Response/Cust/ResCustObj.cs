using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResCustObj
    {
        public long CustId { get; set; }
        public string CustFullName { get; set; }
        public DateTime Dob { get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string BankAccountNo { get; set; }
        public long RefIdendityTypeId { get; set; }
        public string IdNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
    }
}
