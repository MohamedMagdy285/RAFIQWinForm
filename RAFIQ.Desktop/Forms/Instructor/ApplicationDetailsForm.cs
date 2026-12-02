using System.Diagnostics;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Instructor;

public class ApplicationDetailsForm : Form, IApplicationDetailsView
{
    private readonly ApplicationDetailsPresenter _presenter;
    private readonly List<string> _tempFiles = new();

    private readonly Label _lblHeader;
    private readonly Label _lblStatusBadge;
    private readonly Label _lblInstructorId;
    private readonly Label _lblJobRole;
    private readonly Label _lblPreference;
    private readonly Label _lblCreatedAt;
    private readonly Label _lblResumeUrl;
    private readonly Label _lblError;
    private readonly Label _lblLoading;
    private readonly Button _btnSaveResume;
    private readonly Button _btnOpenResume;
    private readonly Button _btnApprove;
    private readonly Button _btnReject;
    private readonly Button _btnClose;

    private bool _isActionable;

    public bool HasChanges { get; private set; }

    public event EventHandler? LoadRequested;
    public event EventHandler? SaveResumeRequested;
    public event EventHandler? OpenResumeRequested;
    public event EventHandler? ApproveRequested;
    public event EventHandler? RejectRequested;
    public event EventHandler? CloseRequested;

