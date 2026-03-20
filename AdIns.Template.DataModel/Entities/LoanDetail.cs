using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("LOAN_DETAIL")]
    public class LoanDetail : BaseEntity
    {
        [Column("LOAN_DETAIL_ID")]
        [Key]
        public long LoanDetailId { get; set; }

        [Column("LOAN_HEADER_ID")]
        [Required]
        public long LoanHeaderId { get; set; }

        [Column("BOOK_ID")]
        [Required]
        public long BookId { get; set; }

        [InverseProperty(nameof(LoanHeader.LoanHeader_LoanDetails))]
        [ForeignKey(nameof(LoanHeaderId))]
        public virtual LoanHeader LoanDetail_LoanHeader { get; set; }

        [InverseProperty(nameof(Book.Book_LoanDetails))]
        [ForeignKey(nameof(BookId))]
        public virtual Book LoanDetail_Book { get; set; }
    }
}
