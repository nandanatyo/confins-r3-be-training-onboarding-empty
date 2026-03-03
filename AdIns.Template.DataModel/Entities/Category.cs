using AdIns.DataModel;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CATEGORY")]
    public partial class Category : BaseEntity
    {
        // Fill sesuai ERD
        // Relationship dan inverse property sesuai dengan relation dengan table lain, entity adalah kolom-kolom yang diperlukan

        // Relationship
        // One to many -> Product, membuat constructor dan inverse property set as ICollection
        public Category()
        {
            Products = new HashSet<Product>();
            ChildCategories = new HashSet<Category>();
        }

        // Entity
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

        // Inverse property
        [InverseProperty(nameof(Product.Categories))]
        public virtual ICollection<Product> Products { get; set; }

        // Self referencing
        [ForeignKey(nameof(ParentId))]
        [InverseProperty(nameof(ChildCategories))]
        public virtual Category ParentCategories { get; set; }

        [InverseProperty(nameof(ParentCategories))]
        public virtual  ICollection<Category> ChildCategories { get; set; }
    }
}