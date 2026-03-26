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
    public partial class EmployeeHistory: BaseEntity
    {
        [Key]
        [Column("EMPLOYEE_HISTORY_ID")]
        public long EmployeeHistoryId { get; set; }

        [Column("EMPLOYEE_ID")]
        [Required]
        public long EmployeeId { get; set; }

        [Column("EMPLOYEE_NAME")]
        [Required]
        [StringLength(100)]
        public string EmployeeName { get; set; }

        [Column("EMPLOYEE_CODE")]
        [Required]
        [StringLength(100)]
        public string EmployeeCode { get; set; }

        [Column("OFFICE_ID")]
        [AllowNull]
        public long? OfficeId { get; set; }

        [Column("KTP_NO")]
        [Required]
        [StringLength(20)]
        public string KtpNo { get; set; }

        [Column("GENDER")]
        [Required]
        [StringLength(1)]
        public string Gender { get; set; }

        [Column("IS_MARRIED")]
        [Required]
        public bool IsMarried { get; set; }

        [Column("JOIN_DT")]
        [Required]
        public DateTime JoinDt { get; set; }

        [Column("EMPLOYEE_ADDRESS")]
        [Required]
        [StringLength(200)]
        public string EmployeeAddress { get; set; }

        [Column("EMPLOYEE_PHONE_NUMBER")]
        [Required]
        [StringLength(15)]
        public string EmployeePhoneNumber { get; set; }

        [Column("EMPLOYEE_STATUS")]
        [AllowNull]
        [StringLength(15)]
        public string? EmployeeStatus { get; set; }

        [Column("CONTRACT_STATUS")]
        [AllowNull]
        [StringLength(15)]
        public string? ContractStatus { get; set; }

        [Column("ASSIGNED_STATUS")]
        [AllowNull]
        [StringLength(15)]
        public string? AssignedStatus { get; set; }

        [Column("REF_ZIPCODE_ID")]
        [Required]
        public long RefZipcodeId { get; set; }

        [Column("UPDATE_SEQ")]
        [Required]
        public int UpdateSeq { get; set; }

        // Inverse relationship EmployeeHistory - Employee
        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.EmployeeHistories))]
        public virtual Employee Employees { get; set; }

        



    }
}