using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Services
{
    public interface IAdminService
    {
        // CUSTOMER
        Task<IEnumerable<Customer>> GetAllCustomers();
        Task<bool> ApproveRejectCustomer(int customerId, string status);

        // OFFICER
        Task<IEnumerable<LoanOfficer>> GetAllOfficers();
        Task<bool> ApproveRejectOfficer(int officerId, string status);

        // LOANS
        Task<IEnumerable<LoanApplication>> GetAllLoanRequests();

        // ASSIGNMENT
        Task<bool> AssignLoanOfficer(LoanAssignment assignment);

        // VERIFICATION
        Task<IEnumerable<Verification>> GetAllVerifications();
        Task<bool> UpdateVerification(int verificationId, string status, string remarks);
        Task<bool> DeleteVerification(int verificationId);

        // HELP
        Task<IEnumerable<HelpRequest>> GetAllHelpRequests();
        Task<bool> UpdateHelpRequest(int helpId, string status);

        // FEEDBACK
        Task<IEnumerable<Feedback>> GetAllFeedbacks();
    }
}
