using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.room
{
    public class ReqAddRoomObj
    {
        [Required]
        [StringLength(100)]
        public string RoomNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string RoomStat { get; set; }
        public long RoomTypeId { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
    }
}
