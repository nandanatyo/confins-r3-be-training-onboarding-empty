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
    [Table("EMPLOYEE")]
    public partial class Employee : BaseEntity
    {
        // Relationship
        public Employee()
        {
            EmployeeFamilies = new HashSet<EmployeeFamily>();
            EmployeeHistories = new HashSet<EmployeeHistory>();
            EmpTaxSchemes = new HashSet<EmpTaxScheme>();
        }


        // Entity
        [Key]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }


        [Column("EMPLOYEE_NAME")]
        [Required, StringLength(100)]
        public string EmployeeName { get; set; }


        [Column("EMPLOYEE_CODE")]
        [Required, StringLength(100)]
        public string EmployeeCode { get; set; }


        [Column("OFFICE_ID")]
        public long? OfficeId { get; set; }
        [ForeignKey(nameof(OfficeId))]


        [Column("KTP_NO")]
        [Required, StringLength(20)]
        public string KtpNo { get; set; }


        [Column("GENDER")]
        [Required, StringLength(1)]
        public string Gender { get; set; }


        [Column("IS_MARRIED")]
        [Required]
        public bool IsMarried { get; set; }


        [Column("JOIN_DT")]
        [Required]
        public DateTime JoinDt { get; set; }


        [Column("EMPLOYEE_ADDRESS")]
        [Required, StringLength(200)]
        public string EmployeeAddress { get; set; }


        [Column("EMPLOYEE_PHONE_NUMBER")]
        [Required, StringLength(15)]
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
        [Required]
        public long RefZipcodeId { get; set; }
        [ForeignKey(nameof(RefZipcodeId))]


        // Inverse Property
        // one end
        [InverseProperty(nameof(EmployeeFamily.Employees))]
        public virtual ICollection<EmployeeFamily> EmployeeFamilies { get; set; }


        [InverseProperty(nameof(EmployeeHistory.Employees))]
        public virtual ICollection<EmployeeHistory> EmployeeHistories { get; set; }


        [InverseProperty(nameof(EmpTaxScheme.Employees))]
        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; }



        // many end
        [InverseProperty(nameof(RefZipcode.Employees))]
        public virtual RefZipcode RefZipcodes { get; set; }


        [InverseProperty(nameof(Office.Employees))]
        public virtual Office Offices { get; set; }
    }
}
