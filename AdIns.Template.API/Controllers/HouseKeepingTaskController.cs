using AdIns.Core.Filter;

using AdIns.DataModel.Workflow.NewModel;

using AdIns.Foundation.Common;

using AdIns.Foundation.DTO.Request.RefEmp;

using AdIns.Template.DTO.Request.HouseKeepingTask;

using AdIns.Template.DTO.Response.Generic;

using AdIns.Template.Interface.TransactionObjectService;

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

    public class HouseKeepingTaskController : ControllerBase

    {

        private readonly NewWorkflowService iNewWorkflowService;

        public HouseKeepingTaskController(NewWorkflowService iNewWorkflowService)

        {

            this.iNewWorkflowService = iNewWorkflowService;

        }


        [Route("[action]")]

        [HttpPost]

        [ValidateDTO]

        [MapToApiVersion("1")]

        [AllowAnonymous]

        public async Task<JsonResult> AddHouseKeepingTaskForCamunda(ReqAddHouseKeepingTaskObj request)

        {

            try

            {

                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();

                WorkflowParameter.Add("ReservationIdNo", request.ReservationIdNo);

                WorkflowParameter.Add("RoomNo", request.RoomNo);

                WorkflowParameter.Add("CheckInDt", request.CheckInDt);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()

                { // ntar pake constant ya, jangan di hardcode

                    ProcessKey = "HouseKeepingTask_JustinCl",

                    OfficeCode = "HO",

                    RoleCode = "SUPUSR",

                    TransactionNo = System.Guid.NewGuid().ToString(),

                    WorkflowParameters = WorkflowParameter

                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                // tinggal di import aja si ini brok

                return new JsonResult(new

                {

                    Success = true,

                    Message = "Housekeeping added successfully",

                    Data = request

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

                    Message = "An error occurred while processing the housekeeping",

                    Error = ex.Message

                })

                {

                    StatusCode = 500

                };

            }

        }


        [Route("[action]")]

        [HttpPost]

        [ValidateDTO]

        [MapToApiVersion("1")]

        [AllowAnonymous]

        public async Task<JsonResult> ReturnChangeFinishedValue(string submitObj)

        {

            CompleteTaskModel resumeWorkflow = new CompleteTaskModel()

            {

                TaskId = submitObj,

                ReturnValue = CommonConstant.TEXT_TRUE

            };

            await iNewWorkflowService.CompleteTask(resumeWorkflow);

            return new JsonResult(new ResponseSuccessObj());

        }



    }

}

