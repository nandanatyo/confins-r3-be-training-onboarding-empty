using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("LOAN_DETAIL")]
    public partial class LoanDetail : BaseEntity
    {
        [Key]
        [Column("LOAN_DETAIL_ID")]
        public long LoanDetailId { get; set; }

        [Column("LOAN_HEADER_ID")]
        [Required]
        public long LoanHeaderId { get; set; }

        [Column("BOOK_ID")]
        [Required]
        public long BookId { get; set; }

        [ForeignKey(nameof(LoanHeaderId))]
        [InverseProperty(nameof(LoanHeader.LoanHeader_LoanDetails))]
        public virtual LoanHeader LoanDetail_LoanHeader { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(Book.Book_LoanDetails))]
        public virtual Book LoanDetail_Book { get; set; }
    }
}