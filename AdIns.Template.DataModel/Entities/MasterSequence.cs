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
        //MasterSequenceId
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long MasterSequenceId { get; set; }

        //MasterSecCode
        [Column("MASTER_SEQ_CODE")]
        [Required, StringLength(12)]
        public string MasterSeqCode { get; set; }

        //SequenceName
        [Column("SEQUENCE_NAME")]
        [Required, StringLength(50)]
        public string SequenceName { get; set; }

        //SequenceNo
        [Column("SEQUENCE_NO")]
        [Required]
        public int SequenceNo { get; set; }

    }
}
