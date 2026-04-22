using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefTaxScheme
{
    public class ResRefTaxSchemeObj : BaseResponseObj
    {
        public long RefTaxSchemeId { get; set; }
        public string ContractStatus { get; set; }
        public string ItemDesc { get; set; }
        public string ItemKey { get; set; }
    }
}
