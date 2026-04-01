using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApiLoanManagement.Models;

public partial class LoanOfficer
{
    public int OfficerId { get; set; }

    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string? AssignedArea { get; set; }

    public string? Status { get; set; }

    [JsonIgnore]
    public virtual ICollection<LoanAssignment> LoanAssignments { get; set; } = new List<LoanAssignment>();

    public virtual User User { get; set; } = null!;
}
