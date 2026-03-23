using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.request.employee
{
    public class ReqResignEmployeeObj : BaseRequestObj
    {
        [Required]
        public long EmployeeId { get; set; }
    }
}
