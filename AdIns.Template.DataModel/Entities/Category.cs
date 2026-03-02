using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AdIns.DataModel;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CATEGORY")]
    public partial class Category : BaseEntity
    {
        // 1-m product
        public Category()
        {
            Products = new HashSet<Product>();
            ChildCategories = new HashSet<Category>();
        }

        [Column("CATEGORY_ID")]
        [Key]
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

        [InverseProperty (nameof(Product.Category))]
        public virtual ICollection<Product> Products { get; set;}

        [InverseProperty(nameof(ChildCategories))]
        [ForeignKey(nameof(ParentId))]
        public virtual Category ParentCategory { get; set; }

        [InverseProperty(nameof(ParentCategory))]
        public virtual ICollection<Category> ChildCategories { get; set; }
    }
}
