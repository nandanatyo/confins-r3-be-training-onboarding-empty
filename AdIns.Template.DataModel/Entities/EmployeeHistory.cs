using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("EMPLOYEE_HISTORY")]
    public class EmployeeHistory : BaseEntity
    {
        [Key]
        [Column("EMPLOYEE_HISTORY_ID")]
        public long EmployeeHistoryId { get; set; }

        [Required]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }

        [Required]
        [Column("EMPLOYEE_NAME")]
        [StringLength(100)]
        public string EmployeeName { get; set; }

        [Required]
        [Column("EMPLOYEE_CODE")]
        [StringLength(100)]
        public string EmployeeCode { get; set; }

        [Column("OFFICE_ID")]
        public long? OfficeId { get; set; }

        [Required]
        [Column("KTP_NO")]
        [StringLength(20)]
        public string KtpNo { get; set; }

        [Required]
        [Column("GENDER")]
        [StringLength(1)]
        public string Gender { get; set; }

        [Required]
        [Column("IS_MARRIED")]
        public bool IsMarried { get; set; }

        [Required]
        [Column("JOIN_DT")]
        public DateTime JoinDt { get; set; }

        [Required]
        [Column("EMPLOYEE_ADDRESS")]
        [StringLength(200)]
        public string EmployeeAddress { get; set; }

        [Required]
        [Column("EMPLOYEE_PHONE_NUMBER")]
        [StringLength(15)]
        public string EmployeePhoneNumber { get; set; }

        [Column("EMPLOYEE_STATUS")]
        [StringLength(15)]
        public string? EmployeeStatus { get; set; }

        [Column("CONTRACT_STATUS")]
        [StringLength(15)]
        public string? ContractStatus { get; set; }

        [Column("ASSIGNED_STATUS")]
        [StringLength(15)]
        public string? AssignedStatus { get; set; }

        [Column("REF_ZIPCODE_ID")]
        public long RefZipCodeId { get; set; }

        [Column("UPDATE_SEQ")]
        public int UpdateSeq { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee Employee { get; set; }

    }
}
