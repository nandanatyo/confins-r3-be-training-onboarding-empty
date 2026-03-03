using System;
using AdIns.Template.DTO.Request.CustAddress;

namespace AdIns.Template.DTO.Request.Customer
{
	public class ReqCustAndListCustAddrObj
	{
		public string CustFullName { get; set; }
		public DateTime Dob { get; set; }
		public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string BankAccountNo { get; set; }
        public string IdNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public long RefIdentityTypeId { get; set; }

        public ReqListCustAddrObj ListCustAddrObj { get; set; }
    }
}

