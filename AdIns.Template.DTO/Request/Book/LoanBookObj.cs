using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Book
{
    public class LoanBookObj
    {
        public long BookId { get; set; }
        public string BookAuthor { get; set; }
        public int Stock { get; set; }
    }
}
