using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefTaxScheme
{
    public class ResListContractStatusObj: BaseResponseObj
    {
        public List<ResContractStatusObj> ListContractStatus { get; set; }
    }
}
