using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Repositories
{
    public interface ICustomerRepository
    {
        // APPLY LOAN
        Task<bool> ApplyLoan(LoanApplication loan);

        // VIEW OWN LOANS
        Task<IEnumerable<LoanApplication>> GetLoansByCustomer(int customerId);

        // VIEW HELP REQUESTS
        Task<IEnumerable<HelpRequest>> GetHelpRequests();

        // ADD FEEDBACK
        Task<bool> AddFeedback(Feedback feedback);
    }
}
