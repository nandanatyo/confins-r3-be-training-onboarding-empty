using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.EmpTaxScheme
{
    public class ResEmpTaxSchemeObj : BaseResponseObj
    {
        public long EmpTaxSchemeId { get; set; }
        public long EmployeeId { get; set; }
        public string EmpItemKey { get; set; }
        public long RefTaxSchemeId { get; set; }
    }
}
