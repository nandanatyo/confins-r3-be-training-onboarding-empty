using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("EMPLOYEE_HISTORY")]
    public class EmployeeHistory : BaseEntity
    {
        //m-1 employee x

        [Column("EMPLOYEE_HISTORY_ID")]
        [Key]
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
        public char Gender { get; set; }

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

        [InverseProperty(nameof(Employee.Employee_EmployeeHistories))]
        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee EmployeeHistory_Employee { get; set; }
    }
}