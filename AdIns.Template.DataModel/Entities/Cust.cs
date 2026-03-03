using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST")]
    public class Cust : BaseEntity
    {
        public Cust()
        {
            CustAddrs = new HashSet<CustAddr>();
            Wishlists = new HashSet<Wishlist>();
        }

        [Key]
        [Column("CUST_ID")]
        public long CustId { get; set; }

        [Required]
        [Column("CUST_FULL_NAME")]
        [StringLength(100)]
        public string CustFullName { get; set; }

        [Required]
        [Column("DOB")]
        public DateTime Dob { get; set; }

        [Required]
        [Column("ID_NO")]
        [StringLength(20)]
        public string IdNo { get; set; }

        [Required]
        [Column("GENDER")]
        [StringLength(1)]
        public string Gender { get; set; }

        [Required]
        [Column("IS_MARRIED")]
        public bool IsMarried { get; set; }

        [Column("REFF_IDENTITY_TYPE_ID")]
        [Required]
        public long RefIdentityTypeId { get; set; }

        [ForeignKey(nameof(RefIdentityTypeId))]
        [InverseProperty(nameof(RefIdentityType.Custs))]
        public virtual RefIdentityType ReffIndentityTypes { get; set; }

        public virtual ICollection<CustAddr> CustAddrs
        {
            get;
            set;
        }
        public virtual ICollection<Wishlist> Wishlists { get; set; }

        [Required]
        [Column("BANK_NAME")]
        [StringLength(50)]
        public string BankName { get; set; }

        [Required]
        [Column("BANK_BRANCH")]
        [StringLength(50)]
        public string BankBranch{ get; set; }

        [Required]
        [Column("BANK_ACCOUNT_NO")]
        [StringLength(10)]
        public string BankAccountNo { get; set; }


    }
}

