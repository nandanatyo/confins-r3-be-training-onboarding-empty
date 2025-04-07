using AdIns.DataModel.Base;

using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustomObj;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Category
{
    public class ReqAddCategoryObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string CategoryName { get; set; }
        public bool IsParent { get; set; }
        [AllowNull]
        public long ParentId { get; set; }

        //public List<CustAddrObj> ListCustAddrObj { get; set; }
    }
}
