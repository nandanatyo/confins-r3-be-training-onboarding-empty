using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("BOOK")]
    public partial class Book : BaseEntity
    {
        public Book()
        {
            LoanDetails = new HashSet<LoanDetail>();
        }

        [Key]
        [Column("BOOK_ID")]
        public long BookId { get; set; }

        [Required]
        [Column("BOOK_TITLE")]
        [StringLength(50)]
        public string BookTitle { get; set; }

        [Required]
        [Column("BOOK_AUTHOR_NAME")]
        [StringLength(50)]
        public string BookAuthorName { get; set; }

        [Required]
        [Column("BOOK_PUBLISHER")]
        [StringLength(50)]
        public string BookPublisher { get; set; }

        [Required]
        [Column("BOOK_CATEGORY")]
        [StringLength(20)]
        public string BookCategory { get; set; }

        [Required]
        [Column("STOCK_AVAILABLE")]
        public int StockAvailable { get; set; }

        [Required]
        [Column("PUBLISH_DATE", TypeName = "timestamp")]
        public DateTime PublishDate { get; set; }

        [InverseProperty(nameof(LoanDetail.Book))]
        public virtual ICollection<LoanDetail> LoanDetails { get; set; }

    }
}
