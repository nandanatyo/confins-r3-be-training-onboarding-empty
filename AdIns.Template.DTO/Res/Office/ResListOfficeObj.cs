using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.Office
{
    public class ResListOfficeObj
    {
        public long OfficeParentId { get; set; }
        public List<ResOfficeObj> ListChildOfficesObj { get; set; }
        public List<ResOfficeObj> ListParentOfficesObj { get; set; }
    }
}
