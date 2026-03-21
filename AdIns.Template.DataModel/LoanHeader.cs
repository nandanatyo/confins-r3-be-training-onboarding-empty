using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.DataModel
{
    [Table("LOAN_HEADER")]
    public class LoanHeader : BaseEntity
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
        public string LoanNo { get; set; }

        [Required]
        [Column("BORROWER_NAME")]
        public string BorrowerName { get; set; }

        [Required]
        [Column("LOAN_DATE")]
        public DateTime LoanDate { get; set; }

        [Required]
        [Column("LOAN_DUE_DATE")]
        public DateTime LoanDueDate { get; set; }

        [Column("RETURN_DATE")]
        public DateTime? ReturnDate { get; set; }

        [Required]
        [Column("STATUS")]
        public string Status { get; set; }

        [Column("FINE_AMOUNT", TypeName = "decimal(18,2)")]
        public decimal FineAmount { get; set; }

        public virtual ICollection<LoanDetail> LoanDetails { get; set; }
    }
}