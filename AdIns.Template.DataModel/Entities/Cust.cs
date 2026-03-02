using AdIns.DataModel;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CUST")]
    public partial class Cust : BaseEntity
    {
        //Relationship
        //1 to many -> CustAddress
        public Cust()
        {
            Addresses = new HashSet<CustAddr>();
            Wishlists = new HashSet<Wishlist>();
            Orders = new HashSet<OrderH>();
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
        public DateTime Dob { get; set; }

        [Column("BANK_NAME")]
        [Required]
        [StringLength(100)]
        public string BankName { get; set; }

        [Column("BANK_BRANCH")]
        [Required]
        [StringLength(100)]
        public string BankBranch { get; set; }

        [Column("BANK_ACCOUNT_NO")]
        [Required]
        [StringLength(100)]
        public string BankAccountNo { get; set; }

        [Column("REF_IDENTITY_TYPE_ID")]
        [Required]
        public long RefIdendityTypeId { get; set; }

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

        //inverse property
        [ForeignKey(nameof(RefIdendityTypeId))]
        [InverseProperty(nameof(RefIdendityType.Custs))]
        public virtual RefIdendityType RefIdendityTypes { get; set; }

        [InverseProperty(nameof(CustAddr.Custs))]
        public virtual ICollection<CustAddr> Addresses { get; set; }

        [InverseProperty(nameof(Wishlist.Custs))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }

        [InverseProperty(nameof(OrderH.Custs))]
        public virtual ICollection<OrderH> Orders { get; set; }
    }
}