using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Net;
using System.Text;

namespace SecureIncidentReportingSystem.TagHelpers
{
    // HTML-encoded helper for form fields, used by AppInputTagHelper, AppTextareaTagHelper, and AppSelectTagHelper.
    public abstract class AppFieldBase : TagHelper
    {
        public string Name { get; set; } = "";
        public string Label { get; set; } = "";
        public string? Hint { get; set; }
        public bool Required { get; set; }
        public bool Disabled { get; set; }

        // HTML-encodes a string for output in the table row.
        protected static string E(string? s) => WebUtility.HtmlEncode(s ?? "");
        // check if the field is required or disabled and return the appropriate HTML attributes
        protected string Flags => (Required ? " required" : "") + (Disabled ? " disabled" : "");

        protected void Render(TagHelperOutput output, string control, bool hintFirst = false)
        {
            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            TagHelperHtml.MergeClass(output, "form-field");

            var label = Label.Length == 0 ? "" :
                $"<label class=\"form-label\" for=\"{E(Name)}\">{E(Label)}{(Required ? " <i class=\"req\">*</i>" : "")}</label>";
            var hint = string.IsNullOrEmpty(Hint) ? "" : $"<small class=\"form-hint\">{E(Hint)}</small>";
            var error = $"<span class=\"field-error\" data-valmsg-for=\"{E(Name)}\" data-valmsg-replace=\"true\"></span>";

            output.Content.SetHtmlContent(label + (hintFirst ? hint + control : control + hint) + error);
        }
    }

    // ----------taghelpers---------- //
    [HtmlTargetElement("app-input")]
    public class AppInputTagHelper : AppFieldBase
    {
        public string Type { get; set; } = "text";
        public string? Placeholder { get; set; }
        public string? Value { get; set; }
        public int? MaxLength { get; set; }
        public bool Bare { get; set; }   // bare="true" renders only the <input>, which is used by the search box 

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (Bare) // the search box is a bare input,
            {
                output.TagName = "input";
                output.TagMode = TagMode.SelfClosing;
                output.Attributes.SetAttribute("type", Type);
                output.Attributes.SetAttribute("name", Name);
                output.Attributes.SetAttribute("aria-label", string.IsNullOrEmpty(Label) ? Name : Label);
                if (Placeholder != null) output.Attributes.SetAttribute("placeholder", Placeholder);
                if (Value != null) output.Attributes.SetAttribute("value", Value);
                TagHelperHtml.MergeClass(output, "search-input");
                return;
            }

            var sb = new StringBuilder($"<input class=\"form-control\" id=\"{E(Name)}\" name=\"{E(Name)}\" type=\"{E(Type)}\"");
            if (Placeholder != null) sb.Append($" placeholder=\"{E(Placeholder)}\"");
            if (Value != null && Type != "file") sb.Append($" value=\"{E(Value)}\"");
            if (MaxLength.HasValue) sb.Append($" maxlength=\"{MaxLength}\"");
            if (Type == "file") sb.Append(" accept=\".jpg,.jpeg,.png,.pdf,image/jpeg,image/png,application/pdf\"");
            sb.Append(Flags).Append(" />");
            Render(output, sb.ToString(), hintFirst: Type == "file");
        }
    }

    [HtmlTargetElement("app-textarea")]
    public class AppTextareaTagHelper : AppFieldBase
    {
        public string? Placeholder { get; set; }
        public string? Value { get; set; }
        public int Rows { get; set; } = 4;
        public int? MaxLength { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var sb = new StringBuilder($"<textarea class=\"form-control\" id=\"{E(Name)}\" name=\"{E(Name)}\" rows=\"{Rows}\"");
            if (Placeholder != null) sb.Append($" placeholder=\"{E(Placeholder)}\"");
            if (MaxLength.HasValue) sb.Append($" maxlength=\"{MaxLength}\"");
            sb.Append(Flags).Append('>').Append(E(Value)).Append("</textarea>");
            Render(output, sb.ToString());
        }
    }

    [HtmlTargetElement("app-select")]
    public class AppSelectTagHelper : AppFieldBase
    {
        public IEnumerable<SelectListItem> Options { get; set; } = Enumerable.Empty<SelectListItem>(); // select list items to populate the dropdown
        public string? Value { get; set; }
        public string? Placeholder { get; set; }   // adds an empty first option when set

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var sb = new StringBuilder($"<select class=\"form-control\" id=\"{E(Name)}\" name=\"{E(Name)}\"{Flags}>");
            if (Placeholder != null) sb.Append($"<option value=\"\">{E(Placeholder)}</option>");
            foreach (var o in Options)
            {
                var selected = Value != null ? o.Value == Value : o.Selected; // if Value is set, then SelectListItem.Selected property is overridden
                sb.Append($"<option value=\"{E(o.Value)}\"{(selected ? " selected" : "")}>{E(o.Text)}</option>"); // HTML-encode the option text and value
            }
            sb.Append("</select>");
            Render(output, sb.ToString());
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
            TagHelperHtml.MergeClass(output, "form-label");
            output.Content.SetContent(Text);  
        }
    }

    [HtmlTargetElement("app-small")]
    public class AppSmallTagHelper : TagHelper
    {
        public string Text { get; set; } = "";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "small";
            TagHelperHtml.MergeClass(output, "form-hint");
            output.Content.SetContent(Text);
        }
    }

    [HtmlTargetElement("app-file-input")]
    public class AppFileInputTagHelper : TagHelper
    {
        public string Name { get; set; } = "";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "input";
            output.TagMode = TagMode.SelfClosing;
            output.Attributes.SetAttribute("type", "file");
            output.Attributes.SetAttribute("name", Name);
            output.Attributes.SetAttribute("accept", ".jpg,.jpeg,.png,.pdf,image/jpeg,image/png,application/pdf");
            TagHelperHtml.MergeClass(output, "form-control");
        }
    }

    [HtmlTargetElement("app-form-group")]
    public class AppFormGroupTagHelper : TagHelper
    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            TagHelperHtml.MergeClass(output, "form-field");
        }
    }
}
