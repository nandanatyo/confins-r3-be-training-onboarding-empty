using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Book
{
    public class ReqDeleteBookObj : BaseRequestObj
    {
        [Required]
        public long BookId { get; set; }
    }
}