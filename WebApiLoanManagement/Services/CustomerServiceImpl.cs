using WebApiLoanManagement.Models;
using WebApiLoanManagement.Repositories;

namespace WebApiLoanManagement.Services
{
    public class CustomerServiceImpl : ICustomerService
    {
        private readonly ICustomerRepository _custRepo;

        public CustomerServiceImpl(ICustomerRepository custRepo)
        {
            _custRepo = custRepo;
        }

        // APPLY LOAN
        public async Task<bool> ApplyLoan(LoanApplication loan)
        {
            if (loan == null)
                throw new Exception("Loan data is required");

            if (loan.CustomerId <= 0)
                throw new Exception("Invalid customer");

            if (loan.LoanTypeId <= 0)
                throw new Exception("Invalid loan type");

            if (loan.Amount <= 0)
                throw new Exception("Loan amount must be greater than zero");

            // enforce system rule
            loan.Status = "Pending";
            loan.AppliedDate = DateOnly.FromDateTime(DateTime.Now);

            return await _custRepo.ApplyLoan(loan);
        }

        // VIEW LOANS
        public async Task<IEnumerable<LoanApplication>> GetLoansByCustomer(int customerId)
        {
            if (customerId <= 0)
                throw new Exception("Invalid customer id");

            return await _custRepo.GetLoansByCustomer(customerId);
        }

        // VIEW HELP
        public async Task<IEnumerable<HelpRequest>> GetHelpRequests()
        {
            return await _custRepo.GetHelpRequests();
        }

        // ADD FEEDBACK
        public async Task<bool> AddFeedback(Feedback feedback)
        {
            if (feedback == null)
                throw new Exception("Feedback is required");

            if (feedback.CustomerId <= 0)
                throw new Exception("Invalid customer");

            if (feedback.Rating < 1 || feedback.Rating > 5)
                throw new Exception("Rating must be between 1 and 5");

            if (string.IsNullOrWhiteSpace(feedback.Message))
                throw new Exception("Feedback message cannot be empty");

            return await _custRepo.AddFeedback(feedback);
        }
    }
}
