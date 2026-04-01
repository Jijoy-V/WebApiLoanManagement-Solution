using Microsoft.EntityFrameworkCore;
using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Repositories
{
    public class AdminRepositoryImpl : IAdminRepository
    {
        private readonly LoanManagementContext _context;

        public AdminRepositoryImpl(LoanManagementContext context)
        {
            _context = context;
        }

        // CUSTOMER MANAGEMENT
        public async Task<IEnumerable<Customer>> GetAllCustomers()
        {
            return await _context.Customers.Include(c => c.User).ToListAsync();
        }

        public async Task<bool> UpdateCustomerStatus(int customerId, string status)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) return false;

            customer.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        // LOAN OFFICER MANAGEMENT
        public async Task<IEnumerable<LoanOfficer>> GetAllOfficers()
        {
            return await _context.LoanOfficers.Include(o => o.User).ToListAsync();
        }

        public async Task<bool> UpdateOfficerStatus(int officerId, string status)
        {
            var officer = await _context.LoanOfficers.FindAsync(officerId);
            if (officer == null) return false;

            officer.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        // LOAN REQUESTS
        public async Task<IEnumerable<LoanApplication>> GetAllLoanRequests()
        {
            return await _context.LoanApplications
                .Include(l => l.Customer)
                .Include(l => l.LoanType)
                .ToListAsync();
        }

        // ASSIGNMENT
        public async Task<bool> AssignLoanOfficer(LoanAssignment assignment)
        {
            assignment.Status = "Assigned";
            assignment.AssignedDate = DateTime.Now;

            await _context.LoanAssignments.AddAsync(assignment);
            await _context.SaveChangesAsync();

            return true;
        }

        // VERIFICATIONS
        public async Task<IEnumerable<Verification>> GetAllVerifications()
        {
            return await _context.Verifications
                .Include(v => v.Assignment)
                .ToListAsync();
        }

        public async Task<bool> UpdateVerification(int verificationId, string status, string remarks)
        {
            var v = await _context.Verifications.FindAsync(verificationId);
            if (v == null) return false;

            v.Status = status;
            v.Remarks = remarks;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteVerification(int verificationId)
        {
            var v = await _context.Verifications.FindAsync(verificationId);
            if (v == null) return false;

            _context.Verifications.Remove(v);
            await _context.SaveChangesAsync();
            return true;
        }

        // HELP REQUESTS
        public async Task<IEnumerable<HelpRequest>> GetAllHelpRequests()
        {
            return await _context.HelpRequests.Include(h => h.User).ToListAsync();
        }

        public async Task<bool> UpdateHelpRequest(int helpId, string status)
        {
            var help = await _context.HelpRequests.FindAsync(helpId);
            if (help == null) return false;

            help.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        // FEEDBACK
        public async Task<IEnumerable<Feedback>> GetAllFeedbacks()
        {
            return await _context.Feedbacks
                .Include(f => f.Customer)
                .ToListAsync();
        }
    }
}
