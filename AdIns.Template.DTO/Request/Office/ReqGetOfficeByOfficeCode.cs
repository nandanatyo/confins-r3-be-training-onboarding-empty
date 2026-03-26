using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqGetOfficeByOfficeCode: BaseRequestObj
    {
        public string code {  get; set; }
    }
}
