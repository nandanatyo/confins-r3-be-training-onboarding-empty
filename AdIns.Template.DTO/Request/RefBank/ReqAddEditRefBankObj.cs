using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefBank
{
    public class ReqAddEditRefBankObj : BaseRequestObj
    {
        [Required(ErrorMessage = "RefBank Id cannot be empty")]
        public long RefBankId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Bank Name cannot be more than 50")]
        [Required(AllowEmptyStrings = false, ErrorMessage ="Name Cannot be empty")]
        public string BankName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Bank Branch cannot be more than 50")]
        [Required(AllowEmptyStrings = false,ErrorMessage ="Bank Branch cannot be empty")]
        public string BankBranch { get; set; }
    }
}
