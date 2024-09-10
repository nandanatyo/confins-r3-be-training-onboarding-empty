using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class ListWorkingHourSchmDObj
    {
       public string WorkingHourSchmDay { get; set; }
        public string WorkingHourFrom1 { get; set; }
        public string WorkingHourTo1 { get; set; }
        public string WorkingHourFrom2 { get; set; }
        public string WorkingHourTo2 { get; set; }

    }
}
