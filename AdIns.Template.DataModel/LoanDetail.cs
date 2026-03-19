using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel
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
        public virtual LoanHeader LoanHeader { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }
    }
}