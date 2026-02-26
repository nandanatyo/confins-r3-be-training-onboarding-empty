using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_IDENTITY_TYPE")]
    public partial class RefIdentityType : BaseEntity
    {

        public RefIdentityType()
        {
            Customer = new HashSet<Cust>();
        }

        [Key]
        [Column("REF_IDENTITY_TYPE_ID")]
        public long RefIdentityTypeId { get; set; }

        [Column("IDENTITY_TYPE_NAME")]
        [Required, StringLength(100)]
        public string IdentityTypeName { get; set; }

        [Column("IDENTITIY_TYPE_CODE")]
        [Required, StringLength(20)]
        public string IdentityTypeCode { get; set; }

        // Inverse properties
        [InverseProperty(nameof(Cust.RefIdentityTypes))]
        public virtual ICollection<Cust> Customer { get; set; }
    }
}

