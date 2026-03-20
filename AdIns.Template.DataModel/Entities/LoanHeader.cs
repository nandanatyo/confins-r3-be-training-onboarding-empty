using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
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
            LoanHeader_LoanDetail = new HashSet<LoanDetail>();
        }
        [Key]
        [Column("LOAN_HEADER_ID")]
        public long LoanHeaderId { get; set; }
        [InverseProperty(nameof(LoanDetail.LoanDetail_LoanHeader))]
        public virtual ICollection<LoanDetail> LoanHeader_LoanDetail { get; set; }

        [Required]
        [StringLength(10)]
        [Column("LOAN_NO")]
        public string LoanNo { get; set; }

        [Required]
        [StringLength(100)]
        [Column("BORROWER_NAME")]
        public string BorrowerName { get; set; }

        [Required]
        [Column("LOAN_DATE")]
        public DateTime LoanDate { get; set; }

        [Required]
        [Column("LOAN_DUE_DATE")]
        public DateTime LoanDueDate { get; set; }

        [AllowNull]
        [Column("RETURN_DATE")]
        public DateTime? ReturnDate { get; set; }

        [Required]
        [StringLength(10)]
        [Column("STATUS")]
        public string Status { get; set; }

        [AllowNull]
        [Column("FINE_AMOUNT")]
        public int? FineAmt { get; set; }
    }
}
