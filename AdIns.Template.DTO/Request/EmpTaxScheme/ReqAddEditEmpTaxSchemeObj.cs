using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmpTaxScheme
{
    public class ReqAddEditEmpTaxSchemeObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee ID cannot be empty")]
        public long EmployeeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Ref Tax Scheme ID cannot be empty")]
        public long RefTaxSchemeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Emp Item Key cannot be empty")]
        public string EmpItemKey { get; set; }
    }
}
