using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Room
{
	public class ResRoomObj: BaseResponseObj
	{
        public string RoomNumber { get; set; }

        public string RoomStat { get; set; }

        public long RoomTypeId { get; set; }

        public decimal PricePerNight { get; set; }

        public long MaxCapacity { get; set; }

        public long? ConnectedRoomId { get; set; }
    }
}

