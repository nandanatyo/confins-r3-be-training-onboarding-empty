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
    [Table("WORKING_HOUR_SCHM_H")]
    public partial class WorkingHourSchmH : BaseEntity
    {

        public WorkingHourSchmH() {
            WorkingHourSchmDs = new HashSet<WorkingHourSchmD>();
        }

        [Key]
        [Column("WORKING_HOUR_SCHM_H_ID")]
        public long WorkingHourSchmHId { get; set; }

        [Column("WORKING_HOUR_SCHM_CODE")]
        [Required]
        [StringLength(50)] 
        public string WorkingHourSchmCode { get; set; }

        [Column("WORKING_HOUR_SCHM_NAME")]
        [Required]
        [StringLength(100)]
        public string WorkingHourSchmName { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [InverseProperty(nameof(WorkingHourSchmD.WorkingHourSchmHs))]
        public virtual ICollection<WorkingHourSchmD> WorkingHourSchmDs { get; set; }
    }
}
