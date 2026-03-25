using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.EmpTaxScheme
{
    public class ResListEmpTaxSchemeObj : BaseResponseObj
    {
        public List<ResEmpTaxSchemeObj> ListEmpTaxScheme { get; set; }
    }
}
