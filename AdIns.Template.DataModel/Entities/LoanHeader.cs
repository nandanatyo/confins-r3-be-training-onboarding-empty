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
    [Table("LOAN_HEADER")]
    public partial class LoanHeader : BaseEntity
    {
        public LoanHeader()
        {
            LoanDetails = new HashSet<LoanDetail>();
        }

        [Key]
        [Column("LOAN_HEADER_ID")]
        public long LoanHeaderId { get; set; }

        [Required]
        [Column("LOAN_NO")]
        [StringLength(10)]
        public string LoanNo { get; set; }

        [Required]
        [Column("BORROWER_NAME")]
        [StringLength(100)]
        public string BorrowerName { get; set; }

        [Required]
        [Column("LOAN_DATE", TypeName = "timestamp")]
        public DateTime LoanDate { get; set; }
        
        [Required]
        [Column("LOAN_DUE_DATE", TypeName = "timestamp")]
        public DateTime LoanDueDate { get; set; }
 
        [Column("RETURN_DATE", TypeName = "timestamp")]
        public DateTime? ReturnDate { get; set; }

        [Required]
        [Column("STATUS")]
        [StringLength(10)]
        public string Status { get; set; }

        [Column("FINE_AMOUNT", TypeName = "numeric(17,2)")]
        public decimal FineAmount { get; set; }

        [InverseProperty(nameof(LoanDetail.LoanHeader))]
        public virtual ICollection<LoanDetail> LoanDetails { get; set; }

    }
}
