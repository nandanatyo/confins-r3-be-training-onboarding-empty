using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqDeleteLoanObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Loan Number cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Loan Number cannot be empty")]
        public string LoanNo { get; set; }
    }
}
