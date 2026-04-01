using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_MASTER")]
    public class RefMaster : BaseEntity
    {
        [Column("REF_MASTER_ID")]
        [Key]
        public long RefMasterId { get; set; }

        [Column("MASTER_TYPE")]
        [Required]
        [StringLength(20)]
        public string MasterType { get; set; }

        [Column("MASTER_CODE")]
        [Required]
        [StringLength(10)]
        public string MasterCode { get; set; }

        [Column("DESC")]
        [Required]
        [StringLength(200)]
        public string Desc { get; set; }
    }
}
