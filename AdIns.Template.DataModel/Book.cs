using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel
{
    [Table("BOOK")]
    public class Book : BaseEntity
    {
        [Key]
        [Column("BOOK_ID")]
        public long BookId { get; set; }

        [Required]
        [Column("BOOK_TITLE")]
        public string BookTitle { get; set; }

        [Required]
        [Column("BOOK_AUTHOR")]
        public string BookAuthor { get; set; }

        [Required]
        [Column("BOOK_PUBLISHER")]
        public string BookPublisher { get; set; }

        [Required]
        [Column("BOOK_CATEGORY")]
        public string BookCategory { get; set; }

        [Required]
        [Column("STOCK_AVAILABLE")]
        public int StockAvailable { get; set; }

        [Required]
        [Column("PUBLISH_DATE")]
        public DateTime PublishDate { get; set; }

        public virtual ICollection<LoanDetail> LoanDetails { get; set; } = new HashSet<LoanDetail>();
    }
}