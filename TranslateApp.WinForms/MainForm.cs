using TranslateApp.WinForms.Services;
using TranslateApp.WinForms.Theme;

namespace TranslateApp.WinForms;

public class MainForm : Form
{
    private readonly TranslationApiClient _apiClient = new();

    private static readonly Dictionary<string, string> Languages = new()
    {
        { "tr", "Türkçe" },
        { "en", "İngilizce" },
        { "de", "Almanca" },
        { "fr", "Fransızca" },
        { "es", "İspanyolca" }
    };

    // Controls
    private Panel _topBar = null!;
    private Label _appTitle = null!;
    private Button _themeBtn = null!;
    private ComboBox _sourceLangCombo = null!;
    private Button _swapBtn = null!;
    private ComboBox _targetLangCombo = null!;
    private RichTextBox _sourceText = null!;
    private RichTextBox _targetText = null!;
    private Button _translateBtn = null!;
    private Label _statusLabel = null!;
    private Panel _langBar = null!;
    private Panel _textPanel = null!;
    private Panel _leftPanel = null!;
    private Panel _rightPanel = null!;

    public MainForm()
    {
        InitializeComponent();
        ApplyTheme();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "TranslateApp";
        Size = new Size(920, 580);
        MinimumSize = new Size(780, 500);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10f);
        FormBorderStyle = FormBorderStyle.Sizable;

