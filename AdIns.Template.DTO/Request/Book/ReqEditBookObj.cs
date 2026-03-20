using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Book
{
    public class ReqEditBookObj
    {
        public long BookId { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string BookPublisher { get; set; }
        public string BookCategory { get; set; }
        public int StockAvailable { get; set; }
        public DateTime PublishDate { get; set; }
    }
}