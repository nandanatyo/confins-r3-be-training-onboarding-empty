using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST_ADDR")]
    public partial class CustAddr : BaseEntity
    {
        // m-1 cust
        // m-1 ref_addr
        [Column("CUST_ADDR_ID")]
        [Key]
        public long CustAddrId { get; set; }

        [Column("REF_ADDR_ID")]
        [Required]
        public long RefAddrId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("ADDRESS")]
        [Required]
        [StringLength(100)]
        public string Address { get; set; }

        [InverseProperty(nameof(Cust.CustAddrs))]
        [ForeignKey(nameof(CustAddrId))]
        public virtual Cust Customer { get; set; }

        [InverseProperty(nameof(RefAddr.CustAddrs))]
        [ForeignKey(nameof(RefAddrId))]
        public virtual RefAddr RefAddress { get; set; }
    }
}
