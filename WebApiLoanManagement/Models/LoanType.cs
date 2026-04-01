using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApiLoanManagement.Models;

public partial class LoanType
{
    public int LoanTypeId { get; set; }

    public string LoanName { get; set; } = null!;

    public decimal? InterestRate { get; set; }

    [JsonIgnore]
    public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
}
