

using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST_ADDR")]
    public partial class CustAddr : BaseEntity
    {
        [Key]
        [Column("CUST_ADDR_ID")]
        public long CustAddrId {  get; set; }

        [Column("REFF_ADDR_ID")]
        [Required]
        [StringLength(100)]
        public long ReffAddrId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("ADDRESS")]
        [Required]
        public decimal Address { get; set; }


        //inverse property
        [ForeignKey(nameof(ReffAddrId))]
        [InverseProperty(nameof(RefAddr.CustAddrs))]
        public virtual RefAddr RefAddrs { get; set; }

        [ForeignKey(nameof(CustId))]    
        [InverseProperty(nameof(Cust.CustAddrs))]
        public virtual Cust Custs { get; set; }
    }
}
