using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.CustomObj;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqAddCategoryAndListProductObj : BaseRequestObj
    {
        //Cara 1
        //CategoryObj
        //    List<ProductObj>

        //Cara 2
        public string CategoryName { get; set; }
        public bool IsParent { get; set; }
        [AllowNull]
        public long ParentId { get; set; }
        public ReqAddListProductObj ListProduct { get; set; }
    }
}
