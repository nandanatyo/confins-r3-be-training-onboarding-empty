using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class ListHolidaySchmDObj
    {
        public long HolidaySchmDId { get; set; }
        public DateTime HolidayDT { get; set; }
        public string Descr { get; set; }

        public bool IsPublicHoliday { get; set; }
    }
}
