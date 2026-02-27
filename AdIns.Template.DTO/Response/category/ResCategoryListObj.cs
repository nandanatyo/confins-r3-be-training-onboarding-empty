using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.category
{
    public class ResCategoryListObj : BaseResponseObj
    {
        public List<ResCategoryObj> ListCategoryobj { get; set; }
    }
}

