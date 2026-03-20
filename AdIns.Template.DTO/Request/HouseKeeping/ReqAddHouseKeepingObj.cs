using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqAddHouseKeepingObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty.")]
        [AllowNull]

        public long reservationIdNo { get; set; }
        public string checkInDt { get; set; }
        public string roomNo { get; set; }
        public bool Isfinish { get; set; }

    }
}
