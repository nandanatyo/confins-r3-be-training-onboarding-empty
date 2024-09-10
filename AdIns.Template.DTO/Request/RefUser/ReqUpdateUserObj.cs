using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefUser
{
    public class ReqUpdateUserObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "UserName cannot be empty or null")]
        [StringLength(50, ErrorMessage = "UserName cannto be more than {1}")]
        public string UserName { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "UserNameNew cannot be empty or null")]
        [StringLength(50, ErrorMessage = "UserNameNew cannto be more than {1}")]
        public string UserNameNew { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Password cannot be empty or null")]
        [StringLength(50, ErrorMessage = "Password cannot be more than {1}")]
        public string Password { get; set; }
    }
}
