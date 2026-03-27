using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqGetOfficeByCodeObj : BaseRequestObj
    {
        public string OfficeCode { get; set; }
    }
}