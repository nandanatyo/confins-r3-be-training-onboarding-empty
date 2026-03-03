using AdIns.DataModel;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST")]
    public partial class Cust : BaseEntity
    {
        // Fill sesuai ERD
        // Relationship dan inverse property sesuai dengan relation dengan table lain, entity adalah kolom-kolom yang diperlukan

        // Relationship
        public Cust()
        {
            CustAddress = new HashSet<CustAddr>();
            Wishlists = new HashSet<Wishlist>();
        }

        // Entity
        [Key]
        [Column("CUST_ID")]
        public long CustId { get; set; }

        [Column("CUST_FULL_NAME")]
        [Required, StringLength(100)]
        public string CustFulLname { get; set; }

        [Column("DOB")]
        [Required]
        public DateTime Dob { get; set; }

        [Column("REF_IDENTITY_TYPE_ID")]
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

        [Column("ID_NO")]
        [Required, StringLength(20)]
        public string IdNo { get; set; }

        [Column("GENDER")]
        [Required, StringLength(1)]
        public string Gender { get; set; }

        [Column("IS_MARRIED")]
        [Required]
        public bool IsMarried { get; set; }

        // Inverse property
        [InverseProperty(nameof(CustAddr.Customer))]
        public virtual ICollection<CustAddr> CustAddress { get; set; }

        [InverseProperty(nameof(OrderH.Customer))]
        public virtual ICollection<OrderH> OrderHeader { get; set; }

        [InverseProperty(nameof(Wishlist.Customer))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }

        [ForeignKey(nameof(RefIdentityTypeId))]
        [InverseProperty(nameof(RefIdentityType.Customer))]
        public virtual RefIdentityType RefIdentityTypes { get; set; }
    }
}