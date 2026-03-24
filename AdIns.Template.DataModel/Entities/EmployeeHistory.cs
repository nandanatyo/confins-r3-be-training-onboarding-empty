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
    [Table("EMPLOYEE_HISTORY")]
    public class EmployeeHistory : BaseEntity
    {
        [Key]
        [Column("EMPLOYEE_HISTORY_ID")]
        public long EmployeeHistoryId { get; set; }

        [Required]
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

        [StringLength(15)]
        [Column("EMPLOYEE_STATUS")]
        public string EmployeeStatus { get; set; }

        [StringLength(15)]
        [Column("CONTRACT_STATUS")]
        public string ContractStatus { get; set; }

        [StringLength(15)]
        [Column("ASSIGNED_STATUS")]
        public string AssignedStatus { get; set; }

        [Required]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        [Required]
        [Column("UPDATE_SEQ")]
        public int UpdateSeq { get; set; }

        // 🔗
        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee Employee { get; set; }
    }
}
