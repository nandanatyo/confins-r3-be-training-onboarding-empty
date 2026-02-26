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
            CustAddrs = new HashSet<CustAddr>();
        }

        [Key]
        [Column("REF_ADDR_ID")]
        public long RefIdentityTypeId { get; set; }

        [Column("ADDR_CODE")]
        [Required]
        [StringLength(20)]
        public string IdentityTypeCode { get; set; }

        [Column("ADDR_NAME")]
        [Required]
        [StringLength(100)]
        public string IdentityTypeName { get; set; }

        [InverseProperty(nameof(CustAddr.RefAddrs))]
        public virtual ICollection<CustAddr> CustAddrs { get; set; }
    }
}
