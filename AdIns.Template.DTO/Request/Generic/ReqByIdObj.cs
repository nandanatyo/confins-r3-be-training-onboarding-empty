using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Generic
{
    public class ReqByIdObj : BaseRequestObj
    {
        public long Id { get; set; }
    }
}
