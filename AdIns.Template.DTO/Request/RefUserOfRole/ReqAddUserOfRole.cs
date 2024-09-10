using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefUserOfRole
{
    public class ReqAddUserOfRole : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = true, ErrorMessage = "UserName cannot be empty or null")]
        [StringLength(50)]
        public string UserName { get; set; }

        public List<string> ListRoles { get; set; }

    }
}
