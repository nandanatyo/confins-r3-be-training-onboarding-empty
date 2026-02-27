
using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    //table name
    [Table("CATEGORY")]
    public partial class Category : BaseEntity
    {
        //relationship
        //1 to many ke product
        public Category()
        {
            Products = new HashSet<Product>();
            ChildCategories = new HashSet<Category>();
        }

        //entity

        [Key]
        [Column("CATEGORY_ID")]
        public long CategoryId { get; set; }

        [Required]
        [Column("CATEGORY_NAME")]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [Required]
        [Column("IS_PARENT")]
        public bool IsParent { get; set; }

        [Column("PARENT_ID")]
        public long? ParentId { get; set; }


        //inverse  property
        [InverseProperty(nameof(Product.Categories))]
        public virtual ICollection<Product> Products
        {
            get;
            set; }

        [ForeignKey(nameof(ParentId))]
        [InverseProperty(nameof(ChildCategories))]
        public virtual Category ParentCategories {  get; set; }

        [InverseProperty(nameof(ParentCategories))]
        public virtual ICollection<Category> ChildCategories { get; set; }
    }
}
