using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    //Table Name
    [Table("REF_PAYMENT_ALLOC")]
    public partial class RefPaymentAlloc : BaseEntity
    {
        //Relationship
        public RefPaymentAlloc() 
        {
            OthTrxDs = new HashSet<OthTrxD>();
        }

        //Entity
        [Key]
        [Column("REF_PAYMENT_ALLOC_ID")]
        public long RefPaymentAllocId { get; set; }

        [Column("PAYMENT_ALLOC_CODE")]
        [Required]
        [StringLength(20)]
        public string PaymentAllocCode { get; set; }

        [Column("PAYMENT_ALLOC_NAME")]
        [Required]
        [StringLength(20)]
        public string PaymentAllocName { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public char IsActive { get; set; }

        [Column("BASE_COA")]
        [StringLength(50)]
        public string? BaseCoa { get; set; }

        [Column("IS_PAYMENT_RECEIVE")]
        [Required]
        public char IsPaymentReceive { get; set; }

        [Column("IS_PETTY_CASH")]
        [Required]
        public char IsPettyCash { get; set; }

        //Inverse Property
        [InverseProperty(nameof(OthTrxD.RefPaymentAllocs))]
        public virtual ICollection<OthTrxD> OthTrxDs { get; set; }
    }
}
