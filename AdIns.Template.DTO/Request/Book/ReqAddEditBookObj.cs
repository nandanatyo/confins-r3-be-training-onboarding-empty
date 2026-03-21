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
        [StringLength(50, ErrorMessage = "Title cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Title cannot be empty")]
        public string BookTitle { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Author cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Author cannot be empty")]
        public string BookAuthorName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Publisher cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Publisher cannot be empty")]
        public string BookPublisher { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Category cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Category cannot be empty")]
        public string BookCategory { get; set; }

        [Required(ErrorMessage = "Stock can not be empty")]
        public int StockAvailable { get; set; }


        [Required(ErrorMessage = "Publish date can not be empty")]
        public DateTime PublishDate { get; set; }
    }
}
