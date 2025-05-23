using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqOrderConsumablesObj : BaseRequestObj
    {
        public string CustName { get; set; }
        [AllowNull]
        public string FoodName { get; set; }
        [AllowNull]
        public string DrinkName { get; set; }
        public bool IsFood { get; set; }
        public bool IsDrink { get; set; }

    }
}
