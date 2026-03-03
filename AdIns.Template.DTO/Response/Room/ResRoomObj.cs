using System;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResRoomObj
    {
        public long RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomStat { get; set; }
        public long RoomTypeId { get; set; }
        public string RoomTypeName { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
        public string ConnectedRoomNumber { get; set; }
    }
}