using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Dtos
{
    public class RepositoryPortfolioDto
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string HtmlUrl { get; set; } = "";
        public string? Homepage { get; set; }
        public int Stars { get; set; }
        public int PullRequestsCount { get; set; }
        public DateTimeOffset? LastCommitDate { get; set; }
        public List<string> Languages { get; set; } = new();
    }
}
