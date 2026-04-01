using System;
using System.Collections.Generic;

namespace WebApiLoanManagement.Models;

public partial class Verification
{
    public int VerificationId { get; set; }

    public int AssignmentId { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public virtual LoanAssignment Assignment { get; set; } = null!;
}
