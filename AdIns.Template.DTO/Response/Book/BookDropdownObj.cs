using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Book
{
    public class BookDropdownObj
    {
        public long BookId { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
    }
}
