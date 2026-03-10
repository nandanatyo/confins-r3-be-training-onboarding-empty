

using AdIns.DataModel;
using NPOI.POIFS.Properties;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

        [Required]
        [StringLength(50)]
        [Column("IDENTITY_TYPE_CODE")]
        public string IdentityTypeCode { get; set; }

        [Required]
        [Column("IDENTITY_TYPE_NAME")]
        [StringLength(100)]
        public string IdentityTypeName { get; set; }

        //inverse  property
        [InverseProperty(nameof(Cust.ReffIndentityTypes))]
        public virtual ICollection<Cust> Custs
        {
            get;
            set;
        }


    }
}
