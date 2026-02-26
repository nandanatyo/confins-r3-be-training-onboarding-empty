using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_IDENTITY_TYPE")]
    public partial class Identity : BaseEntity
    {
        //Relationship 
        //One to many ke customer
        public Identity()
        {
            Customer = new HashSet<Cust>();
        }

        //Entity
        [Key]
        [Column("REF_IDENTITY_TYPE_ID")]
        public int RefIdentityTypeId { get; set; }

        [Column("IDENTITY_TYPE_NAME")]
        [Required]
        [StringLength(100)]
        public string IdentityTypeName { get; set; }

        [Column("IDENTITY_TYPE_CODE")]
        [Required]
        [StringLength(20)]
        public string IdentityTypeCode { get; set; }
        
        //Inverse property
        [InverseProperty(nameof(Cust.Identities))]
        public virtual ICollection<Cust> Customer { get; set; }
    }
}
