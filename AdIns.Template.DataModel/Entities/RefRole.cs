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
    [Table("REF_ROLE")]
    public partial class RefRole : BaseEntity
    {

        public RefRole() { 
            RefUserOfRoles_RefRole = new HashSet<RefUserOfRole>();
        }

        [Key]
        [Column("REF_ROLE_ID")]
        public long RefRoleId { get; set; }

        [Column("ROLE_CODE")]
        [Required]
        [StringLength(50)]
        public string RoleCode { get; set; }

        [Column("ROLE_NAME")]
        [Required]
        [StringLength(100)]
        public string RoleName { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [InverseProperty(nameof(RefUserOfRole.RefRoles))]
        public virtual ICollection<RefUserOfRole> RefUserOfRoles_RefRole { get; set; }
    }
}
