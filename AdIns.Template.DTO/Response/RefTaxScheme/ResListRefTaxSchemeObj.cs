using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefTaxScheme
{
    public class ResListRefTaxSchemeObj : BaseResponseObj
    {
        public List<RefTaxSchemeObj> ListRefTaxScheme { get; set; }
    }
}
