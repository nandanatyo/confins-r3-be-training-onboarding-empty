using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Book
{
    public class ReqByTitleAuthorObj : BaseRequestObj
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
    }
}
