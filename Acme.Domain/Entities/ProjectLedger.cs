using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Domain.Entities
{
    public class ProjectLedger
    {
        public int ProjectId { get; set; }
        public int LedgerId { get; set; }
    }
}
