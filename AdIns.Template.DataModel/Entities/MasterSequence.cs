using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using AdIns.DataModel;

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
        [StringLength(10)]
        public string MasterSequenceCode { get; set; }

        [Column("SEQUENCE_NAME")]
        [Required]
        [StringLength(100)]
        public string SequenceName { get; set; }

        [Column("SEQ_NO")]
        [Required]
        public int SeqNo { get; set; }
    }
}
