using Microsoft.Extensions.DependencyInjection;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Forms.Batch;
using RAFIQ.Desktop.Presenters;
using RAFIQ.Desktop.Theme;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.UserControls;

public class BatchListControl : UserControl, IBatchListView
{
    private readonly IServiceProvider _serviceProvider;
    private readonly BatchListPresenter _presenter;

    private readonly AntdUI.Input _txtSearch;
    private readonly AntdUI.Button _btnRefresh;
    private readonly AntdUI.Button _btnViewDetails;
    private readonly DataGridView _grid;
    private readonly AntdUI.Label _lblStatus;
    private readonly AntdUI.Panel _pnlError;
    private readonly AntdUI.Label _lblError;

    private IReadOnlyList<BatchResponse> _allBatches = Array.Empty<BatchResponse>();

    public event EventHandler? LoadRequested;
    public event EventHandler<int>? BatchSelected;

    public BatchListControl(IBatchService batchService, IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        Dock = DockStyle.Fill;
        BackColor = RafiqTheme.Surface;

        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = RafiqTheme.Surface,
            Padding = new Padding(0, 2, 0, 10)
        };

        _txtSearch = new AntdUI.Input
        {
            Font = RafiqTheme.BodyFont,
            Location = new Point(0, 2),
            Size = new Size(260, 34),
            Radius = RafiqTheme.ControlRadius,
            PlaceholderText = "Filter by title or location..."
        };
        _txtSearch.TextChanged += (_, _) => ApplyFilter();

        _btnRefresh = new AntdUI.Button
        {
            Font = RafiqTheme.BodyBoldFont,
            Location = new Point(270, 2),
            Size = new Size(96, 34),
            Radius = RafiqTheme.ControlRadius,
            Text = "Refresh",
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Default
        };
        _btnRefresh.Click += (_, e) => LoadRequested?.Invoke(this, e);

        _btnViewDetails = new AntdUI.Button
        {
            Font = RafiqTheme.BodyBoldFont,
            Location = new Point(376, 2),
            Size = new Size(118, 34),
            Radius = RafiqTheme.ControlRadius,
            Text = "View Details",
            Cursor = Cursors.Hand,
            Enabled = false,
            Type = AntdUI.TTypeMini.Primary
        };
        _btnViewDetails.Click += (_, _) => OpenSelectedBatch();

        topBar.Controls.Add(_txtSearch);
        topBar.Controls.Add(_btnRefresh);
        topBar.Controls.Add(_btnViewDetails);

        _pnlError = new AntdUI.Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Back = Color.FromArgb(254, 242, 242),
            BorderColor = Color.FromArgb(254, 202, 202),
            BorderWidth = 1F,
            Radius = RafiqTheme.ControlRadius,
            Padding = new Padding(12, 6, 12, 6),
            Margin = new Padding(0, 0, 0, 8),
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

        var gridCard = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        gridCard.Dock = DockStyle.Fill;
        gridCard.Padding = new Padding(2);

        _lblStatus = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ScrollBars = ScrollBars.Both,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        RafiqTheme.StyleDataGridView(_grid);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", FillWeight = 40, MinimumWidth = 54 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "CourseTitle", HeaderText = "Course Title", FillWeight = 130, MinimumWidth = 160 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Round", HeaderText = "Round", FillWeight = 50, MinimumWidth = 64 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "BatchStatus", HeaderText = "Status", FillWeight = 70, MinimumWidth = 88 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Dates", HeaderText = "Dates", FillWeight = 120, MinimumWidth = 170 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "LocationName", HeaderText = "Location", FillWeight = 95, MinimumWidth = 120 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price", FillWeight = 60, MinimumWidth = 84 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Capacity", HeaderText = "Capacity", FillWeight = 60, MinimumWidth = 84 });

        _grid.SelectionChanged += (_, _) => _btnViewDetails.Enabled = GetSelectedBatchId().HasValue;
        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                OpenSelectedBatch();
        };

        gridCard.Controls.Add(_grid);
        gridCard.Controls.Add(_lblStatus);

        Controls.Add(gridCard);
        Controls.Add(_pnlError);
        Controls.Add(topBar);

        _presenter = new BatchListPresenter(this, batchService);
        BatchSelected += (_, batchId) => ShowBatchDetails(batchId);
        Load += (_, e) => LoadRequested?.Invoke(this, e);
    }

    public void SetBatches(IReadOnlyList<BatchResponse> batches)
    {
        _allBatches = batches ?? Array.Empty<BatchResponse>();
        ApplyFilter();
    }

    public string ErrorMessage
    {
        set
        {
            var hasError = !string.IsNullOrWhiteSpace(value);
            _lblError.Text = value;
            _pnlError.Visible = hasError;
            if (hasError)
            {
                _lblStatus.Visible = false;
                _grid.Visible = false;
            }
        }
    }

    public string EmptyMessage
    {
        set
        {
            _lblStatus.Text = value;
            var hasEmpty = !string.IsNullOrWhiteSpace(value);
            _lblStatus.Visible = hasEmpty;
            _grid.Visible = !hasEmpty;
        }
    }

    public bool IsLoading
    {
        set
        {
            _btnRefresh.Enabled = !value;
            _btnRefresh.Loading = value;
            _txtSearch.Enabled = !value;
            if (value)
            {
                _lblStatus.Text = "Loading batches...";
                _lblStatus.Visible = true;
                _grid.Visible = false;
                _btnViewDetails.Enabled = false;
            }
            UseWaitCursor = value;
        }
    }

    private void ApplyFilter()
    {
        var query = _txtSearch.Text.Trim();
        var filtered = string.IsNullOrEmpty(query)
            ? _allBatches
            : _allBatches.Where(b =>
                (!string.IsNullOrEmpty(b.CourseTitle) && b.CourseTitle.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(b.LocationName) && b.LocationName.Contains(query, StringComparison.OrdinalIgnoreCase)))
              .ToList();

        _grid.Rows.Clear();
        foreach (var batch in filtered)
        {
            _grid.Rows.Add(
                batch.Id,
                batch.CourseTitle ?? "-",
                batch.Round,
                batch.BatchStatus.ToString(),
                $"{batch.StartDate:yyyy-MM-dd} → {batch.EndDate:yyyy-MM-dd}",
                batch.LocationName ?? "-",
                $"{batch.Price:N2}",
                $"{batch.Capacity}/{batch.MaxCapacity}");
        }

        if (filtered.Count == 0 && _allBatches.Count > 0)
        {
            _lblStatus.Text = "No batches match your search.";
            _lblStatus.Visible = true;
            _grid.Visible = false;
        }
        else if (filtered.Count > 0)
        {
            _lblStatus.Visible = false;
            _grid.Visible = true;
        }

        _btnViewDetails.Enabled = GetSelectedBatchId().HasValue;
    }

    private int? GetSelectedBatchId()
    {
        if (_grid.SelectedRows.Count == 0)
            return null;

        var cellValue = _grid.SelectedRows[0].Cells["Id"].Value;
        return cellValue is int id ? id : null;
    }

    private void OpenSelectedBatch()
    {
        var batchId = GetSelectedBatchId();
        if (batchId.HasValue)
        {
            BatchSelected?.Invoke(this, batchId.Value);
        }
    }

    private void ShowBatchDetails(int batchId)
    {
        using var detailsForm = ActivatorUtilities.CreateInstance<BatchDetailsForm>(_serviceProvider, batchId);
        detailsForm.ShowDialog(FindForm());
    }
}
