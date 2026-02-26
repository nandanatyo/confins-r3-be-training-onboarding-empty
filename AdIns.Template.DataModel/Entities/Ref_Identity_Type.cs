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
    [Table("REF_IDENTITY_TYPE")]
    public partial class Ref_Identity_Type : BaseEntity
    {
        // 2. Relationship
        public Ref_Identity_Type()
        {
            Custs = new HashSet<Cust>();
        }

        // 3. Entity
        [Key]
        [Column("REF_IDENTITY_TYPE_ID")]
        public long Ref_Identity_Type_Id { get; set; }

        [Column("IDENTITY_TYPE_NAME")]
        [Required]
        [StringLength(100)]
        public string Identity_Type_Name { get; set; }

        [Column("IDENTITY_TYPE_CODE")]
        [Required]
        [StringLength(20)]
        public string Identity_Type_Code { get; set; }

        // 4. Inverse Property
        [InverseProperty(nameof(Cust.Identity_Types))]
        public virtual ICollection<Cust> Custs { get; set; }
    }
}
