using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqUpdateRoomObj
    {
        [Required]
        public long RoomId { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        public string RoomStat { get; set; }
        [Required]
        public long RoomTypeId { get; set; }
        [Required]
        public decimal PricePerNight { get; set; }
        [Required]
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
    }
}
