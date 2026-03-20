using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.Book
{
    public class ResListBook : BaseResponseObj
    {
        public List<ResBook> ListBookObj { get; set; }
    }
}
