using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Book
{
    public class ResBookObj : BaseResponseObj
    {
        public long book_id { get; set; }
        public string book_title { get; set; }
        public string book_author_name { get; set; }
        public string book_publisher { get; set; }
        public string book_category { get; set; }
        public int stock_available { get; set; }
        public DateTime publish_date { get; set; }
    }
}
