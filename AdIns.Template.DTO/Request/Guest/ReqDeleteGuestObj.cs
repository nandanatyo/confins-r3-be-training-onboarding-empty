using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqDeleteGuestObj : BaseRequestObj
    {
        [Required]
        public long GuestId { get; set; }
    }
}