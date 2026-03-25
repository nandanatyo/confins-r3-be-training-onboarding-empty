using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqAddEditEmployeeInOfficeObj : BaseRequestObj
    {
        [Required]
        public string EmployeeCode { get; set; }
    }
}
