using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.Book
{
    public class ReqEditBook : BaseRequestObj
    {
        [Required(ErrorMessage = "Book id cannot be empty")]
        public long BookId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Book title cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Book title cannot be empty")]
        public string BookTitle { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Author name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Author name cannot be empty")]
        public string BookAuthorName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Publisher cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Publisher cannot be empty")]
        public string BookPublisher { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Category cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Category cannot be empty")]
        public string BookCategory { get; set; }

        [Required(ErrorMessage = "Stock cannot be empty")]
        [Range(1, int.MaxValue, ErrorMessage = "Stock must be greater than 0")]
        public int StockAvailable { get; set; }

        [Required(ErrorMessage = "Publish date cannot be empty")]
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }
    }
}
