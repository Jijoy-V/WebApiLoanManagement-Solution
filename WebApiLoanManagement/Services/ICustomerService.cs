using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Services
{
    public interface ICustomerService
    {
        // APPLY LOAN
        Task<bool> ApplyLoan(LoanApplication loan);

        // VIEW LOANS
        Task<IEnumerable<LoanApplication>> GetLoansByCustomer(int customerId);

        // VIEW HELP
        Task<IEnumerable<HelpRequest>> GetHelpRequests();

        // ADD FEEDBACK
        Task<bool> AddFeedback(Feedback feedback);
    }
}
