using System.Diagnostics;
using System.Media;
using TrafficViolationSystem.Controls;
using TrafficViolationSystem.Data;
using TrafficViolationSystem.Models;
using TrafficViolationSystem.Simulation;
using TrafficViolationSystem_.Presenters;

namespace TrafficViolationSystem.Forms;

public partial class MainForm : Form, IMainView
{
    private readonly MainPresenter _presenter;
    private readonly System.Windows.Forms.Timer _gameTimer;
    private readonly System.Windows.Forms.Timer _alertResetTimer;
    private readonly Stopwatch _stopwatch = new();

    private RoadCanvas _roadCanvas = null!;
    private Panel _alertPanel = null!;
    private Label _lblAlertTitle = null!;
    private Label _lblAlertDetails = null!;
    private Button _btnTogglePause = null!;
    private Label _lblProbValue = null!;
    private Label _lblTrafficValue = null!;
    private TextBox _txtSearchPlate = null!;
    private ComboBox _cmbFilterType = null!;
    private DataGridView _dgvViolations = null!;
    private Label _lblStats = null!;

    public SimulationEngine Engine
    {
        set => _roadCanvas.Engine = value;
    }

    public string SearchPlateQuery => _txtSearchPlate.Text;
    public string SelectedViolationFilter => _cmbFilterType.SelectedItem?.ToString() ?? "Усі порушення";

    public MainForm()
    {
        InitializeComponent();
        SetupCustomInterface();

        // Ініціалізація компонентів архітектури та зв'язування через MVP
        var engine = new SimulationEngine();
        var repository = new JsonViolationRepository();
        _presenter = new MainPresenter(this, engine, repository);

        // Таймер ігрового циклу (~60 кадрів/сек)
        _gameTimer = new System.Windows.Forms.Timer { Interval = 16 };
        _gameTimer.Tick += GameTimer_Tick;
        _stopwatch.Start();
        _gameTimer.Start();

        // Таймер повернення банера сповіщень у спокійний стан через 3.5 сек
        _alertResetTimer = new System.Windows.Forms.Timer { Interval = 3500 };
        _alertResetTimer.Tick += (_, _) =>
        {
            _alertPanel.BackColor = Color.FromArgb(40, 44, 52);
            _lblAlertTitle.ForeColor = Color.LightGray;
            _alertResetTimer.Stop();
        };
    }

    private void SetupCustomInterface()
    {
        Text = "Інформаційна система автоматичної фіксації порушень ПДР";
        ClientSize = new Size(1200, 624);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(242, 244, 248);
        Font = new Font("Segoe UI", 9.5f);

        // 1. Ліва панель: 2D-симулятор перехрестя (600x600)
        _roadCanvas = new RoadCanvas
        {
            Location = new Point(12, 12),
            Size = new Size(600, 600)
        };
        Controls.Add(_roadCanvas);

        int rightX = 626;
        int rightWidth = 562;

        // 2. Блок оперативних сповіщень про правопорушення
        _alertPanel = new Panel
        {
            Location = new Point(rightX, 12),
            Size = new Size(rightWidth, 68),
            BackColor = Color.FromArgb(40, 44, 52),
            Padding = new Padding(12, 8, 12, 8)
        };

        _lblAlertTitle = new Label
        {
            Text = "МОНІТОРИНГ АКТИВНИЙ — ОЧІКУВАННЯ ДАНИХ З КАМЕР",
            ForeColor = Color.LightGray,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Location = new Point(12, 8),
            Size = new Size(rightWidth - 24, 20)
        };

        _lblAlertDetails = new Label
        {
            Text = "Порушень за поточний цикл не зафіксовано.",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f),
            Location = new Point(12, 32),
            Size = new Size(rightWidth - 24, 26)
        };

        _alertPanel.Controls.Add(_lblAlertTitle);
        _alertPanel.Controls.Add(_lblAlertDetails);
        Controls.Add(_alertPanel);

        // 3. Панель керування параметрами симуляції
        var grpControls = new GroupBox
        {
            Text = "Параметри імітаційної моделі",
            Location = new Point(rightX, 88),
            Size = new Size(rightWidth, 125),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };

        _btnTogglePause = new Button
        {
            Text = "Пауза",
            Location = new Point(14, 26),
            Size = new Size(115, 34),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnTogglePause.Click += (_, _) =>
        {
            bool isRunning = _presenter.ToggleSimulation();
            _btnTogglePause.Text = isRunning ? "Пауза" : "Продовжити";
            _btnTogglePause.BackColor = isRunning
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(22, 163, 74);
        };

        var btnResetRoad = new Button
        {
            Text = "Очистити дорогу",
            Location = new Point(138, 26),
            Size = new Size(135, 34),
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f),
            Cursor = Cursors.Hand
        };
        btnResetRoad.Click += (_, _) => _presenter.ResetRoad();

        // Повзунок ймовірності порушень
        _lblProbValue = new Label
        {
            Text = "Ймовірність порушень: 25%",
            Location = new Point(290, 22),
            Size = new Size(255, 20),
            Font = new Font("Segoe UI", 9f)
        };

        var trkProbability = new TrackBar
        {
            Location = new Point(286, 42),
            Size = new Size(260, 30),
            Minimum = 0,
            Maximum = 100,
            Value = 25,
            TickFrequency = 10
        };
        trkProbability.Scroll += (_, _) =>
        {
            _lblProbValue.Text = $"Ймовірність порушень: {trkProbability.Value}%";
            _presenter.SetViolationProbability(trkProbability.Value);
        };

