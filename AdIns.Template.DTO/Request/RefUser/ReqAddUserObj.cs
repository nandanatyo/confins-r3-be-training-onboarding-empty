using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefUser
{
    public class ReqAddUserObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required (AllowEmptyStrings = false, ErrorMessage = "UserName cannot be null")]
        [StringLength(50,ErrorMessage ="Username cannot be more than {1}")]
        public string UserName { get; set; }

        [DataType(DataType.Text)]
        [Required (AllowEmptyStrings = false, ErrorMessage = "Password cannot be null")]
        [StringLength(50, ErrorMessage ="Password cannot be more than {1}")]
        public string Password { get; set; }
        
    }
}
