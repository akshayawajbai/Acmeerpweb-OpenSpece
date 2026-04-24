using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Domain.Entities
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectName { get; set; }
        public string? DisplayProject { get; set; }
        public int? DivisionId { get; set; }
        public DateTime? AccountDate { get; set; }
        public DateTime? DateStarted { get; set; }
        public DateTime? DateClosed { get; set; }
        public int? ClosedBy { get; set; }
        public string? Description { get; set; }
        public string? Notes { get; set; }
        public int? ProjectCategoryId { get; set; }
        public bool? DeleteFlag { get; set; }
        public int? CustomerId { get; set; }
        public int? ContributionId { get; set; }
    }
}
