using AdIns.DataModel;
using NPOI.POIFS.Properties;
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
        //relationship
        //many to 1 ke REF_ADDR dan CUST, jadi ga butuh constructor

        //entity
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
        [Required]
        [StringLength(100)]
        public string Address { get; set; }

        //inverse property

        [ForeignKey(nameof(RefAddrId))]
        [InverseProperty(nameof(RefAddr.CustAddrs))]
        public virtual RefAddr RefAddrs { get; set; }

        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.CustAddrs))]

        public virtual Cust Custs { get; set; }
    }
}
