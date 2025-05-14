using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reseller
{
    public class ReqDocumentObj : BaseRequestObj
    {
        public long RefDocumentId { get; set; }
        public string DocumentName { get; set; }
    }
}
