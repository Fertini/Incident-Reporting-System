using Microsoft.AspNetCore.Razor.TagHelpers;

namespace SecureIncidentReportingSystem.TagHelpers
{
    [HtmlTargetElement("app-textfield")]
    public class AppInputTagHelper : TagHelper
    {
        public string Type { get; set; } = "text";
        public string Name { get; set; } = "";
        public string Placeholder { get; set; } = "";
        public string CssClass { get; set; } = ".app-input";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "input";
            output.Attributes.SetAttribute("type", Type);
            output.Attributes.SetAttribute("name", Name);
            output.Attributes.SetAttribute("placeholder", Placeholder);
            output.Attributes.SetAttribute("class", CssClass);
        }
    }

    [HtmlTargetElement("app-textarea")]
    public class AppTextareaTagHelper : TagHelper
    {
        public string Name { get; set; } = "";
        public string Placeholder { get; set; } = "";
        public string CssClass { get; set; } = ".app-textarea";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "textarea";
            output.Attributes.SetAttribute("name", Name);
            output.Attributes.SetAttribute("placeholder", Placeholder);
            output.Attributes.SetAttribute("class", CssClass);
        }
    }

    [HtmlTargetElement("app-select")]
    public class AppSelectTagHelper : TagHelper
    {
        public string Name { get; set; } = "";
        public string CssClass { get; set; } = ".app-select";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "select";
            output.Attributes.SetAttribute("name", Name);
            output.Attributes.SetAttribute("class", CssClass);
        }
    }

    [HtmlTargetElement("app-option")]
    public class AppOptionTagHelper : TagHelper
    {
        public string Value { get; set; } = "";
        public string Text { get; set; } = "";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "option";
            output.Attributes.SetAttribute("value", Value);
            output.Content.SetHtmlContent(Text);
        }
    }

    [HtmlTargetElement("app-label")]
    public class AppLabelTagHelper : TagHelper
    {
        public string For { get; set; } = "";
        public string Text { get; set; } = "";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "label";
            output.Attributes.SetAttribute("for", For);
            output.Content.SetHtmlContent(Text);
        }
    }

    [HtmlTargetElement("app-small")]
    public class AppSmallTagHelper : TagHelper
    {
        public string Text { get; set; } = "";
        public string CssClass { get; set; } = ".app-small";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "small";
            output.Attributes.SetAttribute("class", $"{CssClass} form-text text-muted uppercase-text");
            output.Content.SetHtmlContent(Text);
        }
    }

    [HtmlTargetElement("app-file-input")]
    public class AppFileInputTagHelper : TagHelper
    {
        public string Name { get; set; } = "";
        public string Placeholder { get; set; } = "";
        public string CssClass { get; set; } = ".app-file-input";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "input";
            output.Attributes.SetAttribute("type", "file");
            output.Attributes.SetAttribute("name", Name);
            output.Attributes.SetAttribute("placeholder", Placeholder);
            output.Attributes.SetAttribute("class", CssClass);
        }
    }

    [HtmlTargetElement("app-form-group")]
    public class AppFormGroupTagHelper : TagHelper
    {
        public string CssClass { get; set; } = ".app-form-group";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.Attributes.SetAttribute("class", CssClass);
        }
    }

}
