using System;
using System.ComponentModel.DataAnnotations;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Guest
{
	public class ReqDeleteGuestObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Identity No is required!"), StringLength(15)]
        public string IdNo { get; set; }
    }
}

