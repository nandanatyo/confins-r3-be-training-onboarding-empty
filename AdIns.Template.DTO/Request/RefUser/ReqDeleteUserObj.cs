using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefUser
{
    public class ReqDeleteUserObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "UserName cannot be empty or null")]
        [StringLength(50, ErrorMessage = "UserName cannot be more than {1}")]  
        public string UserName { get; set; }


    }
}
