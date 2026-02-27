using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.category
{
    public class ResCategoryListObj : BaseResponseObj
    {
        public List<ResCategoryObj> ListCategoryObj { get; set; } 
        
    }
}
