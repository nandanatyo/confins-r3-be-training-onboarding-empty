using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.category
{
    public class ResCategoryObj : BaseResponseObj
    {
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool IsParent { get; set; }
        public long? ParentId { get; set; }
    }
}
