using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApiLoanManagement.Models;

public partial class LoanApplication
{
    public int LoanId { get; set; }

    public int CustomerId { get; set; }

    public int LoanTypeId { get; set; }

    public decimal? Amount { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? AppliedDate { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<LoanAssignment> LoanAssignments { get; set; } = new List<LoanAssignment>();

    public virtual LoanType LoanType { get; set; } = null!;
}
