using AdIns.DataModel;
using NPOI.POIFS.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST")]
    public partial class Cust : BaseEntity
    {
        //Relationship
        public Cust()
        {
           CustAddrs = new HashSet<CustAddr>();
        }
        //Entity
        [Key]
        [Column("CUST_ID")]

        public long Cust_ID { get; set; }

        [Column("REF_IDENTITY_TYPE_ID")]
        public long Ref_Identity_Type_Id { get; set; }

        [Column("BANK_NAME")]
        [Required]
        [StringLength(100)]
        public string BankName { get; set; }

        [Column("BANK_BRANCH")]
        [Required]
        [StringLength(50)]
        public string BankBranch { get; set; }

        [Column("BANK_ACCOUNT_NO")]
        [Required]
        [StringLength(10)]
        public string BankAccountNo { get; set; }

        [Column("CUST_FULL_NAME")]
        [Required] //Not Null
        [StringLength(100)]

        public string CustFullName { get; set; }

        [Column("DOB")]
        [Required]
        public DateTime Dob { get; set; }

        [Column("ID_NO")]
        [Required] //Not Null
        [StringLength(20)]

        public string IdNo { get; set; }

        [Column("GENDER")]
        [Required] //Not Null
        [StringLength(1)]

        public string Gender { get; set; }

        [Column("IS_MARRIED")]
        [Required] //Not Null

        public bool IsMarried { get; set; }

        //Inverse property

        [ForeignKey(nameof(Ref_Identity_Type_Id))]
        [InverseProperty(nameof(Ref_Identity_Type.Customers))]

        public virtual Ref_Identity_Type RefIdentityTypes { get; set; }

        [InverseProperty(nameof(CustAddr.Customers))]

        public virtual ICollection <CustAddr> CustAddrs { get; set; }
    }
}
