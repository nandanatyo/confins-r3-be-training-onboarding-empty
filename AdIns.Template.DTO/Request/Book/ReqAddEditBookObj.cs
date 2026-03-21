using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Book
{
    public class ReqAddEditBookObj : BaseRequestObj
    {
        public long? book_id { get; set; }

        [Required]
        public string book_title { get; set; }

        [Required]
        public string book_author_name { get; set; }

        [Required]
        public string book_publisher { get; set; }

        [Required]
        public string book_category { get; set; }

        [Required]
        public int stock_available { get; set; }

        [Required]
        public DateTime publish_date { get; set; }
    }
}
