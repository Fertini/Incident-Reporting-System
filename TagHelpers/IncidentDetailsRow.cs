using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using SecureIncidentReportingSystem.Models;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace SecureIncidentReportingSystem.TagHelpers
{
    public static class UserDisplay
    {
        public static string Name(ApplicationUser? u)// getting the user's name
        {
            if (u == null) return "Unknown";
            var full = $"{u.FirstName} {u.LastName}".Trim();
            return full.Length > 0 ? full : (u.UserName ?? u.Email ?? "User");
        }

        public static string Initials(ApplicationUser? u)
        {
            // extracting initials from the user's name or email, if available by splitting on common delimiters and taking the first letters of the first two parts.
            if (u != null && u.FirstName.Length > 0 && u.LastName.Length > 0)
                return $"{u.FirstName[0]}{u.LastName[0]}".ToUpperInvariant();
            var parts = Name(u).Split(new[] { ' ', '.', '@', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);
            var s = parts.Length >= 2 ? $"{parts[0][0]}{parts[1][0]}" : (parts.Length == 1 ? parts[0][..Math.Min(2, parts[0].Length)] : "?");
            return s.ToUpperInvariant();
        }
    }

    public static class TextDisplay
    {
        public static string Words(string s) // transforms terms to display properly formatted words
        {
            var spaced = Regex.Replace(s, "(?<=[a-z])(?=[A-Z])", " ");
            return spaced.Length == 0 ? spaced : spaced[0] + spaced[1..].ToLowerInvariant();
        }
    }

    // table row to display details
    [HtmlTargetElement("incident-details-row")]
    public class IncidentDetailsRow : TagHelper
    {
        private readonly IUrlHelperFactory _urls;
        public IncidentDetailsRow(IUrlHelperFactory urls) => _urls = urls;

        [ViewContext, HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = default!;

        public Incident? Incident { get; set; }
        public bool ShowReporter { get; set; } = true;

        // HTML-encodes a string for safe output in the table row.
        private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (Incident == null) { output.SuppressOutput(); return; }

            var i = Incident;
            var url = _urls.GetUrlHelper(ViewContext).Action("Details", "Incidents", new { id = i.Id });
            var sev = i.Severity.ToString().ToLowerInvariant();
            var statusClass = i.Status.ToString();
            var analyst =i.Assignments?.Where(a => a.UnassignedAtUtc == null) // cases that havent been closed or resolved
                .OrderByDescending(a => a.AssignedAtUtc).FirstOrDefault()?.Analyst;

            var meta = string.Join(" <i>•</i> ", new[]
            {
                E(i.Category?.Name ?? "Uncategorised"),
                string.IsNullOrWhiteSpace(i.AffectedSystem) ? null : E(i.AffectedSystem),
                i.SubmittedAtUtc.ToString("dd MMM yyyy")
            }.Where(x => x != null));

            var sb = new StringBuilder();
            sb.Append($"<td><div class=\"case-cell\"><span class=\"severity-line {sev}\"></span><div class=\"case-main\">")
              .Append($"<div class=\"case-meta\"><b>{E(i.ReferenceNumber)}</b><span class=\"pill {sev}\">{E(i.Severity.ToString())}</span></div>")
              .Append($"<a class=\"case-title\" href=\"{E(url)}\">{E(i.Title)}</a>")
              .Append($"<small>{meta}</small>")
              .Append("</div></div></td>");

            if (ShowReporter)
                sb.Append($"<td><span class=\"case-owner\"><span class=\"mini-avatar\">{E(UserDisplay.Initials(i.Reporter))}</span>{E(UserDisplay.Name(i.Reporter))}</span></td>");

            sb.Append(analyst != null ? $"<td>{E(UserDisplay.Name(analyst))}</td>" : "<td><span class=\"muted\">Unassigned</span></td>")
              .Append($"<td><span class=\"status {E(statusClass)}\">{E(TextDisplay.Words(i.Status.ToString()))}</span></td>");

            output.TagName = "tr";
            output.TagMode = TagMode.StartTagAndEndTag;
            TagHelperHtml.MergeClass(output, "case-row");
            output.Content.SetHtmlContent(sb.ToString());
        }
    }
}
