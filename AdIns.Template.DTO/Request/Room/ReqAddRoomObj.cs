using System;
using System.ComponentModel.DataAnnotations;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Room
{
	public class ReqAddRoomObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Room number is required!"), StringLength(100)]
        public string RoomNumber { get; set; }

        [Required(ErrorMessage = "Room type is required!")]
        public long RoomTypeId { get; set; }

        [Required(ErrorMessage = "Price is required!")]
        public decimal PricePerNight { get; set; }

        [Required(ErrorMessage = "Max capacity is required!")]
        [Range(1, 4, ErrorMessage = "Quantity must be between 1 and 4.")]
        public long MaxCapacity { get; set; }

        public long? ConnectedRoomId { get; set; }
    }
}

