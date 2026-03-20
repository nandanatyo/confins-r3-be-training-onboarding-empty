using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
// lol
namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly IGuestTrObService iGuestTrObService;
        private readonly IGuestTrService iGuestTrService;

        public GuestController(
            IGuestTrObService iGuestTrObService,
            IGuestTrService iGuestTrService)
        {
            this.iGuestTrObService = iGuestTrObService;
            this.iGuestTrService = iGuestTrService;
        }

        // ADD OR EDIT GUEST
        [HttpPost("AddAndEditGuest")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseSuccessObj>> AddAndEditGuest(ReqAddEditGuestObj req)
        {
            await iGuestTrService.AddAndEditGuest(req);
            return Ok(new ResponseSuccessObj());
        }

        // DELETE GUEST
        [HttpPost("DeleteGuest")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseSuccessObj>> DeleteGuest(ReqDeleteById req)
        {
            await iGuestTrService.DeleteGuest(req);
            return Ok(new ResponseSuccessObj());
        }

        // GET ALL GUESTS
        [HttpPost("GetAllGuests")]
        [AllowAnonymous]
        public async Task<ActionResult<ResGuestListObj>> GetAllGuests()
        {
            var response = await iGuestTrObService.GetAllGuests();
            return Ok(response);
        }

        // GET GUEST BY ID
        [HttpPost("GetGuestById")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResGuestObj>> GetGuestById(ReqByIdObj req)
        {
            var res = await iGuestTrObService.GetGuestById(req.Id);
            return Ok(res);
        }

        // GET GUESTS BY RESERVATION
        [HttpPost("GetAllGuestsByReservation")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResGuestListObj>> GetAllGuestsByReservation(ReqByNameObj req)
        {
            var response = await iGuestTrObService.GetAllGuestsByReservation(req);
            return Ok(response);
        }
    }
}