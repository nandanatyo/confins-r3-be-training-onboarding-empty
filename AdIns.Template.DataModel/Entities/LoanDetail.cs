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
    [Table("LOAN_DETAIL")]
    public class LoanDetail : BaseEntity
    {
        [Key]
        [Column("LOAN_DETAIL_ID")]
        public long LoanDetailId { get; set; }

        [Required]
        [Column("LOAN_HEADER_ID")]
        public long LoanHeaderId { get; set; }

        [Required]
        [Column("BOOK_ID")]
        public long BookId { get; set; }

        [ForeignKey(nameof(LoanHeaderId))]
        [InverseProperty(nameof(LoanHeader.Loan_Header_Loan_Details))]
        public virtual LoanHeader Loan_Detail_Loan_Header { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(Book.Book_Loan_Details))]
        public virtual Book Loan_Detail_Book { get; set; }

    }
}
