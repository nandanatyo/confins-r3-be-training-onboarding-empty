using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefBank
{
    public class ResListRefBankObj : BaseResponseObj
    {
        public List<ResRefBankObj> ListRefBank {  get; set; }
    }
}
