using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.book
{
    public class ReqEditBookObj : ReqAddBookObj
    {
        [Required]
        public long BookId { get; set; }
    }
}
