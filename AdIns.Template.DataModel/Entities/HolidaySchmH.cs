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
    [Table("HOLIDAY_SCHM_H")]
    public class HolidaySchmH : BaseEntity
    {
        public HolidaySchmH() { 
            HolidaySchmDs = new HashSet<HolidaySchmD>();    
        }

        [Key]
        [Column("HOLIDAY_SCHM_H_ID")]
        public long HolidaySchmHId { get; set; }

        [Column("HOLIDAY_SCHM_CODE")]
        [Required]
        [StringLength(50)]
        public string HolidaySchmCode { get; set; }

        [Column("HOLIDAY_SCHM_NAME")]
        [Required]
        [StringLength(100)]
        public string HolidaySchmName { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [InverseProperty(nameof(HolidaySchmD.HolidaySchmHs))]
        public virtual ICollection<HolidaySchmD> HolidaySchmDs { get; set; }
    }
}
