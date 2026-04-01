using WebApiLoanManagement.Models;
using WebApiLoanManagement.Repositories;

namespace WebApiLoanManagement.Services
{
    public class LoanOfficerServiceImpl : ILoanOfficerService
    {
        private readonly ILoanOfficerRepository _officerRepo;

        public LoanOfficerServiceImpl(ILoanOfficerRepository OfficerRepo)
        {
            _officerRepo = OfficerRepo;
        }

        // VIEW ASSIGNED LOANS
        public async Task<IEnumerable<LoanAssignment>> GetAssignedLoans(int officerId)
        {
            if (officerId <= 0)
                throw new Exception("Invalid officer id");

            return await _officerRepo.GetAssignedLoans(officerId);
        }

        // UPDATE VERIFICATION
        public async Task<bool> UpdateVerification(int officerId, int verificationId, string status, string remarks)
        {
            if (officerId <= 0)
                throw new Exception("Invalid officer id");

            if (verificationId <= 0)
                throw new Exception("Invalid verification id");

            if (status != "Approved" && status != "Rejected" && status != "Pending")
                throw new Exception("Invalid verification status");

            // officer must have assignment
            var assignments = await _officerRepo.GetAssignedLoans(officerId);

            var isAssigned = assignments.Any(a =>
                a.Verifications.Any(v => v.VerificationId == verificationId)
            );

            if (!isAssigned)
                throw new Exception("Unauthorized: You are not assigned to this verification");

            return await _officerRepo.UpdateVerification(verificationId, status, remarks);
        }

        // VIEW HELP
        public async Task<IEnumerable<HelpRequest>> GetHelpRequests()
        {
            return await _officerRepo.GetHelpRequests();
        }
    }
}
