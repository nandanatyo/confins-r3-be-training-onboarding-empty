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
    [Table("REFF_CURR")]
    public class ReffCurr : BaseEntity
    {
        [Column("REFF_CURR_ID")]
        [Key]
        public long ReffCurrId { get; set; }

        [Column("CURR_NAME")]
        [Required]
        [StringLength(100)]
        public string CurrName { get; set; }

        [Column("CURR_CODE")]
        [Required]
        [StringLength(5)]
        public string CurrCode { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        [StringLength(1)]
        public char IsActive { get; set; }
    }
}
