using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST_ADDR")]
    public partial class Cust_Addr : BaseEntity
    {
        // 2. Relationship

        // 3. Entity
        [Key]
        [Column("CUST_ADDR_ID")]
        public long Cust_Addr_Id { get; set; }

        [Column("REF_ADDR_ID")]
        [Required]
        public long Ref_Addr_Id { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long Cust_Id { get; set; }


        [Column("ADDRESS")]
        [Required]
        [StringLength(100)]
        public string Address { get; set; }

        // 4. Inverse Property
        [ForeignKey(nameof(Ref_Addr_Id))]
        [InverseProperty(nameof(Ref_Addr.Cust_Addrs))]
        public virtual Ref_Addr Ref_Addrs { get; set; }

        [ForeignKey(nameof(Cust_Id))]
        [InverseProperty(nameof(Cust.Cust_Addrs))]
        public virtual Cust Custs { get; set; }
    }
}
