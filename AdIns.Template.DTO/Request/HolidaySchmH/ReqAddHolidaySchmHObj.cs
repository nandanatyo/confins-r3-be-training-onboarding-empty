using AdIns.DataModel;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustomObj;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.HolidaySchmH
{
    public class ReqAddHolidaySchmHObj : BaseRequestObj
    {
        [Required (AllowEmptyStrings = false, ErrorMessage = "Code cannot be null or empty")]
        [StringLength(50, ErrorMessage ="Code cannot be more than {1}")]
        public string HolidaySchmCode { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be null or empty")]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1}")]
        public string HolidaySchmName { get; set; }

        public bool IsActive { get; set; }

        [AllowNull]
        public List<ListHolidaySchmDObj> ListHolidayDs { get; set; }

    }
}