        // ── Top Bar ──────────────────────────────────────────
        _topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            Padding = new Padding(18, 0, 18, 0)
        };

        _appTitle = new Label
        {
            Text = "TranslateApp",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Left
        };
        CenterVertically(_appTitle, _topBar.Height);

        _themeBtn = CreateFlatButton("☀ Açık Tema", 130, 34);
        _themeBtn.Dock = DockStyle.Right;
        _themeBtn.Click += ThemeBtn_Click;

        _topBar.Controls.Add(_appTitle);
        _topBar.Controls.Add(_themeBtn);

        // ── Language Bar ─────────────────────────────────────
        _langBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(18, 8, 18, 8)
        };

        _sourceLangCombo = CreateLangCombo();
        _sourceLangCombo.Dock = DockStyle.Left;
        _sourceLangCombo.Width = 180;
        PopulateLangCombo(_sourceLangCombo, "tr");

        _swapBtn = CreateFlatButton("⇄", 46, 34);
        _swapBtn.Dock = DockStyle.Left;
        _swapBtn.Font = new Font("Segoe UI", 13f);
        _swapBtn.Click += SwapBtn_Click;

        _targetLangCombo = CreateLangCombo();
        _targetLangCombo.Dock = DockStyle.Left;
        _targetLangCombo.Width = 180;
        PopulateLangCombo(_targetLangCombo, "en");

        _langBar.Controls.Add(_targetLangCombo);
        _langBar.Controls.Add(_swapBtn);
        _langBar.Controls.Add(_sourceLangCombo);

        // ── Text Area Panel ───────────────────────────────────
        _textPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18, 8, 18, 8) };

        _leftPanel = new Panel { Dock = DockStyle.Left, Padding = new Padding(0, 0, 6, 0) };
        _rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6, 0, 0, 0) };

        _sourceText = CreateTextBox(readOnly: false);
        _sourceText.Dock = DockStyle.Fill;
        _sourceText.KeyDown += SourceText_KeyDown;

        _targetText = CreateTextBox(readOnly: true);
        _targetText.Dock = DockStyle.Fill;

        _leftPanel.Controls.Add(_sourceText);
        _rightPanel.Controls.Add(_targetText);
        _textPanel.Controls.Add(_rightPanel);
        _textPanel.Controls.Add(_leftPanel);

        // ── Bottom Bar ────────────────────────────────────────
        var bottomBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 54,
            Padding = new Padding(18, 8, 18, 8)
        };

        _translateBtn = CreateFlatButton("Çevir  →", 130, 38);
        _translateBtn.Dock = DockStyle.Right;
        _translateBtn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        _translateBtn.Click += TranslateBtn_Click;

        _statusLabel = new Label
        {
            Text = "",
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9f)
        };

        bottomBar.Controls.Add(_statusLabel);
        bottomBar.Controls.Add(_translateBtn);

        // ── Compose Form ──────────────────────────────────────
        Controls.Add(_textPanel);
        Controls.Add(bottomBar);
        Controls.Add(_langBar);
        Controls.Add(_topBar);

        ResumeLayout(false);

        Resize += (_, _) => UpdatePanelWidths();
        Load += (_, _) => UpdatePanelWidths();
    }

    private void UpdatePanelWidths()
    {
        var available = _textPanel.ClientSize.Width - _textPanel.Padding.Horizontal;
        _leftPanel.Width = available / 2;
    }

    // ── Theme ─────────────────────────────────────────────────
    private void ApplyTheme()
    {
        BackColor = AppTheme.Background;
        _topBar.BackColor = AppTheme.Surface;
        _appTitle.ForeColor = AppTheme.TextColor;
        _appTitle.BackColor = AppTheme.Surface;

        StyleButton(_themeBtn);
        _themeBtn.Text = AppTheme.Current == ThemeMode.Light ? "🌙 Koyu Tema" : "☀ Açık Tema";

        _langBar.BackColor = AppTheme.Background;
        StyleCombo(_sourceLangCombo);
        StyleCombo(_targetLangCombo);
        StyleButton(_swapBtn);

        _textPanel.BackColor = AppTheme.Background;
        _leftPanel.BackColor = AppTheme.Background;
        _rightPanel.BackColor = AppTheme.Background;
        StyleTextBox(_sourceText);
        StyleTextBox(_targetText);

        var bottomBar = Controls.OfType<Panel>().First(p => p.Dock == DockStyle.Bottom);
        bottomBar.BackColor = AppTheme.Surface;
        StyleButton(_translateBtn);
        _statusLabel.ForeColor = AppTheme.SubText;
        _statusLabel.BackColor = AppTheme.Surface;
    }

    private void StyleButton(Button btn)
    {
        btn.BackColor = AppTheme.Accent;
        btn.ForeColor = AppTheme.ButtonText;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(AppTheme.Accent, 0.2f);
        btn.Cursor = Cursors.Hand;
    }

    private void StyleCombo(ComboBox combo)
    {
        combo.BackColor = AppTheme.Surface;
        combo.ForeColor = AppTheme.TextColor;
        combo.FlatStyle = FlatStyle.Flat;
    }

    private void StyleTextBox(RichTextBox rtb)
    {
        rtb.BackColor = AppTheme.Surface;
        rtb.ForeColor = AppTheme.TextColor;
        rtb.BorderStyle = BorderStyle.None;
    }

    private void ThemeBtn_Click(object? sender, EventArgs e)
    {
        AppTheme.Toggle();
        ApplyTheme();
    }

    // ── Translate ─────────────────────────────────────────────
    private async void TranslateBtn_Click(object? sender, EventArgs e)
    {
        await DoTranslateAsync();
    }

    private async void SourceText_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await DoTranslateAsync();
        }
    }

    private async Task DoTranslateAsync()
    {
        var text = _sourceText.Text.Trim();
        if (string.IsNullOrEmpty(text))
        {
            SetStatus("Lütfen çevrilecek metni girin.", isError: true);
            return;
        }

        var sourceLang = ((KeyValuePair<string, string>)_sourceLangCombo.SelectedItem!).Key;
        var targetLang = ((KeyValuePair<string, string>)_targetLangCombo.SelectedItem!).Key;

        _translateBtn.Enabled = false;
        SetStatus("Çeviriliyor...", isError: false);

        try
        {
            var result = await _apiClient.TranslateAsync(text, sourceLang, targetLang);
            _targetText.Text = result;
            SetStatus("", isError: false);
        }
        catch (HttpRequestException)
        {
            SetStatus("API'ye ulaşılamadı. API sunucusunun çalıştığından emin olun.", isError: true);
        }
        catch (TaskCanceledException)
        {
            SetStatus("İstek zaman aşımına uğradı. İnternet bağlantınızı kontrol edin.", isError: true);
        }
        catch (Exception ex)
        {
            SetStatus($"Hata: {ex.Message}", isError: true);
        }
        finally
        {
            _translateBtn.Enabled = true;
        }
    }

    private void SwapBtn_Click(object? sender, EventArgs e)
    {
        var srcIdx = _sourceLangCombo.SelectedIndex;
        var tgtIdx = _targetLangCombo.SelectedIndex;
        _sourceLangCombo.SelectedIndex = tgtIdx;
        _targetLangCombo.SelectedIndex = srcIdx;

        (_sourceText.Text, _targetText.Text) = (_targetText.Text, _sourceText.Text);
    }

    // ── Helpers ───────────────────────────────────────────────
    private void SetStatus(string message, bool isError)
    {
        _statusLabel.Text = message;
        _statusLabel.ForeColor = isError ? Color.FromArgb(220, 50, 50) : AppTheme.SubText;
    }

    private static Button CreateFlatButton(string text, int width, int height) => new()
    {
        Text = text,
        Width = width,
        Height = height,
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand,
        TextAlign = ContentAlignment.MiddleCenter
    };

    private static ComboBox CreateLangCombo() => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Height = 34,
        Cursor = Cursors.Hand
    };

    private void PopulateLangCombo(ComboBox combo, string selectedKey)
    {
        foreach (var lang in Languages)
            combo.Items.Add(lang);
        combo.DisplayMember = "Value";
        combo.ValueMember = "Key";
        combo.SelectedIndex = Languages.Keys.ToList().IndexOf(selectedKey);
    }

    private static RichTextBox CreateTextBox(bool readOnly) => new()
    {
        ReadOnly = readOnly,
        ScrollBars = RichTextBoxScrollBars.Vertical,
        Font = new Font("Segoe UI", 11f),
        Padding = new Padding(8),
        BorderStyle = BorderStyle.None,
        AcceptsTab = false
    };

    private static void CenterVertically(Control control, int parentHeight)
    {
        control.Top = (parentHeight - control.Height) / 2;
    }
}
