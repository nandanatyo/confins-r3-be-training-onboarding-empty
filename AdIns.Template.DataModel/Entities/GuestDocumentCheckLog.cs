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
    [Table("GUEST_DOCUMENT_CHECK_LOG")]
    public partial class GuestDocumentCheckLog : BaseEntity
    {
        [Key]
        [Column("GUEST_DOCUMENT_CHECK_LOG_ID")]
        public long GuestDocumentCheckLogId { get; set; }

        [Column("GUEST_ID")]
        [Required]
        public long GuestId { get; set; }

        [Column("DOCUMENT_TYPE")]
        [Required, StringLength(50)]
        public string DocumentType { get; set; }

        [Column("IS_VALID")]
        [Required, StringLength(50)]
        public bool IsValid { get; set; }

        //Inverse Properties
        //InverseProperty Guest - Guest Document Check Log
        [ForeignKey(nameof(GuestId))]
        [InverseProperty(nameof(Guest.Guest_GuestDocumentCheckLog))]
        public virtual Guest GuestDocumentCheckLog_Guest { get; set; }
    }
}
