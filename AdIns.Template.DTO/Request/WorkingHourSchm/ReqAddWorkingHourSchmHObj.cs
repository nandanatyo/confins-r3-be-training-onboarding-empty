using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustomObj;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.WorkingHourSchmH
{
    public class ReqAddWorkingHourSchmHObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = true, ErrorMessage = "Working Hour Code cannot be null or empty")]
        [StringLength(50, ErrorMessage = "Working Hour Code cannot be more than {1}")]
        public string WorkingHourSchmCode { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = true, ErrorMessage = "Working Hour Name cannot be null or empty" )]
        [StringLength(100, ErrorMessage = "Working Hour Name cannot be more than {1}")]
        public string WorkingHourSchmName { get; set; }

        public List<ListWorkingHourSchmDObj> ListWorkingHourSchmDs { get; set; }
    }
}
