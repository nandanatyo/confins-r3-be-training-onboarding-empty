using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Book
{
    public class ResListBookObj : BaseResponseObj
    {
        public List<ResBookObj> ListBookObj { get; set; }

    }
}
