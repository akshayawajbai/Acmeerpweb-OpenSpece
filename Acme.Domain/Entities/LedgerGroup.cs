using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Domain.Entities
{
    public class LedgerGroup
    {
        public int? GroupId { get; set; }
        public string? GroupCode { get; set; }
        public string? LedgerGroups { get; set; }
        public string? DisplayLedgerGroup { get; set; }
        public int? ParentGroupId { get; set; }
        public int? NatureId { get; set; }
        public int? MainGroupId { get; set; }
        public int? ImageId { get; set; }
        public int? AccessFlag { get; set; }
        public int? SortOrder { get; set; }
    }
}
