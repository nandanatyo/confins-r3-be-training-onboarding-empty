using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reseller
{
    public class ReqDocumentObj : BaseRequestObj
    {
        [AllowNull]
        public bool IsKtp { get; set; }
        [AllowNull]
        public bool IsKk { get; set; }
        [AllowNull]
        public bool IsSim { get; set; }
    }
}
