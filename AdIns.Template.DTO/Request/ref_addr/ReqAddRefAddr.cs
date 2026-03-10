using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.ref_addr
{
    public class ReqAddRefAddr
    {
        public long RefAddrId { get; set; }
        public string RefAddrCode { get; set; }
        public string Address { get; set; }
    }
}
