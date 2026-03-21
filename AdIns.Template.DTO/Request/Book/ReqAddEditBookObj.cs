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
        [Required(ErrorMessage = "Book Id cannot be empty")]
        public long BookId { get; set; }


        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book Title cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Title cannot be empty")]
        public string BookTitle { get; set; }


        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book Author cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Author cannot be empty")]
        public string BookAuthorName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book Publisher cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Publisher cannot be empty")]
        public string BookPublisher { get; set; }


        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book Category cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book Category cannot be empty")]
        public string BookCategory { get; set; }


        [Required(ErrorMessage = "Stock cannot be empty")]
        public int StockAvailable { get; set; }


        [Required(ErrorMessage = "Publish Date cannot be empty")]
        public DateTime PublishDate { get; set; }
    }
}
