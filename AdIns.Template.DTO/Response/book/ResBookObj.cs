using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.book
{
    public class ResBookObj : BaseResponseObj
    {
        public long BookId { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthorName { get; set; }
        public string BookPublisher { get; set; }
        public string BookCategory { get; set; }
        public int StockAvailable { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
