using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiLoanManagement.Services;

namespace WebApiLoanManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficerController : ControllerBase
    {
        private readonly ILoanOfficerService _officerService;

        public OfficerController(ILoanOfficerService officerService)
        {
            _officerService = officerService;
        }

        // ===================== VIEW ASSIGNED LOANS =====================

        [HttpGet("assignments/{officerId}")]
        public async Task<IActionResult> GetAssignedLoans(int officerId)
        {
            try
            {
                var data = await _officerService.GetAssignedLoans(officerId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===================== UPDATE VERIFICATION =====================

        [HttpPut("verification")]
        public async Task<IActionResult> UpdateVerification(
            [FromQuery] int officerId,
            [FromQuery] int verificationId,
            [FromQuery] string status,
            [FromQuery] string remarks)
        {
            try
            {
                var result = await _officerService.UpdateVerification(officerId, verificationId, status, remarks);

                if (!result)
                    return NotFound("Verification not found");

                return Ok(new { message = "Verification updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===================== VIEW HELP REPORT =====================

        [HttpGet("help")]
        public async Task<IActionResult> GetHelpRequests()
        {
            var data = await _officerService.GetHelpRequests();
            return Ok(data);
        }
    }
}
