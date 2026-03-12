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
    public partial class Cust: BaseEntity
    {
        // Relationship

        public Cust()
        {
            CustAddrs = new HashSet<CustAddr>();
            Wishlists = new HashSet<Wishlist>();
        }
        // Entity

        [Key]
        [Column("CUST_ID")]

        public long CustId { get; set; }

        [Column("CUST_FULL_NAME")]
        [Required]
        [StringLength(100)]

        public string CustFullName { get; set; }

        [Column("DOB")]
        [Required]

        public DateTime Dob {  get; set; }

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

        public bool IsMarried {  get; set; }

        [Column("REF_IDENTITY_TYPE_ID")]
        [Required]

        public long RefIdentityTypeId { get; set; }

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

        [InverseProperty(nameof(CustAddr.Custs))]

        public virtual ICollection<CustAddr> CustAddrs { get; set; }

        // inverse property
        [ForeignKey(nameof(RefIdentityTypeId))]
        [InverseProperty(nameof(RefIdentityType.Customers))]
        public virtual RefIdentityType RefIdentityTypes { get; set; }

        [InverseProperty(nameof(CustAddr.Custs))]
        public virtual ICollection<CustAddr> CustAddrs { get; set; }

        [InverseProperty(nameof(Wishlist.Custs))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }
    }

}

