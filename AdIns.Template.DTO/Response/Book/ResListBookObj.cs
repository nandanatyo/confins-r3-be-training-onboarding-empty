using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Book
{
    public class ResListBookObj : BaseResponseObj
    {
        public List<ResBookObj> ListBook { get; set; }
    }
}
