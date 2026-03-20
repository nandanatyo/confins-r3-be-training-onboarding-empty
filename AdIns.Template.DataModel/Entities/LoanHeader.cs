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
    [Table("LOAN_HEADER")]
    public class LoanHeader : BaseEntity
    {
        public LoanHeader()
        {
            this.LoanHeader_LoanDetails = new HashSet<LoanDetail>();
        }

        [Column("LOAN_HEADER_ID")]
        [Key]
        public long LoanHeaderId { get; set; }

        [Column("LOAN_NO")]
        [Required]
        [StringLength(10)]
        public string LoanNo { get; set; }

        [Column("BORROWER_NAME")]
        [Required]
        [StringLength(100)]
        public string BorrowerName { get; set; }

        [Column("LOAN_DATE")]
        [Required]
        public DateTime LoanDate { get; set; }

        [Column("LOAN_DUE_DATE")]
        [Required]
        public DateTime LoanDueDate { get; set; }

        [Column("RETURN_DATE")]
        public DateTime? ReturnDate { get; set; }

        [Column("STATUS")]
        [Required]
        [StringLength(10)]
        public string Status { get; set; }

        [Column("FINE_AMOUNT")]
        [Required]
        public int FineAmount { get; set; }

        [InverseProperty(nameof(LoanDetail.LoanDetail_LoanHeader))]
        public virtual ICollection<LoanDetail> LoanHeader_LoanDetails { get; set; }
    }
}
