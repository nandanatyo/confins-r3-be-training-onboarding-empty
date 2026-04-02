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
    [Table("OTH_TRX_D")]
    public partial class OthTrxD : BaseEntity
    {
        //Relationship
        //one to many product

        //Entity
        [Key]
        [Column("OTH_TRX_D_ID")]
        public long OthTrxDId { get; set; }

        [Column("OTH_TRX_H_ID")]
        [Required]
        public long OthTrxHId { get; set; }

        [Column("REF_PAYMENT_ALLOC_ID")]
        [Required]
        public long RefPaymentAllocId { get; set; }

        [Column("TRX_DESCR")]
        [StringLength(200)]
        public string? TrxDescr { get; set; }

        [Column("TRX_AMT", TypeName = "decimal (17,2)")]
        [Required]
        public decimal TrxAmt { get; set; }

        [Column("REF_OFFICE_ID")]
        public long RefOfficeId { get; set; }

        //Inverse Property
        [ForeignKey(nameof(OthTrxHId))]
        [InverseProperty(nameof(OthTrxH.OthTrxDs))]
        public virtual OthTrxH OthTrxHs { get; set; }

        [ForeignKey(nameof(RefOfficeId))]
        [InverseProperty(nameof(RefOffice.OthTrxDs))]
        public virtual RefOffice RefOffices { get; set; }

        [ForeignKey(nameof(RefPaymentAllocId))]
        [InverseProperty(nameof(RefPaymentAlloc.OthTrxDs))]
        public virtual RefPaymentAlloc RefPaymentAllocs { get; set; }
    }
}
