using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.book
{
    public class ReqAddBookObj : BaseRequestObj
    {
        [Required]
        public string BookTitle { get; set; }
        [Required]
        public string BookAuthorName { get; set; }
        [Required]
        public string BookPublisher { get; set; }
        [Required]
        public string BookCategory { get; set; }
        [Required]
        public int StockAvailable { get; set; }
        [Required]
        public DateTime PublishDate { get; set; }
    }
}
