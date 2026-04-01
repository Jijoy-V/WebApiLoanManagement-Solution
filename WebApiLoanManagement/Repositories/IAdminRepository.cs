using WebApiLoanManagement.Models;

namespace WebApiLoanManagement.Repositories
{
    public interface IAdminRepository
    {
        // CUSTOMER MANAGEMENT
        Task<IEnumerable<Customer>> GetAllCustomers();
        Task<bool> UpdateCustomerStatus(int customerId, string status);

        // LOAN OFFICER MANAGEMENT
        Task<IEnumerable<LoanOfficer>> GetAllOfficers();
        Task<bool> UpdateOfficerStatus(int officerId, string status);

        // LOAN REQUESTS
        Task<IEnumerable<LoanApplication>> GetAllLoanRequests();

        // ASSIGNMENT
        Task<bool> AssignLoanOfficer(LoanAssignment assignment);

        // 🔹 VERIFICATIONS
        Task<IEnumerable<Verification>> GetAllVerifications();
        Task<bool> UpdateVerification(int verificationId, string status, string remarks);
        Task<bool> DeleteVerification(int verificationId);

        // HELP REQUESTS
        Task<IEnumerable<HelpRequest>> GetAllHelpRequests();
        Task<bool> UpdateHelpRequest(int helpId, string status);

        // FEEDBACK
        Task<IEnumerable<Feedback>> GetAllFeedbacks();
    }
}
