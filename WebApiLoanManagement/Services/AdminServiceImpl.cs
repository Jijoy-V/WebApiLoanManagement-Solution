using WebApiLoanManagement.Models;
using WebApiLoanManagement.Repositories;

namespace WebApiLoanManagement.Services
{
    public class AdminServiceImpl : IAdminService
    {
        private readonly IAdminRepository _adminRepo;

        public AdminServiceImpl(IAdminRepository adminRepo)
        {
            _adminRepo = adminRepo;
        }

        // CUSTOMER
        public async Task<IEnumerable<Customer>> GetAllCustomers()
        {
            return await _adminRepo.GetAllCustomers();
        }

        public async Task<bool> ApproveRejectCustomer(int customerId, string status)
        {
            if (status != "Approved" && status != "Rejected")
                throw new Exception("Invalid status");

            return await _adminRepo.UpdateCustomerStatus(customerId, status);
        }

        // OFFICER
        public async Task<IEnumerable<LoanOfficer>> GetAllOfficers()
        {
            return await _adminRepo.GetAllOfficers();
        }

        public async Task<bool> ApproveRejectOfficer(int officerId, string status)
        {
            if (status != "Approved" && status != "Rejected")
                throw new Exception("Invalid status");

            return await _adminRepo.UpdateOfficerStatus(officerId, status);
        }

        // LOANS
        public async Task<IEnumerable<LoanApplication>> GetAllLoanRequests()
        {
            return await _adminRepo.GetAllLoanRequests();
        }

        // ASSIGNMENT
        public async Task<bool> AssignLoanOfficer(LoanAssignment assignment)
        {
            if (assignment.LoanId <= 0 || assignment.OfficerId <= 0)
                throw new Exception("Invalid assignment data");

            if (string.IsNullOrEmpty(assignment.AssignmentType))
                throw new Exception("Assignment type required");

            return await _adminRepo.AssignLoanOfficer(assignment);
        }

        // 🔹 VERIFICATION
        public async Task<IEnumerable<Verification>> GetAllVerifications()
        {
            return await _adminRepo.GetAllVerifications();
        }

        public async Task<bool> UpdateVerification(int verificationId, string status, string remarks)
        {
            if (status != "Approved" && status != "Rejected" && status != "Pending")
                throw new Exception("Invalid verification status");

            return await _adminRepo.UpdateVerification(verificationId, status, remarks);
        }

        public async Task<bool> DeleteVerification(int verificationId)
        {
            return await _adminRepo.DeleteVerification(verificationId);
        }

        // HELP
        public async Task<IEnumerable<HelpRequest>> GetAllHelpRequests()
        {
            return await _adminRepo.GetAllHelpRequests();
        }

        public async Task<bool> UpdateHelpRequest(int helpId, string status)
        {
            if (status != "Open" && status != "Resolved" && status != "Pending")
                throw new Exception("Invalid help status");

            return await _adminRepo.UpdateHelpRequest(helpId, status);
        }

        // FEEDBACK
        public async Task<IEnumerable<Feedback>> GetAllFeedbacks()
        {
            return await _adminRepo.GetAllFeedbacks();
        }
    }
}
