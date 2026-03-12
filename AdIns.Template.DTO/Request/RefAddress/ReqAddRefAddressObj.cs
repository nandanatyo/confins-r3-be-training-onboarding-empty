using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefAddress
{
    public class ReqAddRefAddressObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Ref Address Name must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Ref Address Name cannot be empty")]
        public string RefAddressName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Ref Address Code must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Ref Address Name cannot be empty")]
        public string RefAddressCode { get; set; }
    }
}
