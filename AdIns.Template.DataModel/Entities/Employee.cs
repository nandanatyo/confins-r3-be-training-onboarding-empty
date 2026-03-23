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
    [Table("EMPLOYEE")]
    public class Employee : BaseEntity
    {
        //m-1 office x
        //1-m emp_tax_scheme x
        //m-1 ref_zipcode x
        //1-m employee_family x
        //1-m employee_history x

        public Employee()
        {
            this.Employee_EmpTaxSchemes = new HashSet<EmpTaxScheme>();
            this.Employee_EmployeeFamilies = new HashSet<EmployeeFamily>();
            this.Employee_EmployeeHistories = new HashSet<EmployeeHistory>();
        }

        [Column("EMPLOYEE_ID")]
        [Key]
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

        [InverseProperty(nameof(Office.Office_Employees))]
        [ForeignKey(nameof(OfficeId))]
        public virtual Office Employee_Office { get; set; }

        [InverseProperty(nameof(RefZipcode.RefZipcode_Employees))]
        [ForeignKey(nameof(RefZipcodeId))]
        public virtual RefZipcode Employee_RefZipcode { get; set; }

        [InverseProperty(nameof(EmpTaxScheme.EmpTaxScheme_Employee))]
        public virtual ICollection<EmpTaxScheme> Employee_EmpTaxSchemes { get; set; }

        [InverseProperty(nameof(EmployeeFamily.EmployeeFamily_Employee))]
        public virtual ICollection<EmployeeFamily> Employee_EmployeeFamilies { get; set; }

        [InverseProperty(nameof(EmployeeHistory.EmployeeHistory_Employee))]
        public virtual ICollection<EmployeeHistory> Employee_EmployeeHistories { get; set; }
    }
}