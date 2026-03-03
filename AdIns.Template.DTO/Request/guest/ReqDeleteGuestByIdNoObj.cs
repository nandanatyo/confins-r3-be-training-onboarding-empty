using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.guest
{
    public class ReqDeleteGuestByIdNoObj
    {
        [Required]
        public string IdNo { get; set; }
    }
}
