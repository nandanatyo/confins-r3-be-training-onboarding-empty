using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    //Table Name
    [Table("CATEGORY")]
    public partial class Category : BaseEntity
    {
        //Relationship
        //one to many product
        public Category() 
        {
            Products = new HashSet<Product>();
            ChildCategories = new HashSet<Category>();
        }

        //Entity
        [Key]
        [Column("CATEGORY_ID")]
        public long CategoryID { get; set; }

        [Column("CATEGORY_NAME")]
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [Column("IS_PARENT")]
        [Required]
        public bool IsParent { get; set; }

        [Column("PARENT_ID")]
        public long? ParentId { get; set; }

        //Inverse Property
        [InverseProperty(nameof(Product.Categories))]
        public virtual ICollection<Product> Products { get; set; }

        [ForeignKey(nameof(ParentId))]
        [InverseProperty(nameof(ChildCategories))]
        public virtual Category ParentCategories { get; set; }

        [InverseProperty(nameof(ParentCategories))]
        public virtual ICollection<Category> ChildCategories { get; set; }
    }
}
