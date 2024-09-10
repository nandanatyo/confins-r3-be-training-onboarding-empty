using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefRole
{
    public class ReqUpdateRoleObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Role code cannot be empty or null")]
        [StringLength(50, ErrorMessage = "Role code cannot be more than {1}")]
        public string RoleCode { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Role name cannot be empty or null")]
        [StringLength(100, ErrorMessage = "Role name cannot be more than {1}")]
        public string RoleName { get; set; }

        public bool IsActive { get; set; }
    }
}
