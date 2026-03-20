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
        //CONSTRUCTOR 
        //GAADA CONSTRUCTOR KARENA MANY TO ONE KE TABLE INI SEMUA

        //ENTITY
        [Key]
        [Column("LOAN_DETAIL_ID")]
        public long LoanDetailId { get; set; }


        //FK ke tbl LOAN_HEADER
        [Column("LOAN_HEADER_ID")]
        [Required]
        public long LoanHeaderId   { get; set; }

        //FK ke tbl BOOK
        [Column("BOOK_ID")]
        [Required]
        public long BookId { get; set; }


        //INVERSER PROPERTY
        [ForeignKey(nameof(LoanHeaderId))]
        [InverseProperty(nameof(LoanHeader.LoanDetails))]
        public virtual LoanHeader LoanHeaders { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(Book.LoanDetails))]
        public virtual Book Books { get; set; }
    }
}
