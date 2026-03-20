using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Book
{
    public class ReqBookObj : BaseRequestObj
    {
        [Required]
        public long BookId { get; set; }

        [Required]
        [StringLength(50)]
        public string BookTitle { get; set; }

        [Required]
        [StringLength(50)]
        public string BookAuthorName { get; set; }

        [Required]
        [StringLength(50)]
        public string BookPublisher { get; set; }

        [Required]
        [StringLength(20)]
        public string BookCategory { get; set; }

        [Required]
        public int StockAvailable { get; set; }

        [Required]
        public DateTime PublishDate { get; set; }
    }
}
