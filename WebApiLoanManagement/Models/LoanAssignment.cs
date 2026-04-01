using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApiLoanManagement.Models;

public partial class LoanAssignment
{
    public int AssignmentId { get; set; }

    public int LoanId { get; set; }

    public int OfficerId { get; set; }

    public string? AssignmentType { get; set; }

    public DateTime? AssignedDate { get; set; }

    public string? Status { get; set; }

    public virtual LoanApplication Loan { get; set; } = null!;

    public virtual LoanOfficer Officer { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Verification> Verifications { get; set; } = new List<Verification>();
}
