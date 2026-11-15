using Microsoft.AspNetCore.Razor.TagHelpers; 

namespace SecureIncidentReportingSystem.TagHelpers
{
    [HtmlTargetElement("app-button")]
    public class AppButtonTagHelper : TagHelper
    {
        public string Text { get; set; } = "Submit";
        public string Type { get; set; } = "button";
        public string Variant { get; set; } = "primary";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "button";
            output.Attributes.SetAttribute("type", Type);
            output.Attributes.SetAttribute("class", $"btn btn-{Variant}");
            output.Content.SetContent(Text);
        }
    }
}