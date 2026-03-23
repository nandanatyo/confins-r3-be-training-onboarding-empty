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
    [Table("MASTER_SEQUENCE")]
    public partial class MasterSequence : BaseEntity
    {
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long MasterSequenceId { get; set; }

        [Required]
        [Column("MASTER_SEQ_CODE")]
        [StringLength(10)]
        public string MasterSeqCode { get; set; }

        [Required]
        [Column("SEQUENCE_NAME")]
        [StringLength(100)]
        public string SequenceName { get; set; }

        [Required]
        [Column("SEQ_NO")]
        public int SeqNo { get; set; }

    }
}
