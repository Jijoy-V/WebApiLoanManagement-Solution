using Microsoft.EntityFrameworkCore;
using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Repositories
{
    public class LoanOfficerRepositoryImpl : ILoanOfficerRepository
    {
        private readonly LoanManagementContext _context;

        public LoanOfficerRepositoryImpl(LoanManagementContext context)
        {
            _context = context;
        }

        // VIEW ASSIGNED LOANS
        public async Task<IEnumerable<LoanAssignment>> GetAssignedLoans(int officerId)
        {
            return await _context.LoanAssignments
                .Include(a => a.Loan)
                    .ThenInclude(l => l.Customer)
                .Include(a => a.Loan)
                    .ThenInclude(l => l.LoanType)
                .Where(a => a.OfficerId == officerId)
                .ToListAsync();
        }

        // UPDATE VERIFICATION
        public async Task<bool> UpdateVerification(int verificationId, string status, string remarks)
        {
            var verification = await _context.Verifications.FindAsync(verificationId);

            if (verification == null)
                return false;

            verification.Status = status;
            verification.Remarks = remarks;

            return await _context.SaveChangesAsync() > 0;
        }

        // VIEW HELP REPORT
        public async Task<IEnumerable<HelpRequest>> GetHelpRequests()
        {
            return await _context.HelpRequests
                .Include(h => h.User)
                .ToListAsync();
        }
    }
}
