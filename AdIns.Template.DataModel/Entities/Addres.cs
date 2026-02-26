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

    public partial class Ref_Addr : BaseEntity
    {
        public Ref_Addr()
        {
            CustAddrs = new HashSet<CustAddr>();
        }

        //Entity
        [Key]
        [Column("REF_ADDR_ID")]

        public long Ref_Addr_Id { get; set; }

        [Column("REF_ADDR_CODE")]
        [Required]
        [StringLength(20)]

        public string Ref_Addr_Code { get; set; }

        [Column("REF_ADDR_NAME")]
        [Required]
        [StringLength(100)]

        public string Ref_Addr_Name { get; set; }

        //

        [InverseProperty(nameof(CustAddr.RefAddrs))]
        public virtual ICollection<CustAddr> CustAddrs { get; set; }

    }
}

