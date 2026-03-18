using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.task
{
    public class ReqAddHouseKeepingHouseObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [AllowNull]
        public long HouseKeepingTaskId { get; set; }
        public string ReservationIdNo { get; set; }
        public string RoomNo { get; set; }
        public bool IsFinished { get; set; }
        public DateTime CheckInDate { get; set; }
    }
}
