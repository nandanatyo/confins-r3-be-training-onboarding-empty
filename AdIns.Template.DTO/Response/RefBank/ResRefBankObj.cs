using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefBank
{
    public class ResRefBankObj : BaseResponseObj
    {
        public long RefBankId { get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }
    }
}
