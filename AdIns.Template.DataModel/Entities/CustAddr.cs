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
    [Table("CUST_ADDR")]
    public partial class CustAddr : BaseEntity
    {
        [Column("CUST_ADDR_ID")]
        [Key]
        public long CustAddrId { get; set; }

        [Column("ADDRESS")]
        [Required,StringLength(100)]
        public string Address { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }
        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.Cust_CustAddr))]
        public virtual Cust CustAddr_Cust { get; set; }

        [Column("REF_ADDR_ID")]
        [Required]
        public long ReffAddrId { get; set; }
        [ForeignKey(nameof(ReffAddrId))]
        [InverseProperty(nameof(RefAddr.ReffAddr_CustAddr))]
        public virtual RefAddr CustAddr_ReffAddr { get; set; }
    }
}
