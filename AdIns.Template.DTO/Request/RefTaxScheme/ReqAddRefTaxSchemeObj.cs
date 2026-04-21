using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefTaxScheme
{
    public class ReqAddRefTaxSchemeObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(15)]
        public string ContractStatus { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Item Desc must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Item Desc cannot be empty")]
        public string ItemDesc { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Item Key must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Item key cannot be empty")]
        public string ItemKey { get; set; }
    }
}
