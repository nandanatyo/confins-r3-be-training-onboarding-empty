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
    // 1. Table Name
    [Table("CATEGORY")]
    public partial class Category : BaseEntity
    {
        // 2. Relationship = 1 to many ke Product
            public Category()
            {
                Products = new HashSet<Product>();
                ChildCategories = new HashSet<Category>();
            }
        // 3. Entity
        [Key]
        [Column("CATEGORY_ID")]
        public long Category_Id { get; set; }

        [Column("CATEGORY_NAME")]
        [Required]
        [StringLength(100)]
        public string Category_Name { get; set; }

        [Column("IS_PARENT")]
        [Required]
        [StringLength(1)]
        public string Is_Parent { get; set; }

        [Column("PARENT_ID")]
        public long Parent_Id { get; set; }

        // 4. Inverse Property
        [InverseProperty(nameof(Product.Categories))]
        public virtual ICollection<Product> Products { get; set; }

        [ForeignKey(nameof(Parent_Id))]
        [InverseProperty(nameof(ChildCategories))]
        public virtual Category ParentCategories { get; set; }

        [InverseProperty(nameof(ParentCategories))]
        public virtual ICollection<Category> ChildCategories { get; set; }
    }
}
