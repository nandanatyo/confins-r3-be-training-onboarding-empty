using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqEditGuestObj : ReqAddGuestObj
    {
        [Required]
        public long GuestId { get; set; }
    }
}