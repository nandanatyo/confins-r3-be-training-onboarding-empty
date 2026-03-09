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
    [Table("REF_ADDR")]
    public partial class RefAddr : BaseEntity
    {
        public RefAddr()
        {
            ReffAddr_CustAddr = new HashSet<CustAddr>();
        }
        [Column("REF_ADDR_ID")]
        [Key]
        public long RefAddrId { get; set; }

        [Column("REF_ADDR_CODE")]
        [Required,StringLength(20)]
        public string RefAddrCode { get; set; }

        [Column("REF_ADDR_NAME")]
        [Required,StringLength(100)]
        public string RefAddrName { get; set; }

        //inverse CustAddr->RefAddr
        [InverseProperty(nameof(CustAddr.CustAddr_ReffAddr))]
        public virtual ICollection<CustAddr> ReffAddr_CustAddr { get; set; }
    }
}
