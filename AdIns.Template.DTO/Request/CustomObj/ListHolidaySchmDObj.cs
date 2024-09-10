using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class ListHolidaySchmDObj
    {
        [Required (AllowEmptyStrings = false, ErrorMessage ="Holiday date cannot be null or empty")]
        public DateTime HolidayDT {  get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = " Descr cannot be null or empty")]
        [StringLength(50, ErrorMessage ="Descr length cannot be more than {1}")]
        public string Descr { get; set; }

        public bool IsPublicHoliday { get; set; }
    }
}
