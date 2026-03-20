using AdIns.DataModel;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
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
        // Relationship
        public Book()
        {
            LoanDetails = new HashSet<LoanDetail>();
        }



        // Entity
        [Key]
        [Column("BOOK_ID")]
        public long BookId { get; set; }


        [Column("BOOK_TITLE")]
        [Required, StringLength(50)]
        public string BookTitle { get; set; }


        [Column("BOOK_AUTHOR_NAME")]
        [Required, StringLength(50)]
        public string BookAuthorName { get; set; }


        [Column("BOOK_PUBLISHER")]
        [Required, StringLength(50)]
        public string BookPublisher {  get; set; }


        [Column("BOOK_CATEGORY")]
        [Required, StringLength(50)]
        public string BookCategory {  get; set; }


        [Column("STOCK_AVAILABLE")]
        [Required]
        public int StockAvailable { get; set; }


        [Column("PUBLISH_DATE")]
        [Required]
        public DateTime PublishDate { get; set; }



        // Inverse Property
        [InverseProperty(nameof(LoanDetail.Books))]
        public virtual ICollection<LoanDetail> LoanDetails { get; set; }
    }
}
