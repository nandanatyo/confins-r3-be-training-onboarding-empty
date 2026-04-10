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
    [Table("CATEGORY")]
    public partial class Category : BaseEntity
    {
        public Category()
        {
            Products = new HashSet<Product>();
            ChildrenCateogries = new HashSet<Category>();
        }
        [Key]
        [Column("CATEGORY_ID")]
        public long CategoryId { get; set; }

        [Column("CATEGORY_NAME")]
        [Required, StringLength(100)]
        public string CategoryName { get; set; }

        [Column("IS_PARENT")]
        [Required]
        public bool IsParent { get; set; }

        [Column("PARENT_ID")]
        public long? ParentId { get; set; }

        // Parent navigation
        [ForeignKey(nameof(ParentId))]
        [InverseProperty(nameof(ChildrenCateogries))]
        public virtual Category ParentCategory { get; set; }

        // Children navigation
        [InverseProperty(nameof(ParentCategory))]
        public virtual ICollection<Category> ChildrenCateogries { get; set; }

        //InverseProperty category --> Product
        [InverseProperty(nameof(Product.Categories))]
        public virtual ICollection<Product> Products { get; set; }
    }
}
