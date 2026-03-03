using System;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.RoomService
{
	public class ReqRoomServiceObj
	{
        [Required, StringLength(200)]
        public string ServiceDescription { get; set; }

        [Required]
        public decimal ServicePrice { get; set; }

        [Required]
        public DateTime ServiceDt { get; set; }
    }
}

