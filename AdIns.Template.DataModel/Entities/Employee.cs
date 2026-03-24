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
    public class Employee : BaseEntity
    {
        public Employee()
        {
            EmployeeFamilies = new HashSet<EmployeeFamily>();
            EmployeeHistories = new HashSet<EmployeeHistory>();
            EmpTaxSchemes = new HashSet<EmpTaxScheme>();
        }

        [Key]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }

        [Required, StringLength(100)]
        [Column("EMPLOYEE_NAME")]
        public string EmployeeName { get; set; }

        [Required, StringLength(18)]
        [Column("EMPLOYEE_CODE")]
        public string EmployeeCode { get; set; }

        [Required]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }

        [StringLength(20)]
        [Column("KTP_NO")]
        public string KtpNo { get; set; }

        [Required, StringLength(1)]
        [Column("GENDER")]
        public string Gender { get; set; }

        [Required]
        [Column("IS_MARRIED")]
        public bool IsMarried { get; set; }

        [Required]
        [Column("JOIN_DT")]
        public DateTime JoinDt { get; set; }

        [Required, StringLength(200)]
        [Column("EMPLOYEE_ADDRESS")]
        public string EmployeeAddress { get; set; }

        [Required, StringLength(15)]
        [Column("EMPLOYEE_PHONE_NUMBER")]
        public string EmployeePhoneNumber { get; set; }

        [Column("EMPLOYEE_STATUS")]
        public EmployeeStatus EmployeeStatus { get; set; }

        [Column("CONTRACT_STATUS")]
        public ContractStatus ContractStatus { get; set; }

        [Column("ASSIGNED_STATUS")]
        public AssignedStatus AssignedStatus { get; set; }

        [Required]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        // 🔗 Navigation
        [ForeignKey(nameof(OfficeId))]
        public virtual Office Office { get; set; }

        [ForeignKey(nameof(RefZipcodeId))]
        public virtual RefZipcode RefZipcode { get; set; }

        public virtual ICollection<EmployeeFamily> EmployeeFamilies { get; set; }
        public virtual ICollection<EmployeeHistory> EmployeeHistories { get; set; }
        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; }
    }
}