        // Повзунок інтенсивності трафіку
        _lblTrafficValue = new Label
        {
            Text = "Інтервал появи авто: 1.6 сек",
            Location = new Point(14, 78),
            Size = new Size(255, 20),
            Font = new Font("Segoe UI", 9f)
        };

        var trkTraffic = new TrackBar
        {
            Location = new Point(286, 76),
            Size = new Size(260, 30),
            Minimum = 6,  // 0.6 сек
            Maximum = 35, // 3.5 сек
            Value = 16,   // 1.6 сек
            TickFrequency = 5
        };
        trkTraffic.Scroll += (_, _) =>
        {
            float sec = trkTraffic.Value / 10f;
            _lblTrafficValue.Text = $"Інтервал появи авто: {sec:0.0} сек";
            _presenter.SetSpawnInterval(sec);
        };

        grpControls.Controls.AddRange([
            _btnTogglePause, btnResetRoad,
            _lblProbValue, trkProbability,
            _lblTrafficValue, trkTraffic
        ]);
        Controls.Add(grpControls);

        // 4. Панель пошуку та фільтрації журналу
        _txtSearchPlate = new TextBox
        {
            Location = new Point(rightX, 223),
            Size = new Size(210, 27),
            PlaceholderText = "Пошук за держномером..."
        };
        _txtSearchPlate.TextChanged += (_, _) => _presenter.RefreshViolationsView();

        _cmbFilterType = new ComboBox
        {
            Location = new Point(rightX + 218, 223),
            Size = new Size(205, 27),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbFilterType.Items.AddRange(["Усі порушення", "Проїзд на червоний", "Перевищення швидкості"]);
        _cmbFilterType.SelectedIndex = 0;
        _cmbFilterType.SelectedIndexChanged += (_, _) => _presenter.RefreshViolationsView();

        var btnClearHistory = new Button
        {
            Text = "Очистити базу",
            Location = new Point(rightX + 431, 222),
            Size = new Size(131, 27),
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnClearHistory.Click += (_, _) =>
        {
            if (MessageBox.Show("Видалити всі записи про порушення з бази?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _presenter.ClearHistory();
            }
        };

        Controls.AddRange([_txtSearchPlate, _cmbFilterType, btnClearHistory]);

        // 5. Таблиця зафіксованих правопорушень
        _dgvViolations = new DataGridView
        {
            Location = new Point(rightX, 258),
            Size = new Size(rightWidth, 322),
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Font = new Font("Segoe UI", 8.5f)
        };
        Controls.Add(_dgvViolations);

        // 6. Нижній рядок статистики
        _lblStats = new Label
        {
            Location = new Point(rightX, 588),
            Size = new Size(rightWidth, 24),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Text = "Усього постанов: 0 | Загальна сума штрафів: 0 грн"
        };
        Controls.Add(_lblStats);
    }

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        float deltaTime = (float)_stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

        // Обмежуємо крок часу, щоб при перетягуванні вікна машини не "телепортувалися"
        if (deltaTime > 0.05f) deltaTime = 0.05f;

        _presenter.OnSimulationTick(deltaTime);
    }

    public void RenderScene() => _roadCanvas.Invalidate();

    public void UpdateViolationsTable(List<Violation> violations)
    {
        _dgvViolations.DataSource = null;
        _dgvViolations.DataSource = violations;

        if (_dgvViolations.Columns.Count > 0)
        {
            _dgvViolations.Columns[nameof(Violation.Id)].FillWeight = 14;
            _dgvViolations.Columns[nameof(Violation.Timestamp)].FillWeight = 20;
            _dgvViolations.Columns[nameof(Violation.Timestamp)].DefaultCellStyle.Format = "HH:mm:ss dd.MM";
            _dgvViolations.Columns[nameof(Violation.LicensePlate)].FillWeight = 18;
            _dgvViolations.Columns[nameof(Violation.Description)].FillWeight = 34;
            _dgvViolations.Columns[nameof(Violation.RecordedSpeed)].FillWeight = 14;
            _dgvViolations.Columns[nameof(Violation.FineAmount)].FillWeight = 15;
            _dgvViolations.Columns[nameof(Violation.FineAmount)].DefaultCellStyle.Format = "N0";
        }
    }

    public void UpdateStatistics(int totalCount, decimal totalFines)
    {
        _lblStats.Text = $"Усього постанов: {totalCount}   |   Загальна сума штрафів: {totalFines:N0} грн";
    }

    public void ShowViolationAlert(Violation violation)
    {
        SystemSounds.Beep.Play();

        _alertPanel.BackColor = Color.FromArgb(185, 28, 28);
        _lblAlertTitle.ForeColor = Color.FromArgb(254, 240, 138);
        _lblAlertTitle.Text = $"ЗАФІКСОВАНО ПРАВОПОРУШЕННЯ!  [{violation.Timestamp:HH:mm:ss}]  Авто: {violation.LicensePlate}";
        _lblAlertDetails.Text = $"{violation.Description} — Штраф: {violation.FineAmount:N0} грн ({violation.RecordedSpeed} км/год)";

        _alertResetTimer.Stop();
        _alertResetTimer.Start();
    }
}