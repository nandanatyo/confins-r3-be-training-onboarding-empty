using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST_ADDR")]
    public partial class CustAddr : BaseEntity
    {
        // Entity
        [Key]
        [Column("CUST_ADDR_ID")]
        public long CustAddrId { get; set; }

        [Column("REF_ADDR_ID")]
        [Required]
        public long RefAddrId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("ADDRESS")]
        [Required, StringLength(100)]
        public string AddrName { get; set; }

        // Inverse properties
        [ForeignKey(nameof(RefAddrId))]
        [InverseProperty(nameof(RefAddr.CustAddress))]
        public virtual RefAddr RefAddress { get; set; }

        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.CustAddress))]
        public virtual Cust CustomerId { get; set; }
    }
}

