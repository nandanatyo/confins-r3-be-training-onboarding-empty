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
    public partial class LoanDetail : BaseEntity
    {
        //entity
        [Key]
        [Column("LOAN_DETAIL_ID")]
        public long LoanDetailId { get; set; }

        [Column("LOAN_HEADER_ID")]
        [Required]
        public long LoanHeaderId { get; set; }

        [Column("BOOK_ID")]
        [Required]
        public long BookId { get; set; }

        //inverse property
        [ForeignKey(nameof(LoanHeaderId))]
        [InverseProperty(nameof(LoanHeader.LoanDetails))]
        public virtual LoanHeader LoanHeaders { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(Book.LoanDetails))]
        public virtual Book Books { get; set; }
    }
}
