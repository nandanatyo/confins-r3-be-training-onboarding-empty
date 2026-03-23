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
    [Table("EMPLOYEE")]
    public partial class Employee : BaseEntity
    {
        public Employee()
        {
            Employee_EmployeeFamily = new HashSet<EmployeeFamily>();
            Employee_EmployeeHistory = new HashSet<EmployeeHistory>();
            Employee_EmpTaxScheme = new HashSet<EmpTaxScheme>();
        }

        [Key]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }

        [InverseProperty(nameof(EmployeeFamily.EmployeeFamily_Employee))]
        public virtual ICollection<EmployeeFamily> Employee_EmployeeFamily { get; set; }

        [InverseProperty(nameof(EmployeeHistory.EmployeeHistory_Employee))]
        public virtual ICollection<EmployeeHistory> Employee_EmployeeHistory { get; set; }

        [InverseProperty(nameof(EmpTaxScheme.EmpTaxScheme_Employee))]
        public virtual ICollection<EmpTaxScheme> Employee_EmpTaxScheme { get; set; }


        [Required]
        [Column("EMPLOYEE_NAME")]
        [StringLength(100)]
        public string EmployeeName { get; set; }

        [Required]
        [Column("EMPLOYEE_CODE")]
        [StringLength(100)]
        public string EmployeeCode { get; set; }

        [AllowNull]
        [Column("OFFICE_ID")]
        public long? OfficeId { get; set; }
        [ForeignKey(nameof(OfficeId))]
        [InverseProperty(nameof(Office.Office_Employee))]
        public virtual Office Employee_Office { get; set; }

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

        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.RefZipcode_Employee))]
        public virtual RefZipcode Employee_RefZipcode { get; set; }
    }
}
