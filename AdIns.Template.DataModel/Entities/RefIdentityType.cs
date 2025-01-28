using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_IDENTITY_TYPE")]
    public partial class RefIdentityType : BaseEntity
    {
        [Key]
        [Column("REF_IDENTITY_TYPE_ID")]
        public long RefIdentityTypeId { get; set; }

        [Column("IDENTITY_TYPE_CODE")]
        [Required, StringLength(20)]
        public string IdentityTypeCode { get; set; }

        [Column("IDENTITY_TYPE_NAME")]
        [Required, StringLength(100)]
        public string IdentityTypeName { get; set; }

        [InverseProperty(nameof(Cust.Ref_Identity_Types))]
        public virtual ICollection<Cust> Cust_Ref_Identity_Type { get; set; }
    }
}
