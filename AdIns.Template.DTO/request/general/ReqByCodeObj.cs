using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.request.general
{
    public class ReqByCodeObj : BaseRequestObj
    {
        public string code { get; set; }
    }
}