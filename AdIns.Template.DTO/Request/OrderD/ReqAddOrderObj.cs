using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqAddOrderObj
    {
        [AllowNull]
        public DateTime OrderDt { get; set; }
        //[AllowNull]
        //public decimal TotalAmount { get; set; }

        //Cust
        //[AllowNull]
        //public string CustFullName { get; set; }
        //[AllowNull]
        //public DateTime Dob { get; set; }
        [AllowNull]
        public string IdNo { get; set; }
        
        //Product
        [AllowNull]
        public string ProductCode { get; set; }
        //[AllowNull]
        //public string ProductName { get; set; }
        //[AllowNull]
        //public decimal Price { get; set; }

        //OrderD
        [AllowNull]
        public int Qty { get; set; }
        //[AllowNull]
        //public decimal Subtotal { get; set; }
    }
}
