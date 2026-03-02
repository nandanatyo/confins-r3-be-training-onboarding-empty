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
        //Relationship

        //Entity
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long MasterSequenceId { get; set; }

        [Column("MASTER_SEQ_CODE")]
        [Required]
        [StringLength(12)]
        public string MasterSequenceCode { get; set; }

        [Column("SEQUENCE_NAME")]
        [Required]
        [StringLength(100)]
        public string SequenceName { get; set; }

        [Column("SEQ_NO")]
        [Required]
        public int SeqNo { get; set; }

        [Column("MASTER_SEQ_NO")]
        [Required]
        public int MasterSeqNo { get; set; }

        //inverse property
    }
}
