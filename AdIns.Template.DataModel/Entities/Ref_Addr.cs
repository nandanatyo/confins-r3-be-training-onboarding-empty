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
    [Table("REF_ADDR")]
    public partial class Ref_Addr : BaseEntity
    {
        // 2. Relationship
        public Ref_Addr()
        {
            Cust_Addrs = new HashSet<Cust_Addr>();
        }

        // 3. Entity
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

        // 4. Inverse Property
        [InverseProperty(nameof(Cust_Addr.Ref_Addrs))]
        public virtual ICollection<Cust_Addr> Cust_Addrs { get; set; }
    }
}
