using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Product;
using System.Collections.Generic;

public class ResListProductByCategoryID : BaseResponseObj
{
    public List<ResProductObj> ListProductByCategoryIdObj { get; set; }
}