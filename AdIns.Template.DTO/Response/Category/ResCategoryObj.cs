using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Category
{
    public class ResCategoryObj : BaseResponseObj
    {
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool IsParent { get; set; }
        public long? ParentId { get; set; }
    }
}