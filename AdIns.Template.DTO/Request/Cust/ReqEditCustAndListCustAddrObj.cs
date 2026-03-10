using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustAddr;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqEditCustAndListCustAddrObj : BaseResponseObj
    {
        public long CustId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "CustFullName Cannot be empty!")]
        public string CustFullName { get; set; }
        public DateTime Dob { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "IdNo Cannot be empty!")]
        public string IdNo { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Gender Cannot be empty!")]
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank Name Cannot be empty!")]
        public string BankName { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank Account No Cannot be empty!")]
        public string BankAccountNo { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank Branch Cannot be empty!")]
        public string BankBranch { get; set; }
        public long RefIdentityTypeId { get; set; }
        public ReqListCustAddrObj ListCustAddrs { get; set; }
    }
}
