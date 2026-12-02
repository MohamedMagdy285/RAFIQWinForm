using System.Diagnostics;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Forms.OnlineCourse;

public class LessonVideoForm : Form, ILessonVideoView
{
    private readonly LessonVideoPresenter _presenter;

    private readonly TextBox _txtLessonId;
    private readonly Button _btnFetch;
    private readonly TextBox _txtVideoResult;
    private readonly Button _btnOpenBrowser;
    private readonly Button _btnClose;
    private readonly Label _lblError;

    public event EventHandler? FetchVideoRequested;
    public event EventHandler? OpenInBrowserRequested;
    public event EventHandler? CloseRequested;

    public LessonVideoForm(IOnlineCourseService courseService, IAuthManager authManager)
    {
        ClientSize = new Size(560, 320);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        Text = "Lesson Video";

        Controls.Add(new Label
        {
            Location = new Point(24, 20),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Text = "Lesson ID *"
        });

        _txtLessonId = new TextBox
        {
            Location = new Point(24, 44),
            Width = 340,
            Font = new Font("Segoe UI", 10F),
            PlaceholderText = "Enter Lesson ID (e.g. 1)"
        };
        Controls.Add(_txtLessonId);

        _btnFetch = new Button
        {
            Location = new Point(376, 42),
            Size = new Size(160, 30),
            BackColor = Color.FromArgb(30, 64, 175),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = "Get Video",
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _btnFetch.FlatAppearance.BorderSize = 0;
        _btnFetch.Click += (_, e) => FetchVideoRequested?.Invoke(this, e);
        Controls.Add(_btnFetch);

        Controls.Add(new Label
        {
            Location = new Point(24, 90),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Text = "Video URL / Response"
        });

        _txtVideoResult = new TextBox
        {
            Location = new Point(24, 114),
            Size = new Size(512, 68),
            Multiline = true,
            ReadOnly = true,
            Font = new Font("Segoe UI", 9.5F),
            BackColor = Color.FromArgb(248, 250, 252)
        };
        Controls.Add(_txtVideoResult);

        _lblError = new Label
        {
            Location = new Point(24, 190),
            Size = new Size(512, 38),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(220, 38, 38)
        };
        Controls.Add(_lblError);

        _btnClose = new Button
        {
            Location = new Point(24, 244),
            Size = new Size(100, 36),
            FlatStyle = FlatStyle.Flat,
            Text = "Close",
            Cursor = Cursors.Hand
        };
        _btnClose.Click += (_, e) => CloseRequested?.Invoke(this, e);
        Controls.Add(_btnClose);

        _btnOpenBrowser = new Button
        {
            Location = new Point(356, 244),
            Size = new Size(180, 36),
            BackColor = Color.FromArgb(5, 150, 105),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = "Open in Browser",
            Cursor = Cursors.Hand,
            Enabled = false,
            UseVisualStyleBackColor = false
        };
        _btnOpenBrowser.FlatAppearance.BorderSize = 0;
        _btnOpenBrowser.Click += (_, e) => OpenInBrowserRequested?.Invoke(this, e);
        Controls.Add(_btnOpenBrowser);

        AcceptButton = _btnFetch;
        _presenter = new LessonVideoPresenter(this, courseService, authManager);
    }

    public string LessonIdText => _txtLessonId.Text;

    public string VideoResultText
    {
        set => _txtVideoResult.Text = value;
    }

    public bool CanOpenInBrowser
    {
        set => _btnOpenBrowser.Enabled = value;
    }

    public string ErrorMessage
    {
        set => _lblError.Text = value;
    }

    public bool IsLoading
    {
        set
        {
            _btnFetch.Enabled = !value;
            _btnFetch.Text = value ? "Loading..." : "Get Video";
            _txtLessonId.Enabled = !value;
            UseWaitCursor = value;
        }
    }

    public void OpenUrlInBrowser(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            ErrorMessage = "Unable to launch the default browser for this URL.";
        }
    }

    public void CloseForm() => Close();
}
