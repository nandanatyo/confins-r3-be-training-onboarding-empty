using AdIns.DataModel;
using NPOI.POIFS.Properties;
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
        //Entity
        [Key]
        [Column("MASTER_SEQUNCE_ID")]

        public long MasterSequenceId { get; set; }

        [Column("MASTER_SEQ_CODE")]
        [Required]
        [StringLength(12)]
        public string MasterSeqCode { get; set; }

        [Column("SEQUENCE_NAME")]
        [Required]
        public string SequenceName { get; set; }

        [Column("SEQ_NO")]
        [Required]
        [StringLength(50)]
        public int Seq_No { get; set; }

        //Inverse property
    }
}