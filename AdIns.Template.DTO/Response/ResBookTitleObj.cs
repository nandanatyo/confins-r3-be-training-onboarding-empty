using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response
{
    public class ResBookTitleObj
    {
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
    }

    public class ResListBookTitleObj
    {
        public List<ResBookTitleObj> ListBook { get; set; }
    }
}
