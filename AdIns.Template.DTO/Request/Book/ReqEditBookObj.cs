using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Book
{
    public class ReqEditBookObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Title Cannot Be Empty!")]
        public long BookId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Title Cannot Be Empty!")]
        public string BookTitle { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Author Cannot Be Empty!")]
        public string BookAuthorName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Publisher Cannot Be Empty!")]
        public string BookPublisher { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Category Cannot Be Empty!")]
        public string BookCategory { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Stock Available Cannot Be Empty!")]
        public int StockAvailable { get; set; }

        [DataType(DataType.DateTime)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Publish Date Cannot Be Empty!")]
        public DateTime PublishDate { get; set; }
    }
}
