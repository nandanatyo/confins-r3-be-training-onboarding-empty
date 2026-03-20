using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    namespace AdIns.Template.DataModel.Entities
    {
        [Table("BOOK")]
        public partial class Book : BaseEntity
        {
            public Book()
            {
                Book_LoanDetails = new HashSet<LoanDetail>();
            }

            [Key]
            [Column("BOOK_ID")]
            public long BookId { get; set; }

            [Column("BOOK_TITLE")]
            [Required]
            [StringLength(50)]
            public string BookTitle { get; set; }

            [Column("BOOK_AUTHOR_NAME")]
            [Required]
            [StringLength(50)]
            public string BookAuthorName { get; set; }

            [Column("BOOK_PUBLISHER")]
            [Required]
            [StringLength(50)]
            public string BookPublisher { get; set; }

            [Column("BOOK_CATEGORY")]
            [Required]
            [StringLength(20)]
            public string BookCategory { get; set; }

            [Column("STOCK_AVAILABLE")]
            [Required]
            public int StockAvailable { get; set; }

            [Column("PUBLISH_DATE")]
            [Required]
            public DateTime PublishDate { get; set; }

            // Inverse Property
            [InverseProperty(nameof(LoanDetail.LoanDetail_Book))]
            public virtual ICollection<LoanDetail> Book_LoanDetails { get; set; }
        }
    }
}
