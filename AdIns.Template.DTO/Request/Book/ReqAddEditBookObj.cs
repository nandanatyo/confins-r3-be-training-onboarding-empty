using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Book
{
    public class ReqAddEditBookObj : BaseRequestObj
    {
        public long? BookId { get; set; }

        [Required(AllowEmptyStrings =false, ErrorMessage ="Title Cannot Be Empty")]
        [StringLength(50, ErrorMessage ="Title Too Long")]
        public string BookTitle { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Author Cannot Be Empty")]
        [StringLength(50, ErrorMessage ="Author Too Long")]
        public string BookAuthorName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Publisher Cannot Be Empty")]
        [StringLength(50, ErrorMessage ="Publisher Too Long")]
        public string BookPublisher { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Catgeory Cannot Be Empty")]
        [StringLength(20, ErrorMessage ="Category Too Long")]
        public string BookCategory { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Stock Cannot Be Empty")]
        public int StockAvailable { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Publish Date Cannot Be Empty")]
        public DateTime PublishDate { get; set; }
    }
}
