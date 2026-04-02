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
    public class MasterSequence : BaseEntity
    {
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long MasterSequenceId { get; set; }

        [Column("MASTER_SEQ_CODE")]
        [Required]
        [StringLength(20)]
        public string MasterSeqCode { get; set; }

        [Column("SEQ_NAME")]
        [Required]
        [StringLength(100)]
        public string SeqName { get; set; }

        [Column("SEQ_NO")]
        [Required]
        public int SeqNo { get; set; }

        [Column("LENGTH_NO")]
        [Required]
        public int LengthNo { get; set; }

        [Column("PREFIX")]
        [Required]
        [StringLength(5)]
        public string Prefix { get; set; }

        [Column("IS_MONTH")]
        [Required]
        public bool IsMonth { get; set; }

        [Column("IS_YEAR")]
        [Required]
        public bool IsYear { get; set; }

        [Column("SUFFIX")]
        public string? Suffix { get; set; }

        [Column("DELIMITER")]
        public string? Delimiter { get; set; }
    }
}
