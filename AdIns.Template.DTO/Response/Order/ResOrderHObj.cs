using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Order
{
    public class ResOrderHObj : BaseResponseObj
    {
        public long OrderHId { get; set; }
        public long CustId { get; set; }
        public string OrderNo { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
    }
}
