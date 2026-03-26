using AdIns.Template.DTO.Response.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResListOfficeObj
    {
        public long OfficeParentId { get; set; }

        public List<ResOfficeObj> ListParentOfficesObj { get; set; }
        public List<ResOfficeObj> ListChildOfficesObj { get; set; }
    }
}