using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Reseller
{
    public class ReqAddResellerObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false)]
        public string IdNo { get; set; }
        [AllowNull]
        public List<ReqDocumentObj> listValue { get; set; }

    }
}
