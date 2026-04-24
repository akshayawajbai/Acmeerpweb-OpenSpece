using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Domain.Entities
{
    public class ProjectCategory
    {
        public int ProjectCategoryId { get; set; }
        public string? ProjectCategoryName { get; set; }
        public int? ProjectCategoryGroupId { get; set; }
        public int? ProjectCategoryItrGroupId { get; set; }
    }
}
