using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Employee
{
    public class AddEmployeeToOfficeObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee Code cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Code cannot be empty")]
        public string EmployeeCode { get; set; }
    }
}
