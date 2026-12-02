using RAFIQ.Core.Enums;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.Instructor;

public class InstructorApplicationForm : Form, IInstructorApplicationView
{
    private readonly InstructorApplicationPresenter _presenter;

    private readonly ComboBox _cmbWorkPreference;
    private readonly TextBox _txtJobRoleId;
    private readonly FilePickerControl _resumePicker;
    private readonly Label _lblError;
    private readonly Button _btnSubmit;
    private readonly Button _btnCancel;

    public event EventHandler? SubmitRequested;
    public event EventHandler? CancelRequested;

    public InstructorApplicationForm(
        IInstructorApplicationService applicationService,
        IAuthManager authManager)
    {
        ClientSize = new Size(500, 320);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        Text = "Apply as Instructor";

        Controls.Add(MakeLabel("Work Preference *", 24, 20));
        _cmbWorkPreference = new ComboBox
        {
            Location = new Point(24, 42),
            Width = 216,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F)
        };
        _cmbWorkPreference.DataSource = Enum.GetValues<WorkPreference>();
        Controls.Add(_cmbWorkPreference);

        Controls.Add(MakeLabel("Job Role ID *", 260, 20));
        _txtJobRoleId = new TextBox
        {
            Location = new Point(260, 42),
            Width = 216,
            Font = new Font("Segoe UI", 10F),
            PlaceholderText = "1"
        };
        Controls.Add(_txtJobRoleId);

        Controls.Add(MakeLabel("Resume (PDF / Word) *", 24, 92));
        _resumePicker = new FilePickerControl
        {
            Location = new Point(24, 114),
            Width = 452,
            DialogTitle = "Select Resume",
            Filter = "Documents (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|All Files (*.*)|*.*"
        };
        Controls.Add(_resumePicker);

        _lblError = new Label
        {
            Location = new Point(24, 166),
            Size = new Size(452, 42),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(220, 38, 38)
        };
        Controls.Add(_lblError);

        _btnCancel = new Button
        {
            Location = new Point(24, 226),
            Size = new Size(100, 36),
            FlatStyle = FlatStyle.Flat,
            Text = "Cancel",
            Cursor = Cursors.Hand
        };
        _btnCancel.Click += (_, e) => CancelRequested?.Invoke(this, e);
        Controls.Add(_btnCancel);

        _btnSubmit = new Button
        {
            Location = new Point(296, 226),
            Size = new Size(180, 36),
            BackColor = Color.FromArgb(30, 64, 175),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Text = "Submit Application",
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _btnSubmit.FlatAppearance.BorderSize = 0;
        _btnSubmit.Click += (_, e) => SubmitRequested?.Invoke(this, e);
        Controls.Add(_btnSubmit);

        AcceptButton = _btnSubmit;
        _presenter = new InstructorApplicationPresenter(this, applicationService, authManager);
    }

    public string? ResumeFilePath => _resumePicker.SelectedFilePath;
    public WorkPreference SelectedWorkPreference =>
        _cmbWorkPreference.SelectedItem is WorkPreference wp ? wp : WorkPreference.Remote;
    public string JobRoleIdText => _txtJobRoleId.Text;

    public string ErrorMessage
    {
        set => _lblError.Text = value;
    }

    public bool IsLoading
    {
        set
        {
            _btnSubmit.Enabled = !value;
            _btnSubmit.Text = value ? "Submitting..." : "Submit Application";
            _btnCancel.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public void ShowSuccessAndClose(string message)
    {
        MessageBox.Show(this, message, "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    public void CloseForm() => Close();

    private static Label MakeLabel(string text, int x, int y) => new()
    {
        Location = new Point(x, y),
        AutoSize = true,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
        ForeColor = Color.FromArgb(51, 65, 85),
        Text = text
    };
}
