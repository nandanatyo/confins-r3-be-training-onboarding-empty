using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OrderD
{
    public class ResOrderConsumablesObj : BaseResponseObj
    {
        public ResOrderFoodListObj OrderedFood { get; set; }
        public ResOrderDrinkListObj OrderedDrink { get; set; }
    }
}
