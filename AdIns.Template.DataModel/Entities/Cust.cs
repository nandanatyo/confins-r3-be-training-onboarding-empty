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
            CustAddresses = new HashSet<CustAddr>();
            Cust_Wishlists = new HashSet<Wishlist>();
        }

        [Key]
        [Column("CUST_ID")]
        public long CustId { get; set; }

        [Column("CUST_FULL_NAME")]
        [Required]
        [StringLength(50)]
        public string CustName { get; set; }

        [Column("DOB")]
        [Required]
        public DateTime Dob { get; set; }

        [Column("ID_NO")]
        [Required]
        [StringLength(20)]
        public string IdNo { get; set; }

        [Column("GENDER")]
        [Required]
        [StringLength(1)]
        public string Gender { get; set; }

        [Column("IS_MARRIED")]
        [Required]
        public bool IsMarried { get; set; }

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
        [StringLength(50)]
        public long BankAccountNo { get; set; }

        [Column("REF_IDENTITY_TYPE_ID")]
        [Required]
        public long RefIdentityTypeId { get; set; }

        [ForeignKey(nameof(RefIdentityTypeId))]
        public virtual RefIdentityType RefIdentityType { get; set; }

        [InverseProperty(nameof(CustAddr.Customer))]
        public virtual ICollection<CustAddr> CustAddresses { get; set; }

        [InverseProperty(nameof(Wishlist.Customer))]
        public virtual ICollection<Wishlist> Cust_Wishlists { get; set; }
    }
}
