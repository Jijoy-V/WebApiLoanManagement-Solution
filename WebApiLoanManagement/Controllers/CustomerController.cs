using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiLoanManagement.Models;
using WebApiLoanManagement.Services;

namespace WebApiLoanManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _CustService;

        public CustomerController(ICustomerService service)
        {
            _CustService = service;
        }

        // ===================== APPLY LOAN =====================

        [HttpPost("apply-loan")]
        public async Task<IActionResult> ApplyLoan([FromBody] LoanApplication loan)
        {
            try
            {
                var result = await _CustService.ApplyLoan(loan);
                return Ok(new { message = "Loan applied successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===================== VIEW CUSTOMER LOANS =====================

        [HttpGet("loans/{customerId}")]
        public async Task<IActionResult> GetCustomerLoans(int customerId)
        {
            try
            {
                var data = await _CustService.GetLoansByCustomer(customerId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===================== VIEW HELP SECTION =====================

        [HttpGet("help")]
        public async Task<IActionResult> GetHelpRequests()
        {
            var data = await _CustService.GetHelpRequests();
            return Ok(data);
        }

        // ===================== ADD FEEDBACK =====================

        [HttpPost("feedback")]
        public async Task<IActionResult> AddFeedback([FromBody] Feedback feedback)
        {
            try
            {
                var result = await _CustService.AddFeedback(feedback);
                return Ok(new { message = "Feedback submitted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
