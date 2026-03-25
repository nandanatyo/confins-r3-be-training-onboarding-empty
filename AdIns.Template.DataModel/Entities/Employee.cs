using AdIns.DataModel;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("EMPLOYEE")]
    public class Employee : BaseEntity
    {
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

        [Required]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipCodeId  { get; set; }

        [ForeignKey(nameof(OfficeId))]
        public virtual Office? Office { get; set; }

        [ForeignKey(nameof(RefZipCodeId))]
        public virtual RefZipCode RefZipCode { get; set; }

        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; } = new List<EmpTaxScheme>();

        public virtual ICollection<EmployeeFamily> EmployeeFamilies { get; set; } = new List<EmployeeFamily>();

        public virtual ICollection<EmployeeHistory> EmployeeHistories { get; set; } = new List<EmployeeHistory>();
    }
}
