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
        //constructor kalo ada relation 1 to many
        //entity
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long MasterSequenceId { get; set; }

        [Column("MASTER_SEQ_CODE")]
        [StringLength(12)]
        [Required]
        public string MasterSeqCode { get; set; }

        [Column("SEQUENCE_NAME")]
        [StringLength(100)]
        [Required]
        public string SequenceName { get; set; }

        [Column("SEQ_NO")]
        [Required]
        public int SeqNo { get; set; }
        //inverse property kalo ada
    }
}
