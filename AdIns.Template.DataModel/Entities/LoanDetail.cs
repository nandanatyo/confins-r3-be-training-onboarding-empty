using AdIns.DataModel;
using NPOI.SS.Formula;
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
        // Relationship


        // Entity
        [Key]
        [Column("LOAN_DETAIL_ID")]
        public long LoanDetailId { get; set; }


        [Column("LOAN_HEADER_ID")]
        [Required]
        public long LoanHeaderId { get; set; }
        [ForeignKey(nameof(LoanHeaderId))]


        [Column("BOOK_ID")]
        [Required]
        public long BookId { get; set; }
        [ForeignKey(nameof(BookId))]



        // Inverse Property
        [InverseProperty(nameof(Book.LoanDetails))]
        public virtual Book Books { get; set; }


        [InverseProperty(nameof(LoanHeader.LoanDetails))]
        public virtual LoanHeader LoanHeaders { get; set; }
    }
}
