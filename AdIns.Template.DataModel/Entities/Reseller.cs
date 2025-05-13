using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("RESELLER")]
    public partial class Reseller : BaseEntity
    {
        //Entity
        [Key]
        [Column("RESELLER_ID")]
        public long ResellerId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("IS_KTP")]
        [Required]
        public bool IsKtp { get; set; }

        [Column("IS_KK")]
        [Required]
        public bool IsKk { get; set; }

        [Column("IS_SIM")]
        [Required]
        public bool IsSim { get; set; }

        //ERD
        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.Cust_Reseller))]
        public virtual Cust Reseller_Cust { get; set; }
    }
}
