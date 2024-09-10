using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class ListWorkingHourSchmHObj
    {
        public long WorkingHourSchmHId { get; set; }
        public string WorkingHourSchmCode { get; set; }
        public string WorkingHourSchmName { get; set; }
        public bool IsActive { get; set; }
    }
}
