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
    [Table("REF_CURR")]
    public partial class RefCurr : BaseEntity
    {
        [Key]
        [Column("REFF_CURR_ID")]
        public long RefCurrId { get; set; }

        [Column("CURR_CODE")]
        [Required]
        [StringLength(50)]
        public string CurrCode { get; set; }

        [Column("CURR_NAME")]
        [Required]
        [StringLength(100)]
        public string CurrName { get; set;}

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        

    }
}
