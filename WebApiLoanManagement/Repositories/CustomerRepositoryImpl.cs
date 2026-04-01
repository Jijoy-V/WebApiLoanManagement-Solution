using Microsoft.EntityFrameworkCore;
using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Repositories
{
    public class CustomerRepositoryImpl : ICustomerRepository
    {
        private readonly LoanManagementContext _context;

        public CustomerRepositoryImpl(LoanManagementContext context)
        {
            _context = context;
        }

        // APPLY LOAN
        public async Task<bool> ApplyLoan(LoanApplication loan)
        {
            await _context.LoanApplications.AddAsync(loan);
            return await _context.SaveChangesAsync() > 0;
        }

        // VIEW OWN LOANS
        public async Task<IEnumerable<LoanApplication>> GetLoansByCustomer(int customerId)
        {
            return await _context.LoanApplications
                .Include(l => l.LoanType)
                .Where(l => l.CustomerId == customerId)
                .ToListAsync();
        }

        // VIEW HELP SECTION
        public async Task<IEnumerable<HelpRequest>> GetHelpRequests()
        {
            return await _context.HelpRequests.ToListAsync();
        }

        // ADD FEEDBACK
        public async Task<bool> AddFeedback(Feedback feedback)
        {
            await _context.Feedbacks.AddAsync(feedback);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
