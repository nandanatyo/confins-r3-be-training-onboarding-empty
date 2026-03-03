using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AdIns.Template.DataModel.Entities
{
    [Table("MASTER_SEQUENCE")]
    public partial class MasterSequence : BaseEntity
    {
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long MasterSequenceId { get; set; }

        [Column("SEQUENCE_NAME")]
        [Required]
        [StringLength(100)]
        public string SequenceName { get; set; }

        [Column("MASTER_CODE")]
        [Required]
        [StringLength(20)]
        public string MasterCode{ get; set; }

        [Column("SEQ_NO")]
        [Required]
        public int SeqNo { get; set; }

        [Column("MASTER_SEQ_NO")]
        [Required]
        public int MasterSeqNo { get; set; }
    }
}
