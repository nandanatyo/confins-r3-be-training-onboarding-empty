using AdIns.DataModel.Base;

using System;

using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

using System.Diagnostics.CodeAnalysis;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room

{

    public class ReqAddAndEditRoomObj : BaseRequestObj

    {

        [DataType(DataType.Text)]

        [StringLength(100, ErrorMessage = "Room Number cannot be more than {1}")]

        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Number cannot be empty")]

        public string RoomNumber { get; set; }

        [StringLength(100, ErrorMessage = "Room Stat cannot be more than {1}")]

        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Stat cannot be empty")]

        public string RoomStat { get; set; }

        public long RoomTypeId { get; set; }

        public decimal PricePerNight { get; set; }

        public int MaxCapacity { get; set; }

        [AllowNull]

        public long? ConnectedRoomId { get; set; }

    }

}

