using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.FoodOrder
{
    public class ReqAddFoodOrderObj
    {
        public long RefFoodId { get; set; }

        public string FoodType { get; set; }

        public int Qty { get; set; }

        [AllowNull]
        public string Status { get; set; }

        [AllowNull]
        public bool IsPaid { get; set; }
        public object FoodType { get; set; }
    }
}
