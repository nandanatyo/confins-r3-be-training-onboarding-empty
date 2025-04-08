using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("GUEST_REJECTION")]
    public partial class GuestRejection : BaseEntity
    {
        [Key]
        [Column("GUEST_REJECTION_ID")]
        public long GuestRejectionId { get; set; }

        [Column("GUEST_ID")]
        [Required]
        public long GuestId { get; set; }

        [Column("REJECT_REASON")]
        [Required, StringLength(200)]
        public string RejectReason { get; set; }

        //InverseProperty Guest - Guest Rejection
        [ForeignKey(nameof(GuestId))]
        [InverseProperty(nameof(Guest.Guest_GuestRejection))]
        public virtual Guest GuestRejection_Guest { get; set; }
    }
}
