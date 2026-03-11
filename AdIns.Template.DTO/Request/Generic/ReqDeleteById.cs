using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Generic
{
    public class ReqDeleteByIdObj : BaseRequestObj
    {
        public string Id { get; set; }
    }
}
