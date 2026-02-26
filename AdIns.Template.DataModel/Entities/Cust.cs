using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST")]
    public partial class Cust : BaseEntity
    {
        // m-1 ref_identity_type
        // 1-m cust_addr
        // 1-m wishlist
        // 1-m order_h ignore
        public Cust()
        {
            CustAddrs = new HashSet<CustAddr>();
            Wishlists = new HashSet<Wishlist>();
        }

        [Column("CUST_ID")]
        [Key]
        public long CustId { get; set; }

        [Column("CUST_FULL_NAME")]
        [Required]
        [StringLength(100)]
        public string CustFullName { get; set; }

        [Column("DOB")]
        [Required]
        public DateTime Dob { get; set; }

        [Column("BANK_NAME")]
        [Required]
        [StringLength(50)]
        public string BankName { get; set; }

        [Column("BANK_BRANCH")]
        [Required]
        [StringLength(50)]
        public string BankBranch { get; set; }

        [Column("BANK_ACCOUNT_NO")]
        [Required]
        [StringLength(10)]
        public string BankAccountNo { get; set; }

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

        [Column("REF_IDENTITY_TYPE_ID")]
        [Required]
        public long RefIdentityTypeId { get; set; }

        [InverseProperty(nameof(Entities.RefIdentityType.Custs))]
        [ForeignKey(nameof(RefIdentityTypeId))]
        public virtual RefIdentityType RefIdentityType { get; set; }

        [InverseProperty(nameof(CustAddr.Customer))]
        public virtual ICollection<CustAddr> CustAddrs { get; set; }

        [InverseProperty(nameof(Wishlist.Customer))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }
    }
}
