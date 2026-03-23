using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Reference;

namespace AdIns.Template.DTO.Response.TaxScheme
{
    public class ResListTaxSchemeObj : BaseResponseObj
    {
        public List<ResTaxSchemeObj> ListTaxScheme { get; set; }
    }
}
