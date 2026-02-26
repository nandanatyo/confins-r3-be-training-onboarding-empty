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
        //Relationship
        public RefIdentityType()
        {
            Custs = new HashSet<Cust>();
        }

        //Entity
        [Key]
        [Column("REF_IDENTITY_TYPE_ID")]
        public long RefIdType {  get; set; }


        [Column("IDENTITY_TYPE_NAME")]
        [Required]
        [StringLength(100)]
        public string IdTypeName { get; set; }


        [Column("IDENTITY_TYPE_CODE")]
        [Required]
        [StringLength(20)]
        public string IdTypeCode { get; set; }


        //Inverse Property
        [InverseProperty(nameof(Cust.RefIdentityTypes))]
        public virtual ICollection<Cust> Custs { get; set; }
    }
}
