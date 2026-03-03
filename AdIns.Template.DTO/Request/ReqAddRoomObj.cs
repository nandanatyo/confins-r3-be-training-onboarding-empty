using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqAddRoomObj : BaseRequestObj
    {
        public string RoomNumber { get; set; }
        public string RoomStat { get; set; }
        public long RoomTypeID { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
    }
}