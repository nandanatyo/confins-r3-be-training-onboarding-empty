using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.category
{
    public class ResCategoryListObj : BaseResponseObj
    {
        public List<ResCategoryListObj> ListCategoryObj { get; set; }
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool IsParent { get; set; }
        public long? ParentId { get; set; }
    }
}
