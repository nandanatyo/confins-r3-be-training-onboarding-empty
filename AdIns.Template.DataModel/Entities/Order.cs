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
    //[Table("ORDER_H")]
    //public partial class OrderH : BaseEntity
    //{

    //    //Entity
    //    [Key]
    //    [Column("ORDER_H_ID")]

    //    public long Order_H_Id { get; set; }

    //    [Column("REF_ADDR_ID")]
    //    [Required]

    //    public long Ref_Addr_Id { get; set; }

    //    [Column("CUST_ID")]

    //    public long Cust_ID { get; set; }

    //    [Column("ADDRESS")]
    //    [Required]
    //    [StringLength(100)]

    //    public string Address { get; set; }

    //    //

    //    [ForeignKey(nameof(Ref_Addr_Id))]
    //    [InverseProperty(nameof(Ref_Addr.CustAddrs))]

    //    public virtual Ref_Addr RefAddrs { get; set; }

    //    [ForeignKey(nameof(Cust_ID))]
    //    [InverseProperty(nameof(Cust.CustAddrs))]

    //    public virtual Cust Customers { get; set; }

    //}
}
