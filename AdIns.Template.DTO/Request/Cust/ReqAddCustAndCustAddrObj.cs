using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddCustAndCustAddrObj : BaseRequestObj
    {
        [StringLength(100, ErrorMessage = "Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string CustFullName { get; set; }
        public DateTime Dob { get; set; }
        public long RefIdentityTypeId { get; set; }

        [StringLength(50, ErrorMessage = "Bank Name cannot be more than 50 characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank Name cannot be empty")]
        public string BankName { get; set; }

        [StringLength(50, ErrorMessage = "Bank branch cannot be more than 50 characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank branch cannot be empty")]
        public string BankBranch { get; set; }

        [StringLength(10, ErrorMessage = "Bank Account No cannot be more than {10 characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank Account No cannot be empty")]
        public string BankAccountNo { get; set; }

        [StringLength(20, ErrorMessage = "ID NO cannot be more than 20 characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ID NO cannot be empty")]
        public string IdNo { get; set; }

        [StringLength(1)]
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public List<ReqAddCustAddrObj> ListCustAddrObj { get; set; }
    }
}
