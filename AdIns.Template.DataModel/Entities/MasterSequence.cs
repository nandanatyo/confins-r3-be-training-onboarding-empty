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
    [Table("MASTER_SEQUENCE")]
    public class MasterSequence : BaseEntity
    {
        [Column("MASTER_SEQUENCE_ID")]
        [Key]
        public long MasterSequenceId { get; set; }

        [Column("MASTER_SEQUENCE_CODE")]
        [Required]
        [StringLength(20)]
        public string MasterSequenceCode { get; set; }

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
        [StringLength(1)]
        public char IsMonth { get; set; }

        [Column("IS_YEAR")]
        [Required]
        [StringLength(1)]
        public char IsYear { get; set; }

        [Column("SUFFIX")]
        [AllowNull]
        [StringLength(3)]
        public string? Suffix { get; set; }

        [Column("DELIMITED")]
        [AllowNull]
        [StringLength(5)]
        public string? Delimiter { get; set; }
    }
}
