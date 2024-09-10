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
    [Table("REF_USER")]
    public partial class RefUser : BaseEntity
    {

        public RefUser() { 
            RefUserOfRoles_RefUser = new HashSet<RefUserOfRole>();
        }

        [Key]
        [Column("REF_USER_ID")]
        public long RefUserId { get; set; }

        [Column("USERNAME")]
        [Required]
        [StringLength(50)]
        public string UserName { get; set; }

        [Column("PASSWORD")]
        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [InverseProperty(nameof(RefUserOfRole.RefUsers))]
        public virtual ICollection<RefUserOfRole> RefUserOfRoles_RefUser { get; set; }
    }
}
