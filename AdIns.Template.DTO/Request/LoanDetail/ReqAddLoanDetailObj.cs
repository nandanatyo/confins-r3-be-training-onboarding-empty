using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.LoanDetail
{
    public class ReqAddLoanDetailObj: BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "ID cannot be empty")]
        public long LoanHeaderId { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "ID cannot be empty")]
        public long BookId { get; set; }

    }
}
