using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Models.ViewModels;
using SecureIncidentReportingSystem.Models.Enums;
using SecureIncidentReportingSystem.TagHelpers;

namespace SecureIncidentReportingSystem.Controllers
{
    [Authorize]
    public class IncidentsController : MainAppController
    {
        private const IncidentSeverity DefaultSeverity = IncidentSeverity.Medium;
        private const long MaxEvidenceBytes = 10 * 1024 * 1024;

        private static readonly string[] AllowedExtensions =
            { ".jpg", ".jpeg", ".png", ".pdf" };

        private static readonly IncidentStatus[] AnalystStatuses =
            { IncidentStatus.Investigating, IncidentStatus.Resolved };

        private readonly IWebHostEnvironment _env;
        private readonly UserManager<ApplicationUser> _users;

        public IncidentsController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            UserManager<ApplicationUser> users)
            : base(context)
        {
            _env = env;
            _users = users;
        }

        // ============ Shared =========== //

        // VIEW DETAILS
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var incident = await _context.Incidents.AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.Reporter)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (incident == null) return NotFound();
            if (!await CanViewAsync(incident)) return Forbid();

            var vm = new IncidentDetailsViewModel
            {
                Incident = incident,

                Assignments = await _context.CaseAssignments.AsNoTracking()
                    .Include(a => a.Analyst)
                    .Include(a => a.AssignedBy)
                    .Where(a => a.IncidentId == id)
                    .OrderByDescending(a => a.Id)
                    .ToListAsync(),

                Evidence = await _context.Evidence.AsNoTracking()
                    .Include(e => e.UploadedBy)
                    .Where(e => e.IncidentId == id)
                    .OrderByDescending(e => e.Id)
                    .ToListAsync(),

                Updates = await _context.CaseUpdates.AsNoTracking()
                    .Include(u => u.Author)
                    .Where(u => u.IncidentId == id)
                    .OrderByDescending(u => u.Id)
                    .ToListAsync()
            };

            if (User.IsInRole("Manager"))
            {
                var analysts = await _users.GetUsersInRoleAsync("Analyst");

                vm.Analysts = analysts
                    .Select(a => new SelectListItem(UserDisplay.Name(a), a.Id))
                    .ToList();
            }

            return View(vm);
        }

        // SEARCH
        [HttpGet]
        public async Task<IActionResult> Search(string? query)
        {
            query = (query ?? "").Trim();

            if (query.Length > 100)
                query = query[..100];

            var q = ScopeToUser(IncidentsWithDetails());

            if (query.Length > 0)
            {
                q = q.Where(i =>
                    i.Title.Contains(query) ||
                    i.ReferenceNumber.Contains(query));
            }

            return await ListView(
                q,
                "Search results",
                query.Length > 0 ? $"Results for {query}" : "All incidents you can access");
        }

        // DOWNLOAD EVIDENCE
        [HttpGet]
        public async Task<IActionResult> DownloadEvidence(int id)
        {
            var ev = await _context.Evidence.AsNoTracking()
                .Include(e => e.Incident)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();
            if (!await CanViewAsync(ev.Incident)) return Forbid();

            var path = Path.Combine(
                EvidenceFolder,
                Path.GetFileName(ev.StoredFileName));

            if (!System.IO.File.Exists(path))
                return NotFound();

            Log(CurrentUserId, "Downloaded evidence", "Evidence", id.ToString());

            await _context.SaveChangesAsync();

            return PhysicalFile(
                path,
                ev.ContentType,
                ev.OriginalFileName);
        }

        // ============ Admin and Manager =========== //

        [HttpGet, Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Index()
            => await ListView(
                IncidentsWithDetails(),
                "All incidents",
                "Every incident reported across the company");

        // ============ Manager =========== //

        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> UnassignedIncidents()
            => await ListView(
                IncidentsWithDetails().Where(i => !i.Assignments.Any()),
                "Unassigned incidents",
                "Incidents waiting for an analyst");

        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> PendingReview()
            => await ListView(
                IncidentsWithDetails().Where(i =>
                    i.Status == IncidentStatus.Submitted ||
                    i.Status == IncidentStatus.Updated),
                "Pending reviews",
                "Newly submitted incidents that need reviewing");

        // DELETE AN INCIDENT
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var incident = await _context.Incidents.FindAsync(id);

            if (incident == null)
                return NotFound();

            Log(
                CurrentUserId,
                $"Deleted incident {incident.ReferenceNumber}",
                "Incident",
                incident.Id.ToString());

            return View(incident);
        }

        // ASSIGN ANALYST TO INCIDENT
        [HttpGet, Authorize(Roles = "Manager")]
        public IActionResult AssignAnalyst(int id)
            => RedirectToAction(nameof(Details), new { id });

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Manager")]
        public async Task<IActionResult> AssignAnalyst(
            int id,
            string? analystId,
            string? note)
        {
            var incident = await _context.Incidents
                .Include(i => i.Assignments)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (incident == null)
                return NotFound();

            if (ClosedStatuses.Contains(incident.Status))
            {
                TempData["Error"] = $"This incident is already {incident.Status}.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var analyst = string.IsNullOrEmpty(analystId)
                ? null
                : await _users.FindByIdAsync(analystId);

            if (analyst == null ||
                !analyst.IsActive ||
                !await _users.IsInRoleAsync(analyst, "Analyst"))
            {
                TempData["Error"] = "Please select a valid analyst.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var now = DateTime.UtcNow;

            foreach (var previous in incident.Assignments
                         .Where(a => a.UnassignedAtUtc == null))
            {
                previous.UnassignedAtUtc = now;
            }

            note = note?.Trim();

            incident.Assignments.Add(new CaseAssignment
            {
                AnalystId = analyst.Id,
                AssignedById = CurrentUserId,
                AssignedAtUtc = now,
                AssignmentNote = string.IsNullOrEmpty(note)
                    ? null
                    : (note.Length > 500 ? note[..500] : note)
            });

            if (incident.Status is IncidentStatus.Submitted
                or IncidentStatus.UnderReview)
            {
                incident.Status = IncidentStatus.Assigned;
            }

            incident.UpdatedAtUtc = now;

            var analystName = UserDisplay.Name(analyst);

            _context.CaseUpdates.Add(new CaseUpdate
            {
                IncidentId = id,
                AuthorId = CurrentUserId,
                UpdateType = CaseUpdateType.Note,
                Description = $"Assigned to {analystName}."
            });

            Log(
                CurrentUserId,
                $"Assigned {incident.ReferenceNumber} to {analystName}",
                "Incident",
                id.ToString());

            Notify(
                analyst.Id,
                "New case assigned",
                $"You have been assigned {incident.ReferenceNumber}: {incident.Title}",
                NotificationType.IncidentAssigned,
                id.ToString());

            Notify(
                incident.ReporterId,
                "Your incident was assigned",
                $"{incident.ReferenceNumber} is now with an analyst.",
                NotificationType.IncidentAssigned,
                id.ToString());

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Analyst assigned.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // SET INCIDENT SEVERITY
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Manager")]
        public async Task<IActionResult> SetSeverity(
            int id,
            IncidentSeverity severity)
        {
            if (!Enum.IsDefined(severity))
                return BadRequest();

            var incident = await _context.Incidents.FindAsync(id);

            if (incident == null)
                return NotFound();

            var old = incident.Severity;

            if (old != severity)
            {
                incident.Severity = severity;
                incident.UpdatedAtUtc = DateTime.UtcNow;

                _context.CaseUpdates.Add(new CaseUpdate
                {
                    IncidentId = id,
                    AuthorId = CurrentUserId,
                    UpdateType = CaseUpdateType.Note,
                    Description = $"Severity changed from {old} to {severity}."
                });

                Log(
                    CurrentUserId,
                    $"Set severity of {incident.ReferenceNumber}: {old} to {severity}",
                    "Incident",
                    id.ToString());

                Notify(
                    incident.ReporterId,
                    "Severity updated",
                    $"{incident.ReferenceNumber} is now rated {severity}.",
                    NotificationType.IncidentUpdate,
                    "Incident");

                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Severity updated.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // SET INCIDENT STATUS
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Manager")]
        public async Task<IActionResult> SetStatus(
            int id,
            IncidentStatus status,
            string? remark)
        {
            var incident = await _context.Incidents.FindAsync(id);

            if (incident == null)
                return NotFound();

            var old = incident.Status;

            var allowed = (old, status) switch
            {
                (IncidentStatus.Submitted, IncidentStatus.UnderReview) => true,
                (IncidentStatus.Submitted or IncidentStatus.UnderReview,
                    IncidentStatus.Rejected) => true,
                (IncidentStatus.Resolved, IncidentStatus.Closed) => true,
                _ => false
            };

            if (!allowed)
            {
                TempData["Error"] =
                    $"A {TextDisplay.Words(old.ToString()).ToLowerInvariant()} incident can't be moved to {TextDisplay.Words(status.ToString()).ToLowerInvariant()}.";

                return RedirectToAction(nameof(Details), new { id });
            }

            remark = remark?.Trim();

            if (status == IncidentStatus.Rejected &&
                string.IsNullOrEmpty(remark))
            {
                TempData["Error"] =
                    "Please give a reason for rejecting this incident.";

                return RedirectToAction(nameof(Details), new { id });
            }

            if (remark?.Length > 500)
                remark = remark[..500];

            var from = TextDisplay.Words(old.ToString());
            var to = TextDisplay.Words(status.ToString());

            var reason = string.IsNullOrEmpty(remark)
                ? ""
                : $" Reason: {remark}";

            incident.Status = status;
            incident.UpdatedAtUtc = DateTime.UtcNow;

            _context.CaseUpdates.Add(new CaseUpdate
            {
                IncidentId = id,
                AuthorId = CurrentUserId,
                UpdateType = CaseUpdateType.StatusChange,
                Description = $"Status changed from {from} to {to}.{reason}"
            });

            Log(
                CurrentUserId,
                $"Status of {incident.ReferenceNumber}: {old} to {status}",
                "Incident",
                id.ToString(),
                remark);

            Notify(
                incident.ReporterId,
                status switch
                {
                    IncidentStatus.Rejected => "Incident rejected",
                    IncidentStatus.Closed => "Incident closed",
                    _ => "Incident under review"
                },
                $"{incident.ReferenceNumber} is now {to.ToLowerInvariant()}.{reason}",
                status switch
                {
                    IncidentStatus.Rejected => NotificationType.IncidentRejection,
                    IncidentStatus.Closed => NotificationType.IncidentClosure,
                    _ => NotificationType.IncidentUpdate
                },
                id.ToString());

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Incident marked {to.ToLowerInvariant()}.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // ============ Security Analyst =========== //

        [Authorize(Roles = "Analyst")]
        public async Task<IActionResult> MyAssignedIncidents()
            => await ListView(
                IncidentsWithDetails().Where(i =>
                    i.Assignments.Any(a => a.AnalystId == CurrentUserId)),
                "My assigned incidents",
                "Cases assigned to you");

        // UPDATE INCIDENT STATUS
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Analyst")]
        public async Task<IActionResult> UpdateIncidentStatus(
            int id,
            IncidentStatus newStatus)
        {
            if (!AnalystStatuses.Contains(newStatus))
                return BadRequest();

            var incident = await _context.Incidents.FirstOrDefaultAsync(i =>
                i.Id == id &&
                i.Assignments.Any(a =>
                    a.AnalystId == CurrentUserId &&
                    a.UnassignedAtUtc == null));

            if (incident == null)
                return NotFound();

            var old = incident.Status;

            incident.Status = newStatus;
            incident.UpdatedAtUtc = DateTime.UtcNow;

            _context.CaseUpdates.Add(new CaseUpdate
            {
                IncidentId = id,
                AuthorId = CurrentUserId,
                UpdateType = newStatus == IncidentStatus.Resolved
                    ? CaseUpdateType.Resolution
                    : CaseUpdateType.StatusChange,
                Description =
                    $"Status changed from {TextDisplay.Words(old.ToString())} to {TextDisplay.Words(newStatus.ToString())}."
            });

            Log(
                CurrentUserId,
                $"Status of {incident.ReferenceNumber}: {old} to {newStatus}",
                "Incident",
                id.ToString());

            Notify(
                incident.ReporterId,
                "Incident status updated",
                $"{incident.ReferenceNumber} is now {TextDisplay.Words(newStatus.ToString())}.",
                newStatus == IncidentStatus.Resolved
                    ? NotificationType.IncidentResolution
                    : NotificationType.IncidentUpdate,
                id.ToString());

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyAssignedIncidents));
        }

        // ============ Reporter =========== //

        [HttpGet, Authorize(Roles = "Reporter")]
        public IActionResult Create()
            => RedirectToAction("Dashboard", "Reporter");

        // CREATE INCIDENT REPORT
[HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Reporter")]
[RequestSizeLimit(11_000_000)]
public async Task<IActionResult> Create(ReportIncidentViewModel model)
{
    string? error = null;

    if (!ModelState.IsValid)
    {
        error = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .FirstOrDefault(m => !string.IsNullOrEmpty(m))
            ?? "Please check the form and try again.";
    }
    else if (!await _context.IncidentCategories.AnyAsync(
                 c => c.Id == model.CategoryId && c.IsActive))
    {
        error = "Please select a valid category.";
    }
    else if (model.IncidentEvidence is { Length: > 0 })
    {
        error = ValidateEvidence(model.IncidentEvidence);
    }

    if (error != null)
    {
        if (WantsJson)
            return BadRequest(new { error });

        TempData["ReportError"] = error;
        return RedirectToAction("Dashboard", "Reporter");
    }

    Evidence? evidence = null;

    if (model.IncidentEvidence is { Length: > 0 })
    {
        evidence = await StoreEvidenceAsync(
            model.IncidentEvidence,
            model.EvidenceDescription);
    }

    var incident = new Incident
    {
        ReferenceNumber = NewReference(),
        Title = model.IncidentTitle.Trim(),
        Description = model.IncidentDescription.Trim(),
        AffectedSystem = string.IsNullOrWhiteSpace(model.AffectedSystem)
            ? null
            : model.AffectedSystem.Trim(),
        CategoryId = model.CategoryId!.Value,
        Severity = DefaultSeverity,
        Status = IncidentStatus.Submitted,
        ReporterId = CurrentUserId,
        EvidenceItems = evidence == null
            ? new List<Evidence>()
            : new List<Evidence> { evidence }
    };

    try
    {
        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync();
    }
    catch
    {
        if (evidence != null)
            DeleteEvidenceFile(evidence);

        throw;
    }

    Log(
        CurrentUserId,
        $"Reported incident {incident.ReferenceNumber}",
        "Incident",
        incident.Id.ToString());

    foreach (var manager in await _users.GetUsersInRoleAsync("Manager"))
    {
        Notify(
            manager.Id,
            "New incident reported",
            $"{incident.ReferenceNumber}: {incident.Title}",
            NotificationType.IncidentSubmission,
            incident.Id.ToString());
    }

    await _context.SaveChangesAsync();

    TempData["SuccessMessage"] =
        $"Incident {incident.ReferenceNumber} reported successfully.";

    if (WantsJson)
    {
        return Ok(new
        {
            reference = incident.ReferenceNumber,
            redirect = Url.Action(nameof(MyIncidents))
        });
    }

    return RedirectToAction(nameof(MyIncidents));
}
// UPLOAD INCIDENT EVIDENCE
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Reporter,Analyst")]
        [RequestSizeLimit(11_000_000)]
        public async Task<IActionResult> UploadEvidence(
            int id,
            IFormFile? file,
            string? description)
        {
            if (User.IsInRole("Reporter"))
            {
                var incident = await _context.Incidents
                    .FirstOrDefaultAsync(i =>
                        i.Id == id &&
                        i.ReporterId == CurrentUserId);

                if (incident == null)
                    return NotFound();

                var error = file == null
                    ? "Choose a file to upload."
                    : ValidateEvidence(file);

                if (error != null)
                {
                    TempData["Error"] = error;

                    return RedirectToAction(nameof(Details), new { id });
                }

                var evidence = await StoreEvidenceAsync(file!, description);

                evidence.IncidentId = incident.Id;

                _context.Evidence.Add(evidence);
                incident.UpdatedAtUtc = DateTime.UtcNow;

                Log(
                    CurrentUserId,
                    $"Uploaded evidence to {incident.ReferenceNumber}",
                    "Incident",
                    incident.Id.ToString());

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch
                {
                    DeleteEvidenceFile(evidence);
                    throw;
                }

                TempData["SuccessMessage"] = "Evidence uploaded.";

                return RedirectToAction(nameof(Details), new { id });
            }

            if (User.IsInRole("Analyst"))
            {
                var assignment = await _context.CaseAssignments
                    .Include(a => a.Incident)
                    .FirstOrDefaultAsync(a =>
                        a.IncidentId == id &&
                        a.AnalystId == CurrentUserId &&
                        a.UnassignedAtUtc == null);

                if (assignment == null)
                    return NotFound();

                var error = file == null
                    ? "Choose a file to upload."
                    : ValidateEvidence(file);

                if (error != null)
                {
                    TempData["Error"] = error;

                    return RedirectToAction(nameof(Details), new { id });
                }

                var evidence = await StoreEvidenceAsync(file!, description);

                evidence.IncidentId = assignment.IncidentId;

                _context.Evidence.Add(evidence);
                assignment.Incident.UpdatedAtUtc = DateTime.UtcNow;

                Log(
                    CurrentUserId,
                    $"Uploaded evidence to {assignment.Incident.ReferenceNumber}",
                    "Incident",
                    assignment.IncidentId.ToString());

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch
                {
                    DeleteEvidenceFile(evidence);
                    throw;
                }

                TempData["SuccessMessage"] = "Evidence uploaded.";

                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Error"] = "Failed to upload evidence";

            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Roles = "Reporter")]
        public async Task<IActionResult> MyIncidents()
            => await ListView(
                IncidentsWithDetails().Where(i => i.ReporterId == CurrentUserId),
                "My incidents",
                "Everything you've reported and their statuses");

        // ============ Helper methods ============== //

        private bool WantsJson =>
            Request.Headers.Accept.ToString().Contains(
                "application/json",
                StringComparison.OrdinalIgnoreCase);

        private string EvidenceFolder =>
            Path.Combine(_env.ContentRootPath, "App_Data", "evidence");

        // LIST VIEWS OF INCIDENTS
        private async Task<IActionResult> ListView(
            IQueryable<Incident> query,
            string title,
            string subtitle)
        {
            var items = await query
                .OrderByDescending(i => i.Id)
                .ToListAsync();

            return View("List", new IncidentsViewModel
            {
                Title = title,
                Subtitle = subtitle,
                Incidents = items
            });
        }

        // SHOW USERS THEIR APPROPRIATE INCIDENTS
        private IQueryable<Incident> ScopeToUser(IQueryable<Incident> q)
        {
            if (User.IsInRole("Manager") || User.IsInRole("Admin"))
                return q;

            if (User.IsInRole("Analyst"))
            {
                return q.Where(i =>
                    i.Assignments.Any(a => a.AnalystId == CurrentUserId));
            }

            return q.Where(i => i.ReporterId == CurrentUserId);
        }

        // CHECK IF USER HAS ACCESS TO INCIDENT DETAILS
        private async Task<bool> CanViewAsync(Incident incident)
        {
            if (User.IsInRole("Manager") || User.IsInRole("Admin"))
                return true;

            if (incident.ReporterId == CurrentUserId)
                return true;

            return User.IsInRole("Analyst") &&
                   await _context.CaseAssignments.AnyAsync(a =>
                       a.IncidentId == incident.Id &&
                       a.AnalystId == CurrentUserId);
        }

        // GENERATE INCIDENT REFERENCE NUMBER
        private static string NewReference() =>
            $"INC-{DateTime.UtcNow:yyyy-MMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

        // VALIDATE EVIDENCE
        private static string? ValidateEvidence(IFormFile file)
        {
            if (file.Length == 0)
                return "The selected file is empty.";

            if (file.Length > MaxEvidenceBytes)
                return "Evidence files must be 10 MB or smaller.";

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            return AllowedExtensions.Contains(ext)
                ? null
                : "Only JPG, PNG or PDF files are allowed.";
        }

        // SAVE EVIDENCE TO THE DATABASE
        private async Task<Evidence> StoreEvidenceAsync(
            IFormFile file,
            string? description = null)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var stored = $"{Guid.NewGuid():N}{ext}";

            Directory.CreateDirectory(EvidenceFolder);

            await using (var fs = new FileStream(
                Path.Combine(EvidenceFolder, stored),
                FileMode.CreateNew))
            {
                await file.CopyToAsync(fs);
            }

            var original = Path.GetFileName(file.FileName);

            return new Evidence
            {
                OriginalFileName = original.Length > 255
                    ? original[^255..]
                    : original,

                Description = string.IsNullOrWhiteSpace(description)
                    ? null
                    : description.Trim(),

                StoredFileName = stored,

                ContentType = ext switch
                {
                    ".pdf" => "application/pdf",
                    ".png" => "image/png",
                    _ => "image/jpeg"
                },

                FileSizeBytes = file.Length,
                UploadedById = CurrentUserId
            };
        }

        // DELETE EVIDENCE FILE
        private void DeleteEvidenceFile(Evidence evidence)
        {
            try
            {
                System.IO.File.Delete(
                    Path.Combine(EvidenceFolder, evidence.StoredFileName));
            }
            catch
            {
                TempData["Error"] =
                    $"Error deleting evidence file {evidence.OriginalFileName}";
            }
        }
    }
}