using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Response.Shipping;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class OrderDController : ControllerBase
    {
        public readonly IOrderDTrObService iOrderDTrObService;
        public readonly IOrderDTrService iOrderDTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;

        public OrderDController(IOrderDTrService iOrderDTrService, IOrderDTrObService iOrderDTrObService, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService)
        {
            this.iOrderDTrService = iOrderDTrService;
            this.iOrderDTrObService = iOrderDTrObService;
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListOrderDByCustId(ReqByIdObj req)
        {
            ResListOrderDObj response = iOrderDTrObService.GetListOrderDByCustId(req).Result;

            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            await iOrderDTrService.AddOrderHAndOrderD(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderAndProduct(ReqAddOrderAndProductObj request)
        {
            OrderH newOrder = await iOrderDTrService.AddOrderAndProduct(request);

            Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
            WorkflowParameter.Add("Order", new { OrderHId = newOrder.OrderHId });

            CreateInstanceModel createInstanceModel = new CreateInstanceModel()
            {
                ProcessKey = "OrderManagement",
                OfficeCode = "HO",
                RoleCode = "SUPUSR",
                TransactionNo = "Order_" + Guid.NewGuid().ToString(),
                WorkflowParameters = WorkflowParameter
            };

            await iNewWorkflowService.CreateWorkflow(createInstanceModel);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditOrderAndProduct(ReqAddOrderAndProductObj request)
        {
            await iOrderDTrService.EditOrderAndProduct(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateOrderNotesAndStat(ReqUpdateOrderNotesAndStatObj req)
        {
            await iOrderDTrService.UpdateOrderNotesAndStat(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ApproveShippingRequest(ReqApproveShippingRequestObj req)
        {
            RequestTaskModel requestTaskModel = new RequestTaskModel()
            {
                ProcessKey = "OrderManagement",
                TaskDefinitionKey = "ApproveShippingRequest",
                IncludeAssignedTasks = true
            };

            OrderH orderStat = new OrderH
            {
                OrderStat = req.IsApproved ? CommonConstant.ORD_STAT_DLO : CommonConstant.ORD_STAT_REJ
            };


            TaskModel SingleTask = await iNewWorkflowService.GetSingleTask(requestTaskModel);

            Dictionary<string, object> returnValues = new Dictionary<string, object>
            {
                { "isApproved", req.IsApproved },
                { "OrderStat", orderStat },
                { "Notes", req.Notes }
            };

            CompleteTaskModel orderComplete = new CompleteTaskModel
            {
                TaskId = SingleTask.Id,
                ReturnValue = CommonConstant.USER_TASK_DONE,
                AdditionalReturnValues = returnValues
            };

            await iNewWorkflowService.CompleteTask(orderComplete);

            return new JsonResult(new ResponseSuccessObj());
        }


        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> ShippingRequestRejected()
        //{
           
        //    ResShippingNotesAndOrderStatObj res = new ResShippingNotesAndOrderStatObj()
        //    {
        //        OrderStat = CommonConstant.ORD_STAT_REJ,
        //        Notes = CommonConstant.ORD_NOTES_REJ
        //    };

        //    return new JsonResult(res);
        //}


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResGetOrderByOrderHId response = iOrderDTrObService.GetOrderDetailsByOrderNo(req).Result;

            return new JsonResult(response);
        }
    }
}
