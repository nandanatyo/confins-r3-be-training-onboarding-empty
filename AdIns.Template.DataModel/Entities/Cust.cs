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
    [Table("CUST")]
    public partial class Cust : BaseEntity
    {
        public Cust()
        {
            OrderH_CustId = new HashSet<OrderH>();
            Cust_CustAddr = new HashSet<CustAddr>();
        }

        [Key]
        [Column("CUST_ID")]
        public long CustId { get; set; }

        [Column("CUST_FULL_NAME")]
        [Required,StringLength(100)]
        public string CustFullName { get; set; }

        [Column("DOB")]
        [Required]
        public DateTime Dob { get; set; }

        [Column("BANK_NAME")]
        [Required,StringLength(50)]
        public string BankName { get; set; }

        [Column("BANK_BRANCH")]
        [Required,StringLength(50)]
        public string BankBranch { get; set; }

        [Column("BANK_ACCOUNT_NO")]
        [Required,StringLength(10)]
        public string BankAccountNo { get; set; }

        [Column("ID_NO")]
        [Required,StringLength(20)]
        public string Id_No { get; set; }

        [Column("GENDER")]
        [Required,StringLength(1)]
        public string Gender { get; set; }

        [Column("IS_MARRIED")]
        [Required,StringLength(1)]
        public string IsMarried { get; set; }

        [Column("REF_IDENTITY_TYPE_ID")]
        [Required]
        public long RefIdentityTypeId { get; set; }
        [ForeignKey(nameof(RefIdentityTypeId))]
        [InverseProperty(nameof(RefIdentityType.Cust_RefIdentityType))]
        public virtual RefIdentityType RefIdentityType_Cust { get; set; }




        //inverst OrderH Cust
        [InverseProperty(nameof(OrderH.OrderH_Custs))]
        public virtual ICollection<OrderH> OrderH_CustId { get; set; }

        // inverse CustAddr Cust
        [InverseProperty(nameof(CustAddr.CustAddr_Cust))]
        public virtual ICollection<CustAddr> Cust_CustAddr { get; set; }

    }
}
