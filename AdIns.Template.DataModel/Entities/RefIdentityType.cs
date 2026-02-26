using AdIns.DataModel;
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
    [Table("REF_IDENTITY_TYPE")]

    public partial class RefIdentityType : BaseEntity
    {
        public RefIdentityType()
        {
            Custs = new HashSet<Cust>();
        }

        [Key]
        [Column("REF_IDENTITY_TYPE_ID")]
        public long RefIdentityTypeId { get; set; }

        [Column("IDENTITY_TYPE_NAME")]
        [Required]
        [StringLength(100)]
        public string IdentityTypeName { get; set; }

        [Column("IDENTITY_TYPE_CODE")]
        [Required]
        [StringLength(20)]
        public string IdentityTypeCode { get; set; }

        [InverseProperty(nameof(Cust.RefIdentityTypes))]
        public virtual ICollection<Cust> Custs { get; set; }

        //[ForeignKey(nameof(IdentityTypeCode))]
        //[InverseProperty(nameof(ChildRefIdentityType))]
        //public virtual RefIdentityType ParentRefIdentityType { get; set; }

        //[InverseProperty(nameof(ParentRefIdentityType))]
        //public virtual ICollection<RefIdentityType> ChildRefIdentityType { get; set; }

    }
}
