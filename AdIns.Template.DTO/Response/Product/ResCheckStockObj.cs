using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Product
{
    public class ResCheckStockObj : BaseResponseObj
    {
        [AllowNull]
        public bool IsStockAvailable { get; set; } = false;
        [AllowNull]
        public string OrderStat { get; set; }
        [AllowNull]
        public string Notes { get; set; }

    }
}
