using AdIns.DataModel;
using NPOI.Util;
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
    public partial  class LoanHeader : BaseEntity
    {
        // Relationship
        public LoanHeader()
        {
            LoanDetails = new HashSet<LoanDetail>();
        }



        // Entity
        [Key]
        [Column("LOAN_HEADER_ID")]
        public long LoanHeaderId { get; set; }


        [Column("LOAN_NO")]
        [Required, StringLength(10)]
        public string LoanNo { get; set; }


        [Column("BORROWER_NAME")]
        [Required, StringLength(100)]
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
        [Required, StringLength(10)]
        public string Status { get; set; }


        [Column("FINE_AMOUNT")]
        public int? FineAmount { get; set; }



        // Inverse Property
        [InverseProperty(nameof(LoanDetail.LoanHeaders))]
        public virtual ICollection<LoanDetail> LoanDetails { get; set; }
    }
}
