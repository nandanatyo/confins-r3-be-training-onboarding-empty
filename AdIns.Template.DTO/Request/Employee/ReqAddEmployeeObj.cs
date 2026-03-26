using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddEmployeeObj : BaseRequestObj
    {
        [Required]
        public string EmployeeName { get; set; }

        [Required]
        public string KtpNo { get; set; }

        [Required]
        public bool Married { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public DateTime JoinDate { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public long RefZipcodeId { get; set; }

        [Required]
        public string ContractStatus { get; set; }

        public List<ReqEmployeeFamilyObj> Families { get; set; }
    }
}