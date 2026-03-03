using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DTO.Request.Room
{
	public class ReqRoomObj
	{
        public string RoomNumber { get; set; }

        public string RoomStat { get; set; }

        public long RoomTypeId { get; set; }

        public decimal PricePerNight { get; set; }

        public long MaxCapacity { get; set; }

        public long? ConnectedRoomId { get; set; }
    }
}

