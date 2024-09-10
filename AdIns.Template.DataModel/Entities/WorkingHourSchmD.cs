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
    [Table("WORKING_HOUR_SCHM_D")]
    [Index(nameof(WorkingHourSchmHId), Name = "IX_WORKING_HOUR_SCHM_D_WORKING_HOUR_SCHM_H_ID")]
    public partial class WorkingHourSchmD : BaseEntity
    {
        [Key]
        [Column("WORKING_HOUR_SCHM_D_ID")]
        public long WorkingHourSchmDId { get; set; }

        [Column("WORKING_HOUR_SCHM_H_ID")]
        [Required]
        public long WorkingHourSchmHId { get; set; }

        [Column("WORKING_HOUR_SCHM_DAY")]
        [Required]
        [StringLength(20)]
        public string WorkingHourSchmDay { get; set; }

        [Column("WORKING_HOUR_FROM_1")]
        [StringLength(20)]
        public string WorkingHourFrom1 { get; set; }

        [Column("WORKING_HOUR_TO_1")]
        [StringLength(20)]
        public string WorkingHourTo1 { get; set; }

        [Column("WORKING_HOUR_FROM_2")]
        [StringLength(20)]
        public string WorkingHourFrom2 { get; set; }

        [Column("WORKING_HOUR_TO_2")]
        [StringLength(20)]
        public string WorkingHourTo2 { get; set; }

        [ForeignKey(nameof(WorkingHourSchmHId))]
        [InverseProperty("WorkingHourSchmDs")]
        public virtual WorkingHourSchmH WorkingHourSchmHs { get; set; }
    }
}
