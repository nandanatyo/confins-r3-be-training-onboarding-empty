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
    [Table("REF_IDENTITY_TYPE")]
    public partial class RefIdentityType : BaseEntity
    {
        // 1-m cust
        public RefIdentityType()
        {
            Custs = new HashSet<Cust>();
        }

        [Column("REF_IDENTITY_TYPE_ID")]
        [Key]
        public long RefIdentityTypeId { get; set; }

        [Column("IDENTITY_TYPE_NAME")]
        [Required]
        [StringLength(100)]
        public string IdentityTypeName { get; set; }

        [Column("IdentityTypeCode")]
        [Required]
        [StringLength(20)]
        public string IdentityTypeCode { get; set; }

        [InverseProperty(nameof(Cust.RefIdentityType))]
        public virtual ICollection<Cust> Custs { get; set; }
    }
}
