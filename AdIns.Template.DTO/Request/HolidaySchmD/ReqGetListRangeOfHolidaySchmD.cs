using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.HolidaySchmD
{
    public class ReqGetListRangeOfHolidaySchmD : BaseRequestObj
    {
        [Required]
        public long HolidaySchmHId { get; set; }
        public DateTime StartRangeDateTime { get; set; }
        public DateTime EndRangeDateTime { get; set; }
    }
}
