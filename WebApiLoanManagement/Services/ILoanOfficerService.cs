using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Services
{
    public interface ILoanOfficerService
    {
        // VIEW ASSIGNED LOANS
        Task<IEnumerable<LoanAssignment>> GetAssignedLoans(int officerId);

        // UPDATE VERIFICATION
        Task<bool> UpdateVerification(int officerId, int verificationId, string status, string remarks);

        // VIEW HELP
        Task<IEnumerable<HelpRequest>> GetHelpRequests();
    }
}
