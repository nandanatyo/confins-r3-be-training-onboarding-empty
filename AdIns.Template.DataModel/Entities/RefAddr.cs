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

        //Relationship
        public RefAddr()
        {
            CustAddrs = new HashSet<CustAddr>();
        }

        //Entity
        [Key]
        [Column("REF_ADDR_ID")]
        public long RefAddrId { get; set; }


        [Column("REF_ADDR_CODE")]
        [Required]
        [StringLength(20)]
        public string ReffAddrCode { get; set; }


        [Column("REF_ADDR_NAME")]
        [Required]
        [StringLength(100)]
        public string ReffAddrName { get; set; }

        //Inverse property
        [InverseProperty(nameof(CustAddr.RefAddrs))]
        public virtual ICollection<CustAddr> CustAddrs { get; set; }
    }
}
