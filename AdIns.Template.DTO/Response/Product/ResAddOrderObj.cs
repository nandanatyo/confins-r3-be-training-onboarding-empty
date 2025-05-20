using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Product
{
    public class ResAddOrderObj : BaseResponseObj
    {
        //OrderH
        [AllowNull]
        public decimal TotalAmount { get; set; }

        //Cust
        //Product
        [AllowNull]
        public string ProductCode { get; set; }

        //OrderD
        [AllowNull]
        public int Qty { get; set; }
        [AllowNull]
        public decimal Subtotal { get; set; }
    }
}
