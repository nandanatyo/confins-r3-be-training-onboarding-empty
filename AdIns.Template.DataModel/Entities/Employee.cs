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
        //constructor kalo ada 1 to many relation
        public Employee() {
            EmpTaxSchemes = new HashSet<EmpTaxScheme>();

            EmployeeHistorys = new HashSet<EmployeeHistory>();
            EmployeeFamilys = new HashSet<EmployeeFamily>();

        }

        //entity
        [Key]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }

        [Column("EMPLOYEE_NAME")]
        [StringLength(100)]
        [Required]
        public string EmployeeName { get; set; }

        [Column("EMPLOYEE_CODE")]
        [StringLength(100)]
        [Required]
        public string EmployeeCode { get; set; }

        //Foreign Key OFFICE
        [Column("OFFICE_ID")]
        public long? OfficeId { get; set; }

        [Column("KTP_NO")]
        [StringLength(20)]
        [Required]
        public string KtpNo { get; set; }

        [Column("GENDER")]
        [StringLength(1)]
        [Required]
        public string Gender { get; set; }

        [Column("IS_MARRIED")]
        [Required]
        public bool IsMarried { get; set; }

        [Column("JOIN_DT")]
        [Required]
        public DateTime JoinDt { get; set; }

        [Column("EMPLOYEE_ADDRESS")]
        [StringLength(200)]
        [Required]
        public string EmployeeAddress { get; set; }

        [Column("EMPLOYEE_PHONE_NUMBER")]
        [StringLength(15)]
        [Required]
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

        //Foreign Key REF_ZIPCODE
        [Column("REF_ZIPCODE_ID")]
        [Required]
        public long RefZipcodeId { get; set; }

        //inverse property
        [InverseProperty(nameof(EmpTaxScheme.Employees))]
        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; }

        [InverseProperty(nameof(EmployeeHistory.Employees))]
        public virtual ICollection<EmployeeHistory> EmployeeHistorys { get; set; }

        [InverseProperty(nameof(EmployeeFamily.Employees))]
        public virtual ICollection<EmployeeFamily> EmployeeFamilys { get; set; }

        // INVERSE TO OFFICE
        [ForeignKey(nameof(OfficeId))]
        [InverseProperty(nameof(Office.Employees))]
        public virtual Office Offices { get; set; }

        //INVERSE TO REF_ZIPCODE
        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.Employees))]
        public virtual RefZipcode RefZipcodes { get; set; }
    }
}
