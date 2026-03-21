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
        [InverseProperty(nameof(Entities.LoanHeader.LoanDetails))]
        public virtual LoanHeader LoanHeader { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(Entities.Book.LoanDetails))]
        public virtual Book Book { get; set; }
    }
}
