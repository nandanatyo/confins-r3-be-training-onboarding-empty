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
        public long RefBankId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string BankName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Branch cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Branch cannot be empty")]
        public string BankBranch { get; set; }
    }
}
