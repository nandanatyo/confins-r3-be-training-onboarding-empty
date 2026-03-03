using System;
using System.ComponentModel.DataAnnotations;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Room
{
	public class ReqUpdateStatRoomObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Room number is required!"), StringLength(100)]
        public string RoomNumber { get; set; }
    }
}

