using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.DTOs
{
    public class LedgerDto
    {
        public int? LedgerId { get; set; }
        public string? LedgerCode { get; set; }
        public string? LedgerName { get; set; }
        public int? GroupId { get; set; }
        public string? GroupName { get; set; }
    }
}
