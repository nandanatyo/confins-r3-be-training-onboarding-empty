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
    [Table("REF_IDENTITY_TYPE")]
    public partial class RefIdentityType : BaseEntity
    {
        public RefIdentityType()
        {
            Cust_RefIdentityType = new HashSet<Cust>();
        }

        [Column("REF_IDENTITY_TYPE_ID")]
        [Key]
        public long RefIdentityTypeId { get; set; }

        [Column("IDENTITY_TYPE_CODE")]
        [Required,StringLength(20)]
        public string IdentityTypeCode { get; set; }

        [Column("IDENTITY_TYPE_NAME")]
        [Required,StringLength(100)]
        public string IdentityTypeName { get; set; }

        // inverse Cust RefIdentityType
        [InverseProperty(nameof(Cust.RefIdentityType_Cust))]
        public virtual ICollection<Cust> Cust_RefIdentityType { get; set; }
    }


}
