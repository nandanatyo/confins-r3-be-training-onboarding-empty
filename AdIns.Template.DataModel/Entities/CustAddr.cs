using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST_ADDR")]
    public partial class CustAddr : BaseEntity
    {
        //CustAddrId
        [Key]
        [Column("CUST_ADDR_ID")]
        public long CustAddrId { get; set; }

        //Custs
        [Column("CUST_ID")]
        [Required, StringLength(20)]
        public long CustId { get; set; }

        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.Cust_Addrs))]
        public virtual Cust Custs { get; set; }

        //Ref_Addrs
        [Column("REF_ADDR_ID")]
        [Required, StringLength(100)]
        public long RefAddrId { get; set; }
        [ForeignKey(nameof(RefAddrId))]
        [InverseProperty(nameof(RefAddr.CustAddrRef))]
        public virtual RefAddr Ref_Addrs { get; set; }

        //Address
        [Column("ADDRESS")]
        [Required, StringLength(100)]
        public string Address { get; set; }
    }
}
