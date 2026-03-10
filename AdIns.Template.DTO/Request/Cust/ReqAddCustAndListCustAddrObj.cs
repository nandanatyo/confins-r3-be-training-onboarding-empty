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
    public class ReqAddCustAndListCustAddrObj : BaseRequestObj
    {
        public long CustId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string CustFullName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Dob cannot be empty")]
        public DateTime Dob { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Bank Namae cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank Name cannot be empty")]
        public string BankName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Bank Branch cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank Branch cannot be empty")]
        public string BankBranch { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Bank Account No cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Bank Account No cannot be empty")]
        public string BankAccountNo { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id No cannot be empty")]
        public string IdNo { get; set; }

        [DataType(DataType.Text)]
        [StringLength(1, ErrorMessage = "Gender cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Gender cannot be empty")]
        public string Gender { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Is Married status cannot be empty")]
        public bool IsMarried { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Ref Identity Type Id cannot be empty")]
        public long RefIdentityTypeId { get; set; }

        public ReqListCustAddrObj ListCustAddrs { get; set; }
    }
}
