using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.DTOs
{
    public class ProjectCategoryDto
    {
        public int projectCategoryId { get; set; }
        public string? projectCategoryName { get; set; }
        public string? ITRGroup { get; set; }
    }
    public class CreateProjectCategoryDto
    {
        public string? ProjectCategoryName { get; set; }
        public int? ProjectCategoryGroupId { get; set; }
        public int? ProjectCategoryItrGroupId { get; set; }
    }

    public class UpdateProjectCategoryDto
    {
        public int ProjectCategoryId { get; set; }
        public string? ProjectCategoryName { get; set; }
        public int? ProjectCategoryGroupId { get; set; }
        public int? ProjectCategoryItrGroupId { get; set; }
    }
}
