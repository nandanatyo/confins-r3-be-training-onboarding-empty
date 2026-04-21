using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class EmpTaxSchemeObj
    {
        public long EmpTaxSchemeId { get; set; }
        public long EmployeeId { get; set; }
        public string EmpItemKey { get; set; }
        public long RefTaxSchemeId { get; set; }
    }
}
