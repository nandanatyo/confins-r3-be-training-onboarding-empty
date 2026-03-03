using System;
using System.ComponentModel.DataAnnotations;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Room
{
	public class ReqRoomByRoomNumberObj : BaseRequestObj
    {
        public string RoomNumber { get; set; }
    }
}

