using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.request.employee
{
    public class ReqAddEditEmployeeObj : BaseRequestObj
    {
        public string EmployeeCode { get; set; }

        [Required]
        public string EmployeeName { get; set; }

        [Required]
        public string ContractStatus { get; set; }

        public long? OfficeId { get; set; }

        public string KtpNo { get; set; }

        [Required]
        [StringLength(1)]
        public string Gender { get; set; }

        [Required]
        public bool? IsMarried { get; set; }

        [Required]
        [StringLength(200)]
        public string EmployeeAddress { get; set; }

        [Required]
        [StringLength(15)]
        public string EmployeePhoneNumber { get; set; }

        [Required]
        public long? RefZipcodeId { get; set; }

        [Required]
        public DateTime JoinDt { get; set; }

        public List<ReqEmployeeFamilyObj> EmployeeFamilies { get; set; }
    }
}