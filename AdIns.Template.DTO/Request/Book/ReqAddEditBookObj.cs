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
        [Required(ErrorMessage = "BookId cannot be empty")]
        public long BookId { get; set; }


        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book title cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book title cannot be empty")]
        public string BookTitle { get; set; }


        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book author cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book author cannot be empty")]
        public string BookAuthorName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book publisher cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book publisher No cannot be empty")]
        public string BookPublisher { get; set; }


        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book category cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book category cannot be empty")]
        public string BookCategory { get; set; }


        [Required(ErrorMessage = "Stock cannot be empty")]
        public int StockAvailable { get; set; }


        [Required(ErrorMessage = "Publish date cannot be empty")]
        public DateTime PublishDate { get; set; }
    }
}
