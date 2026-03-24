using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AdIns.Template.DTO.Request.Office.AdIns.Template.DTO.Request.Office;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqEditOfficeObj
    {
        [Required]
        public long OfficeId { get; set; }

        [Required]
        public string OfficeName { get; set; }

        public long? OfficeParentId { get; set; }

        [Required]
        public string OfficeAddress { get; set; }

        [Required]
        public string OfficePhoneNumber { get; set; }

        [Required]
        public long RefZipcodeId { get; set; }

        public List<ReqOfficeEmployeeObj> Employees { get; set; }
    }
}