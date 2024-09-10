using AdIns.DataModel;
using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.HolidaySchmH
{
    public class ReqUpdateHolidaySchmHobj : BaseRequestObj
    {

        [Required(AllowEmptyStrings = false, ErrorMessage = "Code cannot be null or empty")]
        [StringLength(50, ErrorMessage = "Code cannot be more than {1}")]
        public string HolidaySchmCode { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be null or empty")]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1}")]
        public string HolidaySchmName { get; set; }

        public bool IsActive { get; set; }
    }
}
