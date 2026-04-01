using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiLoanManagement.Models;
using WebApiLoanManagement.Services;

namespace WebApiLoanManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // ===================== CUSTOMER =====================

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var data = await _adminService.GetAllCustomers();
            return Ok(data);
        }

        [HttpPut("customers/{id}")]
        public async Task<IActionResult> UpdateCustomerStatus(int id, [FromQuery] string status)
        {
            try
            {
                var result = await _adminService.ApproveRejectCustomer(id, status);
                if (!result) return NotFound("Customer not found");

                return Ok("Customer status updated");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===================== LOAN OFFICERS =====================

        [HttpGet("officers")]
        public async Task<IActionResult> GetOfficers()
        {
            var data = await _adminService.GetAllOfficers();
            return Ok(data);
        }

        [HttpPut("officers/{id}")]
        public async Task<IActionResult> UpdateOfficerStatus(int id, [FromQuery] string status)
        {
            try
            {
                var result = await _adminService.ApproveRejectOfficer(id, status);
                if (!result) return NotFound("Officer not found");

                return Ok("Officer status updated");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===================== LOAN REQUESTS =====================

        [HttpGet("loans")]
        public async Task<IActionResult> GetLoanRequests()
        {
            var data = await _adminService.GetAllLoanRequests();
            return Ok(data);
        }

        // ===================== ASSIGNMENT =====================

        [HttpPost("assign")]
        public async Task<IActionResult> AssignLoanOfficer([FromBody] LoanAssignment assignment)
        {
            try
            {
                var result = await _adminService.AssignLoanOfficer(assignment);
                return Ok("Loan assigned successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===================== VERIFICATIONS =====================

        [HttpGet("verifications")]
        public async Task<IActionResult> GetVerifications()
        {
            var data = await _adminService.GetAllVerifications();
            return Ok(data);
        }

        [HttpPut("verifications/{id}")]
        public async Task<IActionResult> UpdateVerification(int id, [FromQuery] string status, [FromQuery] string remarks)
        {
            try
            {
                var result = await _adminService.UpdateVerification(id, status, remarks);
                if (!result) return NotFound("Verification not found");

                return Ok("Verification updated");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("verifications/{id}")]
        public async Task<IActionResult> DeleteVerification(int id)
        {
            var result = await _adminService.DeleteVerification(id);
            if (!result) return NotFound("Verification not found");

            return Ok("Verification deleted");
        }

        // ===================== HELP REQUESTS =====================

        [HttpGet("help")]
        public async Task<IActionResult> GetHelpRequests()
        {
            var data = await _adminService.GetAllHelpRequests();
            return Ok(data);
        }

        [HttpPut("help/{id}")]
        public async Task<IActionResult> UpdateHelpStatus(int id, [FromQuery] string status)
        {
            try
            {
                var result = await _adminService.UpdateHelpRequest(id, status);
                if (!result) return NotFound("Help request not found");

                return Ok("Help request updated");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===================== FEEDBACK =====================

        [HttpGet("feedback")]
        public async Task<IActionResult> GetFeedbacks()
        {
            var data = await _adminService.GetAllFeedbacks();
            return Ok(data);
        }
    }
}
