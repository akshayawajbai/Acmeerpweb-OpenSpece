using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.DTOs
{
    public class LedgerFilterDto
    {
        public string? Type { get; set; }
        // values: "FD", "TDS", "SUNDRY", "CASH", "ALL"
    }
}
