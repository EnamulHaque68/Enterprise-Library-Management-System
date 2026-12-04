namespace LMS.Api.Options;

public class ApiOptions
{
    public const string SectionName = "Api";

    public string Title { get; set; } = "LMS Enterprise API";
    public string Version { get; set; } = "v1";
    public string Description { get; set; } = "Enterprise Multi-Tenant Library Management System API";
}
