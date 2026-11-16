using Microsoft.AspNetCore.Razor.TagHelpers
namespace SecureIncidentReportingSystem.TagHelpers
{
    [HtmlTargetElement("incident-details-row")]
    public class IncidentDetailsRow : TagHelper
    {
        public string CssClass { get; set; } = "";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "tr";
            output.Attributes.SetAttribute("class", CssClass);
            output.Content.SetHtmlContent(
                $$"""
                <td>
                    <div>
                    <!-- severity line based on the incident's severity level -->
                        @if (Model.Severity == "low")
                        {
                            <span class="severity-line" style="background-color: green;"></span>
                        }
                        else if (Model.Severity == "medium")
                        {
                            <span class="severity-line" style="background-color: yellow;"></span>
                        }
                        else if (Model.Severity == "high")
                        {
                            <span class="severity-line" style="background-color: orange;"></span>
                        }
                        else if (Model.Severity == "critical")
                        {
                            <span class="severity-line" style="background-color: red;"></span>
                        }

                         <span class="case-main">
                            <span class="case-meta"><b>@Model.ReferenceNumber</b><em class="pill @Model.Severity.ToLowerInvariant()">@Model.Severity</em></span>
                            <strong>@Model.Title</strong>
                            <small>@Model.AffectedSystem <i>•</i> @Model.SubmittedAtUtc.ToString("dd/MM/yyyy")</small>
                        </span>
                        <span class="case-owner">@Model.Reporter.Name</span>
                        <span class="status @Model.Status.ToLowerInvariant()">@Model.Status</span>
                        <i class="fa fa-chevron-right"></i>

                        <span>  
                            @Model.IncidentId 
                            <!-- Display the severity badge based on the incident's severity level -->
                            @if (Model.Severity == "low")
                        {
                            < span class="badge badge-success">Low</span>
                        }
                        else if (Model.Severity == "medium")
                        {
                            <span class="badge badge-warning">Medium</span>
                        }
                        else if (Model.Severity == "high")
                        {
                            <span class="badge badge-danger">High</span>
                        }
                        else if (Model.Severity == "critical")
                        {
                            <span class="badge badge-dark">Critical</span>
                        }
                        </span>
                        @Model.Title
                        <span>
                            @Model.Category | @Model.ReportedDate.ToString("dd/MM/yyyy")
                        </span>
                    </div>
                </td>
                <td>@Model.AssignedAnalyst</td>
                <td>@Model.Status</td>
                """
                );
        }
    }
}
