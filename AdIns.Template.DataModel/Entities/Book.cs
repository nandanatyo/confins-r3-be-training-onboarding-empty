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
    // Beri Nama table
    [Table("BOOK")]
    public partial class Book : BaseEntity
    {
        // Cek relasi antar table
        public Book()
        {
            Book_LoanDetail = new HashSet<LoanDetail>();
        }

        // Buat entitynya
        [Key]
        [Column("BOOK_ID")]
        public long BookId { get; set; }
        [InverseProperty(nameof(LoanDetail.LoanDetail_Book))]
        public virtual ICollection<LoanDetail> Book_LoanDetail { get; set; }

        [Required]
        [StringLength(50)]
        [Column("BOOK_TITLE")]
        public string BookTitle { get; set; }

        [Required]
        [StringLength(50)]
        [Column("BOOK_AUTHOR_NAME")]
        public string BookAuthorName { get; set; }

        [Required]
        [StringLength(50)]
        [Column("BOOK_PUBLISHER")]
        public string BookPublisher { get; set; }

        [Required]
        [StringLength(20)]
        [Column("BOOK_CATEGORY")]
        public string BookCategory { get; set; }

        [Required]
        [Column("STOCK_AVAILABLE")]
        public int StockAvailable { get; set; }

        [Required]
        [Column("PUBLISH_DATE")]
        public DateTime PublishDate { get; set; }
    }
}
