using System;
using System.ComponentModel.DataAnnotations;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqRoomByRoomIdObj : BaseRequestObj
    {
        public long RoomId { get; set; }
    }
}

