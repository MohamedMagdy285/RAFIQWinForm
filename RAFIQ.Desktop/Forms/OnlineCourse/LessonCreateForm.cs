using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.UserControls;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.OnlineCourse;

public class LessonCreateForm : Form, ILessonCreateView
{
    private readonly LessonCreatePresenter _presenter;

    private readonly AntdUI.Input _txtTitle;
    private readonly AntdUI.Input _txtDescription;
    private readonly AntdUI.Input _txtSectionId;
    private readonly FilePickerControl _videoPicker;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;
    private readonly AntdUI.Button _btnSubmit;
    private readonly AntdUI.Button _btnCancel;

    public event EventHandler? SubmitRequested;
    public event EventHandler? CancelRequested;

    public LessonCreateForm(IOnlineCourseService courseService, IAuthManager authManager)
    {
        ClientSize = new Size(560, 550);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = RafiqTheme.Canvas;
        Text = "Add Video Lesson";

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 74,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 14, 24, 6)
        };
        var lblHeaderTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 34,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.PageTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = "Add Video Lesson"
        };
        var lblHeaderSub = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "Upload a video lesson and attach it to a course section."
        };
        header.Controls.Add(lblHeaderSub);
        header.Controls.Add(lblHeaderTitle);

        var footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 8, 24, 14)
        };
        _btnCancel = new AntdUI.Button
        {
            Dock = DockStyle.Left,
            Width = 108,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Cancel",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnCancel.Click += (_, e) => CancelRequested?.Invoke(this, e);

        _btnSubmit = new AntdUI.Button
        {
            Dock = DockStyle.Right,
            Width = 180,
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Text = "Upload Lesson",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnSubmit.Click += (_, e) => SubmitRequested?.Invoke(this, e);
        footer.Controls.Add(_btnSubmit);
        footer.Controls.Add(_btnCancel);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Canvas,
            Padding = new Padding(24, 4, 24, 12)
        };

        var card = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        card.Dock = DockStyle.Fill;
        card.Padding = new Padding(20);

        var fieldsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = RafiqTheme.Surface
        };

        var y = 4;
        fieldsPanel.Controls.Add(MakeLabel("Lesson Title *", 0, y));
        _txtTitle = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(472, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        fieldsPanel.Controls.Add(_txtTitle);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Description *", 0, y));
        _txtDescription = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(472, 76),
            Multiline = true,
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius
        };
        fieldsPanel.Controls.Add(_txtDescription);

        y += 104;
        fieldsPanel.Controls.Add(MakeLabel("Section ID *", 0, y));
        _txtSectionId = new AntdUI.Input
        {
            Location = new Point(0, y + 22),
            Size = new Size(228, 34),
            Font = RafiqTheme.BodyFont,
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "1"
        };
        fieldsPanel.Controls.Add(_txtSectionId);

        y += 62;
        fieldsPanel.Controls.Add(MakeLabel("Video File *", 0, y));
        _videoPicker = new FilePickerControl
        {
            Location = new Point(0, y + 22),
            Width = 472,
            DialogTitle = "Select Lesson Video",
            Filter = "Video Files (*.mp4;*.mov;*.avi;*.mkv)|*.mp4;*.mov;*.avi;*.mkv|All Files (*.*)|*.*"
        };
        fieldsPanel.Controls.Add(_videoPicker);

        _pnlError = new AntdUI.Panel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            Back = Color.FromArgb(254, 242, 242),
            BorderColor = Color.FromArgb(254, 202, 202),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 6, 12, 6),
            Visible = false
        };
        _lblError = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(254, 242, 242),
            Font = RafiqTheme.BodyBoldFont,
            ForeColor = RafiqTheme.ErrorRed,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _pnlError.Controls.Add(_lblError);

        card.Controls.Add(fieldsPanel);
        card.Controls.Add(_pnlError);
        body.Controls.Add(card);

        Controls.Add(body);
        Controls.Add(footer);
        Controls.Add(header);

        AcceptButton = _btnSubmit;
        _presenter = new LessonCreatePresenter(this, courseService, authManager);
    }

    public string LessonTitle => _txtTitle.Text;
    public string Description => _txtDescription.Text;
    public string? VideoFilePath => _videoPicker.SelectedFilePath;
    public string SectionIdText => _txtSectionId.Text;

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
            _btnSubmit.Loading = value;
            _btnSubmit.Text = value ? "Uploading..." : "Upload Lesson";
            _btnCancel.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public void ShowSuccessAndClose(string message)
    {
        MessageBox.Show(this, message, "Lesson Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    public void CloseForm() => Close();

    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData == Keys.Enter && _txtDescription.Focused)
            return false;
        return base.ProcessDialogKey(keyData);
    }

    private static AntdUI.Label MakeLabel(string text, int x, int y) => new()
    {
        Location = new Point(x, y),
        AutoSize = true,
        BackColor = RafiqTheme.Surface,
        Font = RafiqTheme.BodyBoldFont,
        ForeColor = RafiqTheme.TextPrimary,
        Text = text
    };
}
