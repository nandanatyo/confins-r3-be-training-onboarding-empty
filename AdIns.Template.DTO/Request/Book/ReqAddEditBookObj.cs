using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Book
{
    public class ReqAddEditBookObj : BaseRequestObj
    {
        public long? BookId { get; set; } // null / 0 = ADD

        public string BookTitle { get; set; }
        public string BookAuthorName { get; set; }
        public string BookPublisher { get; set; }
        public string BookCategory { get; set; }
        public int StockAvailable { get; set; }
        public DateTime PublishDate { get; set; }
    }   
}
