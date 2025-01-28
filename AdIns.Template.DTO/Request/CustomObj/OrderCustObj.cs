using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class OrderCustObj
    {
        [AllowNull]
        public string CustFullName { get; set; }
        [AllowNull]
        public DateTime Dob { get; set; }
        [AllowNull]
        public string IdNo { get; set; }
    }
}
