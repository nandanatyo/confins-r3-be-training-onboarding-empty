using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("MASTER_SEQUENCE")]
    public partial class Master_Sequence : BaseEntity
    {
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long Master_Sequence_Id { get; set; }

        [Column("SEQUENCE_NAME")]
        [Required]
        [StringLength(10)]
        public string Sequence_Name { get; set; }

        [Column("SEQ_NO")]
        [Required]
        public int Seq_No { get; set; }

        [Column("MASTER_SEQ_NO")]
        [Required]
        public int Master_Seq_No { get; set; }
    }
}
