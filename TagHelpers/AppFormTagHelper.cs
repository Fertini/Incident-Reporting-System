using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace SecureIncidentReportingSystem.TagHelpers
{
    // ---------- report incident form ---------- //
    [HtmlTargetElement("report-incident-form")]
    public class ReportFormTagHelper : TagHelper
    {
        private readonly IHtmlGenerator _generator;
        public ReportFormTagHelper(IHtmlGenerator generator) => _generator = generator;

        [ViewContext, HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = default!;

        public string Action { get; set; } = "";
        public string Method { get; set; } = "post";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "form";
            output.Attributes.SetAttribute("action", Action);
            output.Attributes.SetAttribute("method", Method);
            output.Attributes.SetAttribute("enctype", "multipart/form-data");
            TagHelperHtml.MergeClass(output, "report-incident-form");
            if (!string.Equals(Method, "get", StringComparison.OrdinalIgnoreCase))
                output.PostContent.AppendHtml(_generator.GenerateAntiforgery(ViewContext));
        }
    }
}