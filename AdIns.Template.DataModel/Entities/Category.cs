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
        public long CategoryId { get; set; }

        [Column("CATEGORY_NAME")]
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [Column("IS_PARENT")]
        [Required]
        public bool IsParent { get; set; }

        [Column("PARENT_ID")]
        public long? ParentId { get; set; }

        // 4. Inverse Property
        [InverseProperty(nameof(Product.Categories))]
        public virtual ICollection<Product> Products { get; set; }

        [ForeignKey(nameof(ParentId))]
        [InverseProperty(nameof(ChildCategories))]
        public virtual Category ParentCategories { get; set; }

        [InverseProperty(nameof(ParentCategories))]
        public virtual ICollection<Category> ChildCategories { get; set; }
    }
}
