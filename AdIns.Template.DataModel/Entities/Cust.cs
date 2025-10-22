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
            Cust_Addrs = new HashSet<CustAddr>();
            Cust_Orders_H = new HashSet<OrderH>();
            Cust_CustDiscount = new HashSet<CustDiscount>(); 
            Cust_Reseller = new HashSet<Reseller>();
        }

        //Entity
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

        [Column("BANK_NAME")]
        [Required, StringLength(50)]
        public string BankName { get; set; }

        [Column("BANK_BRANCH")]
        [Required, StringLength(50)]
        public string BankBranch { get; set; }

        [Column("BANK_ACCOUNT_NO")]
        [Required, StringLength(10)]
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
        public Boolean IsMarried { get; set; }

        [Column("REF_IDENTITY_TYPE_ID")]
        [Required]
        public long RefIdentityTypeId { get; set; }

        [ForeignKey(nameof(RefIdentityTypeId))]

        //ERD
        [InverseProperty(nameof(RefIdentityType.Cust_Ref_Identity_Type))]
        public virtual RefIdentityType Ref_Identity_Types { get; set; }


        [InverseProperty(nameof(CustAddr.Custs))]
        public virtual ICollection<CustAddr> Cust_Addrs { get; set; }


        [InverseProperty(nameof(OrderH.Order_H_Custs))]
        public virtual ICollection<OrderH> Cust_Orders_H { get; set; }

        [InverseProperty(nameof(Wishlist.Wishlist_Custs))]
        public virtual ICollection<Wishlist> Cust_Wishlists { get; set; }

        [InverseProperty(nameof(CustDiscount.CustDiscount_Cust))]
        public virtual ICollection<CustDiscount> Cust_CustDiscount { get; set; }

        [InverseProperty(nameof(Reseller.Reseller_Cust))]
        public virtual ICollection<Reseller> Cust_Reseller { get; set; }
    }
}
