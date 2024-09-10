using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.WorkingHourSchm
{
    public class ReqDeleteRangeWorkHourSchmDObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage ="Working Hour Code cannot be empty or null")]
        [StringLength(50,ErrorMessage ="Working Hour Code cannot be more than {1}")]
        public string WorkingHourSchmCode { get; set; }

        public List<string> WorkingHourSchmDDays { get; set; }
    }
}
