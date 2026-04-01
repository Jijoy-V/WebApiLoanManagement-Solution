using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Repositories
{
    public interface ILoanOfficerRepository
    {
        // VIEW ASSIGNED LOANS
        Task<IEnumerable<LoanAssignment>> GetAssignedLoans(int officerId);

        // UPDATE VERIFICATION
        Task<bool> UpdateVerification(int verificationId, string status, string remarks);

        // VIEW HELP REPORT
        Task<IEnumerable<HelpRequest>> GetHelpRequests();
    }
}
