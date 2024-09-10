using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.HolidaySchmH
{
    public class ReqDeleteHolidaySchmHObj : BaseRequestObj
    {
        [Required (AllowEmptyStrings =false, ErrorMessage ="Code cannot be empty or null")]
        [StringLength(50 ,ErrorMessage = "Code cannot be more than {1}" )]
        public string HolidaySchmCode { get; set; }
    }
}