    public ApplicationDetailsForm(
        IInstructorApplicationService applicationService,
        IAuthManager authManager,
        int applicationId)
    {
        ClientSize = new Size(640, 440);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        Text = $"Application Details — #{applicationId}";

        _lblError = new Label
        {
            Dock = DockStyle.Top,
            Height = 30,
            Padding = new Padding(20, 6, 20, 0),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(220, 38, 38),
            Visible = false
        };

        _lblLoading = new Label
        {
            Dock = DockStyle.Top,
            Height = 26,
            Padding = new Padding(20, 4, 20, 0),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
            ForeColor = Color.FromArgb(30, 64, 175),
            Text = "Loading application details...",
            Visible = false
        };

        var infoPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 16, 24, 12)
        };

        _lblHeader = new Label
        {
            Location = new Point(24, 16),
            Size = new Size(440, 32),
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Text = $"Application #{applicationId}"
        };

        _lblStatusBadge = new Label
        {
            Location = new Point(480, 18),
            Size = new Size(132, 28),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(100, 116, 139),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "-"
        };

        _lblInstructorId = MakeInfoLabel(24, 68);
        _lblJobRole = MakeInfoLabel(24, 100);
        _lblPreference = MakeInfoLabel(24, 132);
        _lblCreatedAt = MakeInfoLabel(24, 164);
        _lblResumeUrl = MakeInfoLabel(24, 196);
        _lblResumeUrl.Size = new Size(588, 38);

        _btnSaveResume = new Button
        {
            Location = new Point(24, 250),
            Size = new Size(165, 36),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 64, 175),
            Text = "Save Resume As...",
            Cursor = Cursors.Hand
        };
        _btnSaveResume.Click += (_, e) => SaveResumeRequested?.Invoke(this, e);

        _btnOpenResume = new Button
        {
            Location = new Point(200, 250),
            Size = new Size(165, 36),
            BackColor = Color.FromArgb(30, 64, 175),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = "Open Resume (PDF)",
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _btnOpenResume.FlatAppearance.BorderSize = 0;
        _btnOpenResume.Click += (_, e) => OpenResumeRequested?.Invoke(this, e);

        infoPanel.Controls.AddRange(
        [
            _lblHeader, _lblStatusBadge, _lblInstructorId, _lblJobRole,
            _lblPreference, _lblCreatedAt, _lblResumeUrl,
            _btnSaveResume, _btnOpenResume
        ]);

        var bottomBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(24, 12, 24, 12)
        };

        _btnClose = new Button
        {
            Location = new Point(24, 12),
            Size = new Size(100, 36),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F),
            Text = "Close",
            Cursor = Cursors.Hand
        };
        _btnClose.Click += (_, e) => CloseRequested?.Invoke(this, e);

        _btnReject = new Button
        {
            Location = new Point(344, 12),
            Size = new Size(128, 36),
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = "Reject",
            Cursor = Cursors.Hand,
            Enabled = false,
            UseVisualStyleBackColor = false
        };
        _btnReject.FlatAppearance.BorderSize = 0;
        _btnReject.Click += (_, e) => RejectRequested?.Invoke(this, e);

        _btnApprove = new Button
        {
            Location = new Point(484, 12),
            Size = new Size(128, 36),
            BackColor = Color.FromArgb(5, 150, 105),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = "Approve",
            Cursor = Cursors.Hand,
            Enabled = false,
            UseVisualStyleBackColor = false
        };
        _btnApprove.FlatAppearance.BorderSize = 0;
        _btnApprove.Click += (_, e) => ApproveRequested?.Invoke(this, e);

        bottomBar.Controls.Add(_btnClose);
        bottomBar.Controls.Add(_btnReject);
        bottomBar.Controls.Add(_btnApprove);

        Controls.Add(infoPanel);
        Controls.Add(_lblLoading);
        Controls.Add(_lblError);
        Controls.Add(bottomBar);

        _presenter = new ApplicationDetailsPresenter(this, applicationService, authManager, applicationId);
        Load += (_, e) => LoadRequested?.Invoke(this, e);
    }

    public bool IsActionable
    {
        set
        {
            _isActionable = value;
            _btnApprove.Enabled = value;
            _btnReject.Enabled = value;
        }
    }

    public bool IsLoading
    {
        set
        {
            _lblLoading.Visible = value;
            _btnSaveResume.Enabled = !value;
            _btnOpenResume.Enabled = !value;
            _btnApprove.Enabled = !value && _isActionable;
            _btnReject.Enabled = !value && _isActionable;
            UseWaitCursor = value;
        }
    }

    public string ErrorMessage
    {
        set
        {
            _lblError.Text = value;
            _lblError.Visible = !string.IsNullOrWhiteSpace(value);
        }
    }

    public void DisplayApplication(ApplicationResponse application)
    {
        _lblHeader.Text = $"Application #{application.Id}";
        _lblStatusBadge.Text = application.ApplicationStauts.ToString();
        _lblStatusBadge.BackColor = application.ApplicationStauts switch
        {
            Core.Enums.ApplicationStauts.Approved => Color.FromArgb(5, 150, 105),
            Core.Enums.ApplicationStauts.Rejected => Color.FromArgb(220, 38, 38),
            _ => Color.FromArgb(180, 83, 9)
        };

        _lblInstructorId.Text = $"Applicant / User ID:  {application.InstructorId ?? "-"}";
        _lblJobRole.Text = $"Job Role:  {application.JobRole ?? "-"}";
        _lblPreference.Text = $"Work Preference:  {application.WorkPreference}";
        _lblCreatedAt.Text = $"Submitted At:  {application.CreatedAt:yyyy-MM-dd HH:mm}";
        _lblResumeUrl.Text = $"Resume Reference:  {application.ResumeURL ?? "-"}";
    }

    public bool ConfirmAction(string prompt)
    {
        return MessageBox.Show(
            this,
            prompt,
            "Confirm Decision",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public void SaveResumeFile(ResumeFileResult resume)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Save Applicant Resume",
            Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*",
            FileName = string.IsNullOrWhiteSpace(resume.FileName) ? "resume.pdf" : resume.FileName
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                File.WriteAllBytes(dialog.FileName, resume.Content);
                ShowInfoMessage($"Resume saved to:\n{dialog.FileName}");
            }
            catch (UnauthorizedAccessException ex)
            {
                ErrorMessage = $"Access denied while saving resume: {ex.Message}";
            }
            catch (IOException ex)
            {
                ErrorMessage = $"Unable to save resume file: {ex.Message}";
            }
        }
    }

    public void OpenResumeInDefaultViewer(ResumeFileResult resume)
    {
        var ext = Path.GetExtension(resume.FileName);
        if (string.IsNullOrWhiteSpace(ext))
            ext = ".pdf";

        var tempPath = Path.Combine(
            Path.GetTempPath(),
            $"RAFIQ_Resume_{Guid.NewGuid():N}{ext}");

        File.WriteAllBytes(tempPath, resume.Content);
        _tempFiles.Add(tempPath);

        try
        {
            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }
        catch
        {
            ErrorMessage = "Unable to open the default PDF viewer for this resume.";
        }
    }

    public void ShowInfoMessage(string message)
    {
        MessageBox.Show(this, message, "RAFIQ", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void MarkChanged() => HasChanges = true;

    public void CloseDetails() => Close();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var tempPath in _tempFiles)
            {
                try
                {
                    if (File.Exists(tempPath))
                        File.Delete(tempPath);
                }
                catch
                {
                    // External PDF viewer may still hold a file lock; ignore safely.
                }
            }
            _tempFiles.Clear();
        }

        base.Dispose(disposing);
    }

    private static Label MakeInfoLabel(int x, int y) => new()
    {
        Location = new Point(x, y),
        Size = new Size(588, 24),
        Font = new Font("Segoe UI", 10F),
        ForeColor = Color.FromArgb(51, 65, 85)
    };
}
