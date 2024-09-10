using AdIns.DataModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_USER_OF_ROLE")]
    [Index(nameof(RefUserId), Name = "IX_REF_USER_OF_ROLE_REF_USER_ID")]
    [Index(nameof(RefRoleId), Name = "IX_REF_USER_OF_ROLE_REF_ROLE_ID")]
    public partial class RefUserOfRole : BaseEntity
    {
        [Key]
        [Column("REF_USER_OF_ROLE_ID")]
        public long RefUserOfRoleId { get; set; }

        [Column("REF_USER_ID")]
        [Required]
        public long RefUserId { get; set; }

        [Column("REF_ROLE_ID")]
        [Required]
        public long RefRoleId { get; set;}

        [ForeignKey(nameof(RefUserId))]
        [InverseProperty("RefUserOfRoles_RefUser")]
        // or [InverseProperty("RefRoleOfRefUserOfRole")]
        public virtual RefUser RefUsers { get; set; }

        [ForeignKey(nameof(RefRoleId))]
        [InverseProperty("RefUserOfRoles_RefRole")]
        public virtual RefRole RefRoles { get; set; }
    }
}
