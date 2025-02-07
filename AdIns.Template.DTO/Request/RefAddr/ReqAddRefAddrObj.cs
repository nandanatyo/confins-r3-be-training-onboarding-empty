using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefAddr
{
    public class ReqAddRefAddrObj : BaseRequestObj
    {
        public string RefAddrCode { get; set; }
        public string RefAddrName { get; set; }
    }
}
