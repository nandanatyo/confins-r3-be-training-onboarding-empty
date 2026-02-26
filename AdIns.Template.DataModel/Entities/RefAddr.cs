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
    [Table("REF_ADDR")]
    public partial class RefAddr : BaseEntity
    {
        // 1-m cust_addr
        public RefAddr()
        {
            CustAddrs = new HashSet<CustAddr>();
        }

        [Column("REF_ADDR_ID")]
        [Key]
        public long RefIdentityTypeId { get; set; }

        [Column("REF_ADDR_CODE")]
        [Required]
        [StringLength(20)]
        public string IdentityTypeName { get; set; }

        [InverseProperty(nameof(CustAddr.RefAddress))]
        public virtual ICollection<CustAddr> CustAddrs { get; set; }
    }
}
