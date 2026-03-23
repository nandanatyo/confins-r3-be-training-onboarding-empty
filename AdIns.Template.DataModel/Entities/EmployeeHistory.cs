using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("EMPLOYEE_HISTORY")]
    public partial class EmployeeHistory : BaseEntity
    {
        [Key]
        [Column("EMPLOYEE_HISTORY_ID")]
        public long EmployeeHistoryId { get; set; }

        [Required]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.Employee_EmployeeHistory))]
        public virtual Employee EmployeeHistory_Employee { get; set; }

        [Required]
        [Column("EMPLOYEE_NAME")]
        [StringLength(100)]
        public string EmployeeName { get; set; }

        [Required]
        [Column("EMPLOYEE_CODE")]
        [StringLength(100)]
        public string EmployeeCode { get; set; }

        [Required]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }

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

        [AllowNull]
        [Column("EMPLOYEE_STATUS")]
        [StringLength(15)]
        public string? EmployeeStatus { get; set; }

        [AllowNull]
        [Column("CONTRACT_STATUS")]
        [StringLength(15)]
        public string? ContractStatus { get; set; }

        [AllowNull]
        [Column("ASSIGNED_STATUS")]
        [StringLength(15)]
        public string? AssignedStatus { get; set; }

        [Required]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        [Required]
        [Column("UPDATE_SEQ")]
        public int UpdateSeq { get; set; }
    }
}
