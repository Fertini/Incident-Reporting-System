using Microsoft.AspNetCore.Razor.TagHelpers;
namespace SecureIncidentReportingSystem.TagHelpers
{
    // ---------- report incident form tag helper ---------- //
    [HtmlTargetElement("report-incident-form")]
    public class ReportFormTagHelper : TagHelper
    {
        public string Action { get; set; } = "";
        public string Method { get; set; } = "post";
        public string CssClass { get; set; } = ".report-incident-form";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "form";
            output.Attributes.SetAttribute("action", Action);
            output.Attributes.SetAttribute("method", Method);
            output.Attributes.SetAttribute("class", CssClass);
            output.Content.SetHtmlContent(
                $"""
                <p class ="form-text text-muted uppercase-text">New Incident.</p>
                <h2>Report a security incident</h2>
                <p>Provide the initial details of the incident below. Our team will review and follow up as necessary.</p>
                <label for ="incidentTitle">Incident Title:</label>
                <input type="text" id="incidentTitle" name="incidentTitle" placeholder="Briefly describle what happened" required />
                <label for="incidentSeverity" >Incident Severity:</label>
                <select class="form-control" disabled id="incidentSeverity" name="incidentSeverity">
                    <option value="low">Low</option>
                    <option value="medium">Medium</option>
                    <option value="high">High</option>
                    <option value="critical">Critical</option>
                </select>
                <label for="incidentCategory">Incident Category:</label>
                <select class="form-control" id="incidentCategory" name="incidentCategory" required>
                    <option value="">Select a category</option>
                    <option value="data-breach">Data Breach</option>
                    <option value="phishing">Phishing</option>
                    <option value="malware">Malware</option>
                    <option value="unauthorized-access">Unauthorized Access</option>
                </select>
                <label for="incidentDescription">Incident Description:</label>
                <textarea id="incidentDescription" name="incidentDescription" placeholder="Provide a detailed description of the incident. Include affected systems, observed behaviour and detail when it started..." required></textarea>
                <label for="incidentEvidence">Evidence:</label>
                <small class="form-text text-muted">Import evidence files (images, documents, etc.) to support your report. Accepted formats: .jpg, .png, .pdf</small>
                <input type="file" id="incidentEvidence" name="incidentEvidence" accept="image/*,application/pdf" />
                <app-button type="button" variant="secondary" text="Cancel"></app-button>
                <app-button type="submit" variant="primary" text="Submit Report"></app-button>
                """
                );
            }
        }

    // ---------- login form tag helper ---------- //
    [HtmlTargetElement("login-form")]
    public class LoginFormTagHelper : TagHelper
    {
        public string Action { get; set; } = "";
        public string Method { get; set; } = "post";
        public string CssClass { get; set; } = ".login-form";
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "form";
            output.Attributes.SetAttribute("action", Action);
            output.Attributes.SetAttribute("method", Method);
            output.Attributes.SetAttribute("class", CssClass);
            output.Content.SetHtmlContent(
                $"""
                <h2>Login</h2>
                <label for="email">Email:</label>
                <input type="text" id="email" name="email" placeholder="Enter your email" required />
                <label for="password">Password:</label>
                <input type="password" id="password" name="password" placeholder="Enter your password" required />
                """
                );
            }
        }


    }
