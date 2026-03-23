using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Reference
{
    public class ResTaxSchemeObj : BaseResponseObj
    {
        public long RefTaxSchemeId { get; set; }
        public string ItemKey { get; set; }
        public string ItemDesc { get; set; }
        public string ContractStatus { get; set; }
    }
}
