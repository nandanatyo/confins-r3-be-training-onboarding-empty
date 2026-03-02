using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DataModel.Entities
{
    [Table("MASTER_SEQUENCE")]
    public partial class MasterSequence : BaseEntity
    {
        [Column("MASTER_SEQUENCE_ID")]
        [Key]
        public long MasterSequenceId { get; set; }

        [Column("MASTER_SEQ_CODE")]
        [Required, StringLength(12)]
        public string MasterSeqCode { get; set;}

        [Column("SEQUENCE_NAME")]
        [Required]
        [StringLength(50)]
        public string SequenceName { get; set; }

        [Column("SEQUENCE_NO")]
        [Required]
        public int SequenceNo { get; set; }
    }
}
