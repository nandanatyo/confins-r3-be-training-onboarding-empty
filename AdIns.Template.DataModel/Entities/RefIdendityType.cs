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
    public partial class RefIdendityType : BaseEntity
    {
        //Relationship
        //1 to many -> Customer
        public RefIdendityType()
        {
            Custs = new HashSet<Cust>();
        }

        //Entity
        [Key]
        [Column("REF_IDENTITY_TYPE_ID")]
        public long RefIdentityTypeId { get; set; }

        [Column("IDENTITY_TYPE_NAME")]
        [Required]
        [StringLength(100)]
        public string IdentityTypeName { get; set; }

        [Column("IDENTITY_TYPE_CODE")]
        [Required]
        [StringLength(100)]
        public string IdentityTypeCode { get; set; }

        //inverse property
        [InverseProperty(nameof(Cust.RefIdendityTypes))]
        public virtual ICollection<Cust> Custs { get; set; }
    }
}
