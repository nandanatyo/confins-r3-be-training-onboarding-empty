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
    [Table("REF_MASTER_TYPE")]

    public class RefMasterType : BaseEntity
    {
        public RefMasterType() { 
            RefMasters = new HashSet<RefMaster>();
        }
        [Key]
        [Column("REF_MASTER_TYPE_CODE")]
        [StringLength(50)]
        public string RefMasterTypeCode { get; set; }

        [Column("DESCR")]
        [Required]
        [StringLength(100)]
        public string Descr {  get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [Column("IS_SYSTEM")]
        [Required]
        public bool IsSystem { get; set; }

        [InverseProperty(nameof(RefMaster.RefMasterTypes))]
        public virtual ICollection<RefMaster> RefMasters { get; set; }
    }
}
