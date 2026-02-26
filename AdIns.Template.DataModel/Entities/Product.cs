using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    //1. Table Name
    [Table("PRODUCT")]
    public partial class Product : BaseEntity

    {
        //2. Relationship (Tidak Perlu Constructor)
        public Product()
        {
            Wishlists = new HashSet<Wishlist>();
        }
        //3. Entity
        [Key]
        [Column("PRODUCT_ID")]
        public long Product_Id { get; set; }

        [Column("PRODUCT_CODE")]
        [Required]
        [StringLength(20)]
        public string Product_Code { get; set; }

        [Column("PRODUCT_NAME")]
        [Required]
        [StringLength(100)]
        public string Product_Name { get; set; }

        [Column("STOCK")]
        [Required]
        public int Stock { get; set; }

        [Column("PRICE", TypeName ="decimal(17,2)")]
        [Required]
        public decimal Price { get; set; }

        [Column("CATEGORY_ID")]
        public long Category_Id { get; set; }


        //4. Inverse Property
        [ForeignKey(nameof(Category_Id))]
        [InverseProperty(nameof(Category.Products))]
        public virtual Category Categories { get; set; }

        [InverseProperty(nameof(Wishlist.Products))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }
    }
}
