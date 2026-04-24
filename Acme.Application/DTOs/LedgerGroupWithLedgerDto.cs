using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.DTOs
{
    public class LedgerGroupWithLedgerDto
    {
        public int? groupId { get; set; }
        public string? groupName { get; set; }
        public List<LedgerDto>? ledgers { get; set; }
    }
}
