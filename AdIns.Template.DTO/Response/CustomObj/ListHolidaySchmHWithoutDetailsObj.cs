using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class ListHolidaySchmHWithoutDetailsObj 
    {
        public long HolidaySchmHId { get; set; }
        public string HolidaySchmCode { get; set; }
        public string HolidaySchmName { get; set; }
        public bool IsActive { get; set; }
    }
}
