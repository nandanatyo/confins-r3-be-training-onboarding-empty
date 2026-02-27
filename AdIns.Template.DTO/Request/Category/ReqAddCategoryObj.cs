using AdIns.DataModel.Base;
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
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty."),
            StringLength(100, ErrorMessage = "Name cannot be more than {1}.")]

        public string CategoryName { get; set; }
        
        public bool IsParent { get; set; }
        
        public long? ParentId { get; set; }

    }
}
