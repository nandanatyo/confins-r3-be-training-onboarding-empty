using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel
{
    [Table("EMPLOYEE")]
    public partial class Employee : BaseEntity
    {
        public Employee()
        {
            EmployeeFamilies = new HashSet<EmployeeFamily>();
            EmployeeHistories = new HashSet<EmployeeHistory>();
            EmployeeTaxSchemes = new HashSet<EmpTaxScheme>();
        }

        [Key]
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
        public DateTime JoinDate { get; set; }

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
        public string EmployeeStatus { get; set; }

        [Column("CONTRACT_STATUS")]
        [StringLength(15)]
        public string ContractStatus { get; set; }

        [Column("ASSIGNED_STATUS")]
        [StringLength(15)]
        public string AssignedStatus { get; set; }

        [Required]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        // Relationship
        [ForeignKey(nameof(OfficeId))]
        [InverseProperty(nameof(Office.Employees))]
        public virtual Office Offices { get; set; }

        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.Employees))]
        public virtual RefZipcode RefZipcodes { get; set; }

        [InverseProperty(nameof(EmployeeFamily.Employees))]
        public virtual ICollection<EmployeeFamily> EmployeeFamilies { get; set; }

        [InverseProperty(nameof(EmployeeHistory.Employees))]
        public virtual ICollection<EmployeeHistory> EmployeeHistories { get; set; }

        [InverseProperty(nameof(EmpTaxScheme.Employees))]
        public virtual ICollection<EmpTaxScheme> EmployeeTaxSchemes { get; set; }
    }
}