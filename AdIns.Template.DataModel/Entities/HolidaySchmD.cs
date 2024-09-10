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
    [Table("HOLIDAY_SCHM_D")]
    [Index(nameof(HolidaySchmHId), Name = "IX_HOLIDAY_SCHM_D_HOLIDAY_SCHM_H")]
    public class HolidaySchmD : BaseEntity
    {
        [Key]
        [Column("HOLIDAY_SCHM_D_ID")]
        public long HolidaySchmDId { get; set; }

        [Column("HOLIDAY_SCHM_H_ID")]
        [Required]
        public long HolidaySchmHId { get; set; }

        [Column("HOLIDAY_DT")]
        [Required]
        public DateTime HolidayDT { get; set; }

        [Column("DESCR")]
        [Required]
        [StringLength(100)]
        public string Descr { get; set; }

        [Column("IS_PUBLIC_HOLIDAY")]
        [Required]
        public bool IsPublicHoliday { get; set; }

        [ForeignKey(nameof(HolidaySchmHId))]
        [InverseProperty("HolidaySchmDs")]
        public virtual HolidaySchmH HolidaySchmHs { get; set;}
    }
}
