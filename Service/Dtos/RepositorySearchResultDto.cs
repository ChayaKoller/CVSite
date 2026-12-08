using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Dtos;

public class RepositorySearchResultDto
{
    public string Name { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Owner { get; set; } = "";
    public string? Description { get; set; }
    public string? Language { get; set; }
    public int Stars { get; set; }
    public string HtmlUrl { get; set; } = "";
    public DateTimeOffset UpdatedAt { get; set; }
}
