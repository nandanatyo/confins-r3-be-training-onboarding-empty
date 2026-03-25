using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.General
{
    public class ReqByListOfCodesObj : BaseRequestObj
    {
        public List<string> Codes { get; set; }
    }
}
