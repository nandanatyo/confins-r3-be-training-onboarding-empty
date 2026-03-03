using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("MASTER_SEQUENCE")]
    public partial class MasterSequence : BaseEntity
    {
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long MasterSequenceId { get; set; }

        [Column("MASTER_SEQ_CODE")]
        [Required, StringLength(12)]
        public string MasterSeqCode { get; set; }

        [Column("SEQUENCE_NAME")]
        [Required, StringLength(100)]
        public string SequenceName { get; set; }

        [Column("SEQ_NO")]
        [Required]
        public long SeqNo { get; set; }

        [Column("MASTER_SEQ_NO")]
        [Required]
        public long MasterSeqNo { get; set; }
    }
}

