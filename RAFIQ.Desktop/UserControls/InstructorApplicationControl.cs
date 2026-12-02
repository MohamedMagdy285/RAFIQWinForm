using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.UserControls;

public class InstructorApplicationControl : UserControl, IInstructorApplicationView
{
    private readonly InstructorApplicationPresenter _presenter;

    private readonly ComboBox _cmbWorkPreference;
    private readonly TextBox _txtJobRoleId;
    private readonly Label _lblJobRoleHint;
    private readonly FilePickerControl _resumePicker;
    private readonly Label _lblSelectedFile;
    private readonly Panel _pnlSuccess;
    private readonly Label _lblSuccess;
    private readonly Panel _pnlError;
    private readonly Label _lblError;
    private readonly Button _btnSubmit;
    private readonly Button _btnReset;
    private readonly Label _lblLoadingStatus;

    public event EventHandler? SubmitRequested;
    public event EventHandler? CancelRequested;

    public InstructorApplicationControl(
        IInstructorApplicationService applicationService,
        IAuthManager authManager)
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        AutoScroll = true;
        Padding = new Padding(28, 22, 28, 22);

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 6,
            MaximumSize = new Size(780, 0),
            BackColor = Color.White
        };
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        // 1. Page Header
        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            Margin = new Padding(0, 0, 0, 12)
        };

        var lblTitle = new Label
        {
            Dock = DockStyle.Top,
            Height = 30,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Text = "Instructor Application"
        };

        var lblSubtitle = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Text = "Complete your application details and upload your resume to apply as an instructor."
        };

        var divider = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Color.FromArgb(226, 232, 240)
        };

        headerPanel.Controls.Add(lblSubtitle);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Controls.Add(divider);
        mainLayout.Controls.Add(headerPanel, 0, 0);

        // 2. Role & Preferences Section
        var prefsPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 4,
            Margin = new Padding(0, 4, 0, 16)
        };
        prefsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        prefsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        var lblSection1 = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 64, 175),
            Text = "1. Role & Work Preferences",
            Margin = new Padding(0, 0, 0, 10)
        };
        prefsPanel.Controls.Add(lblSection1, 0, 0);
        prefsPanel.SetColumnSpan(lblSection1, 2);

        prefsPanel.Controls.Add(MakeFieldLabel("Work Preference *"), 0, 1);
        prefsPanel.Controls.Add(MakeFieldLabel("Job Role ID *"), 1, 1);

        _cmbWorkPreference = new ComboBox
        {
            Dock = DockStyle.Top,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 4, 16, 4)
        };
        _cmbWorkPreference.DataSource = Enum.GetValues<WorkPreference>();
        prefsPanel.Controls.Add(_cmbWorkPreference, 0, 2);

        _txtJobRoleId = new TextBox
        {
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 10F),
            PlaceholderText = "e.g. 1",
            Margin = new Padding(0, 4, 0, 4)
        };
        _txtJobRoleId.TextChanged += (_, _) => UpdateJobRoleValidationHint();
        prefsPanel.Controls.Add(_txtJobRoleId, 1, 2);

        var lblWorkPrefHint = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Text = "Select your preferred teaching mode (Remote, Onsite, or Hybrid).",
            Margin = new Padding(0, 2, 16, 0)
        };
        prefsPanel.Controls.Add(lblWorkPrefHint, 0, 3);

        _lblJobRoleHint = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Text = "Enter a positive numeric Job Role ID (>= 1).",
            Margin = new Padding(0, 2, 0, 0)
        };
        prefsPanel.Controls.Add(_lblJobRoleHint, 1, 3);

        mainLayout.Controls.Add(prefsPanel, 0, 1);

        // 3. Resume Upload Section
        var resumePanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 4,
            Margin = new Padding(0, 0, 0, 16)
        };
        resumePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        resumePanel.Controls.Add(new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 64, 175),
            Text = "2. Resume Document",
            Margin = new Padding(0, 0, 0, 10)
        }, 0, 0);

        resumePanel.Controls.Add(MakeFieldLabel("Resume File (PDF, DOC, or DOCX) *"), 0, 1);

        _resumePicker = new FilePickerControl
        {
            Dock = DockStyle.Top,
            DialogTitle = "Select Resume",
            Filter = "Documents (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|All Files (*.*)|*.*",
            Margin = new Padding(0, 4, 0, 4)
        };
        _resumePicker.FileChanged += (_, _) => UpdateSelectedFileSummary();
        resumePanel.Controls.Add(_resumePicker, 0, 2);

        _lblSelectedFile = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Text = "No resume file selected. Use Browse to choose a file or Clear to remove it.",
            Margin = new Padding(0, 2, 0, 0)
        };
        resumePanel.Controls.Add(_lblSelectedFile, 0, 3);

        mainLayout.Controls.Add(resumePanel, 0, 2);

        // 4. Error Banner
        _pnlError = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = Color.FromArgb(254, 242, 242),
            Padding = new Padding(12, 10, 12, 10),
            Margin = new Padding(0, 0, 0, 12),
            Visible = false
        };
        _lblError = new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            MaximumSize = new Size(740, 0),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(185, 28, 28)
        };
        _pnlError.Controls.Add(_lblError);
        mainLayout.Controls.Add(_pnlError, 0, 3);

        // 5. Success Banner
        _pnlSuccess = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = Color.FromArgb(236, 253, 245),
            Padding = new Padding(12, 10, 12, 10),
            Margin = new Padding(0, 0, 0, 12),
            Visible = false
        };
        _lblSuccess = new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            MaximumSize = new Size(740, 0),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(6, 95, 70)
        };
        _pnlSuccess.Controls.Add(_lblSuccess);
        mainLayout.Controls.Add(_pnlSuccess, 0, 4);

        // 6. Action Bar
        var actionPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 4, 0, 0)
        };

        _btnSubmit = new Button
        {
            Size = new Size(196, 40),
            BackColor = Color.FromArgb(30, 64, 175),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Text = "Submit Application",
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Margin = new Padding(0, 0, 12, 0)
        };
        _btnSubmit.FlatAppearance.BorderSize = 0;
        _btnSubmit.Click += (_, e) =>
        {
            _pnlSuccess.Visible = false;
            SubmitRequested?.Invoke(this, e);
        };

        _btnReset = new Button
        {
            Size = new Size(100, 40),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Text = "Reset",
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 14, 0)
        };
        _btnReset.Click += (_, e) => CancelRequested?.Invoke(this, e);

        _lblLoadingStatus = new Label
        {
            AutoSize = true,
            Height = 40,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
            ForeColor = Color.FromArgb(30, 64, 175),
            Text = "Submitting your application...",
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 10, 0, 0),
            Visible = false
        };

        actionPanel.Controls.Add(_btnSubmit);
        actionPanel.Controls.Add(_btnReset);
        actionPanel.Controls.Add(_lblLoadingStatus);
        mainLayout.Controls.Add(actionPanel, 0, 5);

        Controls.Add(mainLayout);

        _presenter = new InstructorApplicationPresenter(this, applicationService, authManager);
    }

    public string? ResumeFilePath => _resumePicker.SelectedFilePath;

    public WorkPreference SelectedWorkPreference =>
        _cmbWorkPreference.SelectedItem is WorkPreference wp ? wp : WorkPreference.Remote;

    public string JobRoleIdText => _txtJobRoleId.Text;

    public string ErrorMessage
    {
        set
        {
            _lblError.Text = value;
            _pnlError.Visible = !string.IsNullOrWhiteSpace(value);
        }
    }

    public bool IsLoading
    {
        set
        {
            _btnSubmit.Enabled = !value;
            _btnSubmit.Text = value ? "Submitting..." : "Submit Application";
            _btnReset.Enabled = !value;
            _cmbWorkPreference.Enabled = !value;
            _txtJobRoleId.Enabled = !value;
            _resumePicker.Enabled = !value;
            _lblLoadingStatus.Visible = value;
            UseWaitCursor = value;
        }
    }

    public void ShowSuccessAndClose(string message)
    {
        _pnlError.Visible = false;
        _lblSuccess.Text = message.Replace("\n\n", "  —  ").Replace("\n", " | ");
        _pnlSuccess.Visible = true;
        ResetFields(clearStatusBanners: false);
    }

    public void CloseForm()
    {
        ResetFields();
    }

    private void UpdateSelectedFileSummary()
    {
        var path = _resumePicker.SelectedFilePath;
        if (string.IsNullOrWhiteSpace(path))
        {
            _lblSelectedFile.ForeColor = Color.FromArgb(100, 116, 139);
            _lblSelectedFile.Text = "No resume file selected. Use Browse to choose a file or Clear to remove it.";
        }
        else
        {
            _lblSelectedFile.ForeColor = Color.FromArgb(5, 150, 105);
            _lblSelectedFile.Text = $"Selected file: {Path.GetFileName(path)}";
        }
    }

    private void UpdateJobRoleValidationHint()
    {
        var text = _txtJobRoleId.Text.Trim();
        if (string.IsNullOrEmpty(text))
        {
            _lblJobRoleHint.ForeColor = Color.FromArgb(100, 116, 139);
            _lblJobRoleHint.Text = "Enter a positive numeric Job Role ID (>= 1).";
            return;
        }

        if (int.TryParse(text, out var id) && id >= 1)
        {
            _lblJobRoleHint.ForeColor = Color.FromArgb(5, 150, 105);
            _lblJobRoleHint.Text = $"Valid Job Role ID ({id}).";
        }
        else
        {
            _lblJobRoleHint.ForeColor = Color.FromArgb(220, 38, 38);
            _lblJobRoleHint.Text = "Job Role ID must be a positive integer (>= 1).";
        }
    }

    private void ResetFields(bool clearStatusBanners = true)
    {
        _cmbWorkPreference.SelectedIndex = 0;
        _txtJobRoleId.Text = string.Empty;
        _resumePicker.SelectedFilePath = string.Empty;
        UpdateSelectedFileSummary();
        UpdateJobRoleValidationHint();

        if (clearStatusBanners)
        {
            _pnlError.Visible = false;
            _pnlSuccess.Visible = false;
        }
    }

    private static Label MakeFieldLabel(string text) => new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
        ForeColor = Color.FromArgb(51, 65, 85),
        Text = text,
        Margin = new Padding(0, 0, 0, 2)
    };
}
