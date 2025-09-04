using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.CustomObj.Workflow.V2;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Prototype.BusinessService.Journal;
using AdIns.Prototype.DTO.CustomObj.Journal;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.RefAddr;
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
using NPOI.SS.Formula.Functions;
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
        public readonly IOrderHTrObService iOrderHTrObService;
        public readonly IOrderDTrService iOrderDTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;
        private readonly JournalTrService journalTrService;

        public OrderDController(IOrderDTrService iOrderDTrService, IOrderDTrObService iOrderDTrObService, IOrderHTrObService iOrderHTrObService, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService, JournalTrService journalTrService)
        {
            this.iOrderDTrService = iOrderDTrService;
            this.iOrderDTrObService = iOrderDTrObService;
            this.iOrderHTrObService = iOrderHTrObService;
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
            this.journalTrService = journalTrService;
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
                ProcessKey = CommonConstant.PROCESS_KEY_CHECK_PRODUCT_STOCK,
                OfficeCode = "HO",
                RoleCode = "SUPUSR",
                TransactionNo = newOrder.OrderNo,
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
                ProcessKey = CommonConstant.PROCESS_KEY_ORDER_MANAGEMENT,
                TaskDefinitionKey = CommonConstant.TASK_DEFINITION_KEY_APPROVE_SHIPPING,
                IncludeAssignedTasks = true
            };
            
            OrderH order = new OrderH
            {
                OrderStat = req.IsApproved ? CommonConstant.ORD_STAT_ORDER_DELIVERED : CommonConstant.ORD_STAT_REJECTED,
                Notes = req.IsApproved ? CommonConstant.ORD_NOTES_ORDER_DELIVERED : req.Notes
            };


            TaskModel SingleTask = await iNewWorkflowService.GetSingleTask(requestTaskModel);

            Dictionary<string, object> returnValues = new Dictionary<string, object>
            {
                { "isApproved", req.IsApproved },
                { "OrderStat", order.OrderStat },
                { "Notes", order.Notes }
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


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateOrderNotesAndStatRFA(ReqByIdObj req)
        {
            await iOrderDTrService.UpdateOrderNotesAndStatRFA(req);

            return new JsonResult(new ResponseSuccessObj());
        }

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

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> CheckStockProductWf(ReqByOrderNoObj request)
        {
            OrderH orderH = await iOrderHTrObService.GetOrder_HByOrder_No(request);

            Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
            WorkflowParameter.Add("OrderHId", orderH.OrderHId);


            CreateInstanceModel createInstanceModel = new CreateInstanceModel()
            {
                ProcessKey = CommonConstant.PROCESS_KEY_CHECK_STOCK_PRODUCT,
                OfficeCode = "HO",
                RoleCode = "SUPUSR",
                TransactionNo = Guid.NewGuid().ToString(),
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
        public async Task<JsonResult> AddOrderFood(ReqOrderFoodObj req)
        {
            await iOrderDTrService.AddOrderFood(req);

            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderDrink(ReqOrderDrinkObj req)
        {
            await iOrderDTrService.AddOrderDrink(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderConsumablesWf(ReqOrderConsumablesObj request)
        {

            Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
            WorkflowParameter.Add("CustName", request.CustName);
            WorkflowParameter.Add("FoodName", request.FoodName);
            WorkflowParameter.Add("DrinkName", request.DrinkName);
            WorkflowParameter.Add("IsFood", request.IsFood);
            WorkflowParameter.Add("IsDrink", request.IsDrink);

            CreateInstanceModel createInstanceModel = new CreateInstanceModel()
            {
                ProcessKey = CommonConstant.PROCESS_KEY_ADD_FOOD_AND_BEVERAGE_ORDER,
                OfficeCode = "HO",
                RoleCode = "SUPUSR",
                TransactionNo = Guid.NewGuid().ToString(),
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
        public async Task<JsonResult> AddOrder(ReqAddEditOrderObj req)
        {
            await iOrderDTrService.AddOrder(req);

            return new JsonResult(new ResponseSuccessObj());
        }
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderHAndOrderDs(ReqAddEditOrderObj req)
        {
            await iOrderDTrService.AddOrderHAndOrderD(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> TestGenerateJournalDummy(BaseRequestObj baseRequestObj)
        {
            ModelJournalObj journalObj = await iOrderDTrService.DummyCreateJournalDisb();

            await journalTrService.SendJournalDataToFOU(journalObj);

            return new JsonResult(new BaseResponseObj() { Message = $"Success Create Journal: {journalObj.jrNo}" });
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GenerateJournalDSPDummy(BaseRequestObj baseRequestObj)
        {
            ModelJournalObj journalObj = await iOrderDTrService.GenerateJournalDSPDummy();

            await journalTrService.SendJournalDataToFOU(journalObj);

            return new JsonResult(new BaseResponseObj() { Message = $"Success Create Journal: {journalObj.jrNo}" });
        }

    }
}
