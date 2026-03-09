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
    public class ReqAddEditCategoryObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Category Id cannot be empty")]
        public long CategoryId { get; set; }
        
        [DataType(DataType.Text)]
        [StringLength(100,ErrorMessage ="Name Cannot be more than {100}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name Cannot be empty")]
        public string CategoryName { get; set; }

        public bool IsParent { get; set; }
        [AllowNull]

        public long ParentId { get; set; }
        
    }
}
