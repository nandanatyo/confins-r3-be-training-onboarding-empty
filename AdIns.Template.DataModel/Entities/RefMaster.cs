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
    [Table("REF_MASTER")]
    [Index(nameof(RefMasterTypeCode), Name ="IX_REF_MASTER_REF_MASTER_TYPE")]
    public class RefMaster : BaseEntity
    {
        [Key]
        [Column("REF_MASTER_ID")]
        public long RefMasterId { get; set; }

        [Column("MASTER_CODE")]
        [StringLength(50)]
        [Required]
        public string MasterCode { get; set; }

        [Column("DESCR")]
        [StringLength(4000)]
        [Required]
        public string Descr { get; set; }

        [Column("REF_MASTER_TYPE_CODE")]
        [StringLength(50)]
        [Required]
        public string RefMasterTypeCode { get; set; }

        [Column("SEQ_NO")]
        [Required]
        public int SeqNo { get; set; }

        [Column("IS_DELETABLE")]
        [Required]
        public bool IsDeleteable { get; set; }

        [Column("IS_SYSTEM")]
        [Required]
        public bool IsSystem { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [ForeignKey(nameof(RefMasterTypeCode))]
        [InverseProperty("RefMasters")]
        public virtual RefMasterType RefMasterTypes { get; set; }

    }
}
