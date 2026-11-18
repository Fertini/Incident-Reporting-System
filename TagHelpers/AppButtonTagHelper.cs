using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Net;

namespace SecureIncidentReportingSystem.TagHelpers
{
    internal static class TagHelperHtml
    {
        // merges a base CSS class with any existing classes on the tag, ensuring no duplicates and proper spacing.
        public static void MergeClass(TagHelperOutput output, string baseClass)
        {
            var existing = output.Attributes.TryGetAttribute("class", out var attr) ? attr.Value?.ToString() : null;
            var merged = string.Join(" ", new[] { baseClass, existing }.Where(s => !string.IsNullOrWhiteSpace(s)));
            if (merged.Length > 0) output.Attributes.SetAttribute("class", merged);
        }
    }

    [HtmlTargetElement("app-button")]
    public class AppButtonTagHelper : TagHelper
    {
        public string? Text { get; set; }
        public string Type { get; set; } = "button";
        public string Variant { get; set; } = "primary";
        public string? Icon { get; set; }
        public bool Disabled { get; set; }

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var child = (await output.GetChildContentAsync()).GetContent().Trim();

            output.TagName = "button";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("type", Type);
            if (Disabled) output.Attributes.SetAttribute("disabled", "disabled");
            TagHelperHtml.MergeClass(output, Variant == "plain" ? "" : $"app-btn app-btn-{WebUtility.HtmlEncode(Variant)}");

            var icon = string.IsNullOrWhiteSpace(Icon) ? "" : $"<i class=\"fa-solid {WebUtility.HtmlEncode(Icon)}\"></i> ";
            var label = Text != null ? WebUtility.HtmlEncode(Text) : (child.Length > 0 ? child : "Submit");
            output.Content.SetHtmlContent(icon + label);
        }
    }
}
