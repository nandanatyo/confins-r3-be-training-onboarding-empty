using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using DocumentFormat.OpenXml.Office.Drawing;

namespace AdIns.Template.DataModel.Entities
{
    [Table("EMPLOYEE")]
    public partial class Employee: BaseEntity
    {
        // Relationship
        public Employee()
        {
            Employee_EmployeeFamily = new HashSet<EmployeeFamily>();
            Employee_EmployeeHistory = new HashSet<EmployeeHistory>();
            Employee_EmpTaxScheme = new HashSet<EmpTaxScheme>();
        }

        // Entity
        [Key]
        [Column("EMPLOYEE_ID")]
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
        [StringLength(15)]
        [AllowNull]
        public string EmployeeStatus { get; set; }

        [Column("CONTRACT_STATUS")]
        [StringLength(15)]
        [AllowNull]
        public string ContractStatus { get; set; }

        [Column("ASSIGNED_STATUS")]
        [StringLength(15)]
        [AllowNull]
        public string AssignedStatus { get; set; }

        [Column("REF_ZIPCODE_ID")]
        [Required]
        public long RefZipcodeId { get; set; }
        // Inverse Property

        [InverseProperty(nameof(EmployeeFamily.EmployeeFamily_Employee))]
        public virtual ICollection<EmployeeFamily> Employee_EmployeeFamily {  get; set; }

        [InverseProperty(nameof(EmployeeHistory.EmployeeHistory_Employee))]
        public virtual ICollection<EmployeeHistory> Employee_EmployeeHistory { get; set; }

        [ForeignKey(nameof(OfficeId))]
        [InverseProperty(nameof(Office.Office_Employee))]
        public virtual Office Employee_Office { get; set; }

        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.RefZipcode_Employee))]
        public virtual RefZipcode Employee_RefZipcode { get; set; }

        [InverseProperty(nameof(EmpTaxScheme.EmpTaxScheme_Employee))]
        public virtual ICollection<EmpTaxScheme> Employee_EmpTaxScheme { get; set; }
    }
}
