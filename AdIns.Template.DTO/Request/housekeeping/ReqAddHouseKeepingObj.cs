using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.housekeeping
{
    public class ReqAddHouseKeepingObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [AllowNull]
        public string reservationIdNo { get; set; }
        public string roomNo { get; set; }
        public bool isFinished { get; set; }
        public string checkInDt { get; set; }
    }
}
