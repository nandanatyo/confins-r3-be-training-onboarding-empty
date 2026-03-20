using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers

{

    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]

    public class HouseKeeping : Controller

    {
        private readonly NewWorkflowService iNewWorkflowService;

        public HouseKeeping(NewWorkflowService iNewWorkflowService)

        {
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddHouseKeepingForCamunda(ReqAddHouseKeepingObj req)

        {

            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();

                WorkflowParameter.Add("reservationIdNo", req.reservationIdNo);
                WorkflowParameter.Add("checkInDt", req.checkInDt);
                WorkflowParameter.Add("roomNo", req.roomNo);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {

                    ProcessKey = "HouseKeepingTask_Juen",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter

                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new

                {
                    Success = true,
                    Message = "HouseKeeping added successfully",
                    Data = req
                })

                {
                    StatusCode = 200
                };

            }
            catch (Exception ex)
            {

                return new JsonResult(new
                {
                    Success = false,
                    Message = "An error occurred while processing the order.",
                    Error = ex.Message
                })

                {
                    StatusCode = 500
                };

            }

        }

    }

}

