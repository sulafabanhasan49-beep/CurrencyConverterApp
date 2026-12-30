using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public class MainForm : Form
    {
        private readonly CurrencyManager _manager;

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlTopBar;
        private bool _sidebarExpanded = true;

        private Button btnToggleMenu;
        private Button btnHome;
        private Button btnRates;
        private Button btnConvert;
        private Button btnFavorites;
        private Button btnHistory;
        private Button btnLogout;

        public MainForm(CurrencyManager manager)
        {
            _manager = manager;
            BuildLayout();
            ShowHomeView();
        }

        private void BuildLayout()
        {
            Text = "Currency Converter Application - نظام تحويل العملات";
            Size = new Size(1120, 700);
            MinimumSize = new Size(920, 580);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(245, 247, 250);

            pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(24, 58, 108)
            };

            Label lblAppTitle = new Label
            {
                Text = "نظام تحويل العملات | Currency Converter Application",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 18, 0)
            };
            pnlTopBar.Controls.Add(lblAppTitle);

            pnlSidebar = new Panel
            {
                Dock = DockStyle.Right,
                Width = 230,
                BackColor = Color.FromArgb(33, 47, 69)
            };

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(16)
            };

            btnToggleMenu = CreateNavButton("القائمة", "☰", (s, e) => ToggleSidebar());
            btnHome = CreateNavButton("الرئيسية", "🏠", (s, e) => ShowHomeView());
            btnRates = CreateNavButton("أسعار العملات", "📊", (s, e) => ShowRatesView());
            btnConvert = CreateNavButton("تحويل العملات", "💱", (s, e) => ShowConvertView(null, null));
            btnFavorites = CreateNavButton("المفضلة", "⭐", (s, e) => ShowFavoritesView());
            btnHistory = CreateNavButton("التحليل التاريخي", "📈", (s, e) => ShowHistoryView());
            btnLogout = CreateNavButton("تسجيل الخروج", "🚪", (s, e) => Logout());

            btnLogout.Dock = DockStyle.Bottom;
            btnHistory.Dock = DockStyle.Top;
            btnFavorites.Dock = DockStyle.Top;
            btnConvert.Dock = DockStyle.Top;
            btnRates.Dock = DockStyle.Top;
            btnHome.Dock = DockStyle.Top;
            btnToggleMenu.Dock = DockStyle.Top;

            pnlSidebar.Controls.AddRange(new Control[]
            {
                btnLogout, btnHistory, btnFavorites, btnConvert, btnRates, btnHome, btnToggleMenu
            });

            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTopBar);
        }

        private Button CreateNavButton(string text, string icon, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = $"{icon}  {text}",
                Tag = new Tuple<string, string>(text, icon),
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(33, 47, 69),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 14, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private void ToggleSidebar()
        {
            _sidebarExpanded = !_sidebarExpanded;
            pnlSidebar.Width = _sidebarExpanded ? 230 : 68;

            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn && btn.Tag is Tuple<string, string> meta)
                {
                    btn.Text = _sidebarExpanded ? $"{meta.Item2}  {meta.Item1}" : meta.Item2;
                    btn.TextAlign = _sidebarExpanded ? ContentAlignment.MiddleRight : ContentAlignment.MiddleCenter;
                    btn.Padding = _sidebarExpanded ? new Padding(0, 0, 14, 0) : Padding.Empty;
                }
            }
        }

        private void LoadView(Control view)
        {
            pnlContent.Controls.Clear();
            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(view);
        }

        private void Logout()
        {
            _manager.ClearFavorites();
            Close();
        }

        // 1. الصفحة الرئيسية
        private void ShowHomeView()
        {
            var panel = new Panel { BackColor = Color.White, Padding = new Padding(28) };
            var lblTitle = new Label
            {
                Text = "مرحباً بك في نظام تحويل العملات",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 58, 108),
                Dock = DockStyle.Top,
                Height = 55
            };
            var lblDesc = new Label
            {
                Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً\nاختر إحدى الوظائف من القائمة الجانبية:\n" +
                       "• أسعار العملات: استعراض الأسعار اليومية واستيراد ملفات JSON.\n" +
                       "• تحويل العملات: تحويل المبالغ بأحدث الأسعار وحفظ الأزواج المفضلة.\n" +
                       "• المفضلة: إعادة استخدام أزواج العملات المحفوظة مؤقتاً.\n" +
                       "• التحليل التاريخي: تحليل تغير العملات مقابل الدولار عبر فترة زمنية.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(60, 70, 85),
                Dock = DockStyle.Fill
            };
            panel.Controls.Add(lblDesc);
            panel.Controls.Add(lblTitle);
            LoadView(panel);
        }

        // 2. شاشة أسعار العملات
        private void ShowRatesView()
        {
            var panel = new Panel { BackColor = Color.White, Padding = new Padding(16) };

            var topBar = new Panel { Dock = DockStyle.Top, Height = 52 };
            var btnImport = new Button
            {
                Text = "استيراد JSON",
                Width = 130,
                Height = 36,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(29, 112, 184),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            var lblDate = new Label { Text = "التاريخ:", Dock = DockStyle.Right, Width = 65, TextAlign = ContentAlignment.MiddleRight };
            var cmbDates = new ComboBox { Dock = DockStyle.Right, Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblCount = new Label { Text = "عدد العملات: 0", Dock = DockStyle.Left, Width = 180, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) };

            topBar.Controls.AddRange(new Control[] { lblCount, cmbDates, lblDate, btnImport });

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الرمز", DataPropertyName = "Code", FillWeight = 25 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "العملة", DataPropertyName = "Name", FillWeight = 45 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "لكل دولار", DataPropertyName = "Rate", FillWeight = 30 });
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Action refreshDates = () =>
            {
                var dates = _manager.Archive.Keys.Reverse().ToList();
                cmbDates.DataSource = dates.Select(d => d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)).ToList();
                if (cmbDates.Items.Count > 0)
                    cmbDates.SelectedIndex = 0;
                else
                {
                    grid.DataSource = null;
                    lblCount.Text = "عدد العملات: 0";
                }
            };

            cmbDates.SelectedIndexChanged += (s, e) =>
            {
                if (cmbDates.SelectedItem == null) return;
                DateTime selectedDate = DateTime.ParseExact(cmbDates.SelectedItem.ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                if (!_manager.Archive.TryGetValue(selectedDate, out var dayData)) return;

                var rows = dayData.Rates.OrderBy(r => r.Key == "USD" ? 0 : 1).ThenBy(r => r.Key)
                    .Select(r => new
                    {
                        Code = r.Key,
                        Name = GetCurrencyArabicName(r.Key),
                        Rate = r.Value.ToString("N4", CultureInfo.InvariantCulture)
                    }).ToList();

                grid.DataSource = rows;
                lblCount.Text = $"عدد العملات: {rows.Count} | التاريخ: {selectedDate:dd-MM-yyyy}";
            };

            btnImport.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog { Filter = "JSON Files (*.json)|*.json", Multiselect = true })
                {
                    if (ofd.ShowDialog() != DialogResult.OK) return;
                    int imported = 0;
                    foreach (string file in ofd.FileNames)
                    {
                        if (_manager.ImportJsonFile(file)) imported++;
                    }
                    refreshDates();
                    MessageBox.Show(imported > 0 ? $"تم استيراد {imported} ملف بنجاح." : "تعذر استيراد الملفات أو محتواها غير صالح.", "استيراد JSON");
                }
            };

            panel.Controls.Add(grid);
            panel.Controls.Add(topBar);
            LoadView(panel);
            refreshDates();
        }

        // 3. شاشة تحويل العملات
        private void ShowConvertView(string presetFrom, string presetTo)
        {
            var panel = new Panel { BackColor = Color.White, Padding = new Padding(24) };
            var latestDate = _manager.GetLatestDate();

            if (latestDate == null)
            {
                panel.Controls.Add(new Label { Text = "لا توجد ملفات أسعار متوفرة. يرجى استيراد ملف JSON أولاً.", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 13F) });
                LoadView(panel);
                return;
            }

            var rates = _manager.Archive[latestDate.Value].Rates;
            var codes = rates.Keys.OrderBy(k => k == "USD" ? 0 : 1).ThenBy(k => k).ToList();

            var lblHeader = new Label
            {
                Text = $"أحدث تاريخ للأسعار: {latestDate.Value:dd-MM-yyyy}",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(24, 16),
                Size = new Size(400, 32)
            };

            var cmbFrom = new ComboBox { Location = new Point(460, 80), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = codes.ToList() };
            var btnSwap = new Button { Text = "تبديل العملات", Location = new Point(330, 78), Size = new Size(115, 32) };
            var cmbTo = new ComboBox { Location = new Point(135, 80), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = codes.ToList() };

            var lblAmount = new Label { Text = "المبلغ:", Location = new Point(650, 135), Width = 90 };
            var txtAmount = new TextBox { Text = "100", Location = new Point(460, 132), Width = 180 };

            var lblResultTitle = new Label { Text = "المبلغ بعد التحويل:", Location = new Point(650, 185), Width = 130 };
            var txtResult = new TextBox { ReadOnly = true, Location = new Point(460, 182), Width = 180 };

            var lblUnitRate = new Label { Location = new Point(135, 185), Size = new Size(310, 30), Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) };

            var btnConvert = new Button { Text = "تحويل", Location = new Point(460, 235), Size = new Size(120, 38), BackColor = Color.FromArgb(29, 112, 184), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnAddFav = new Button { Text = "إضافة للمفضلة", Location = new Point(320, 235), Size = new Size(125, 38) };

            Action calculate = () =>
            {
                if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
                string from = cmbFrom.SelectedItem.ToString();
                string to = cmbTo.SelectedItem.ToString();

                if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount) || amount < 0m)
                {
                    txtResult.Text = "";
                    lblUnitRate.Text = "أدخل مبلغاً رقمياً غير سالب.";
                    return;
                }

                decimal result = _manager.Convert(amount, from, to, latestDate.Value);
                decimal unitRate = _manager.Convert(1m, from, to, latestDate.Value);
                txtResult.Text = result.ToString("N4", CultureInfo.InvariantCulture);
                lblUnitRate.Text = $"1 {from} = {unitRate:N4} {to}";
            };

            btnConvert.Click += (s, e) => calculate();
            txtAmount.TextChanged += (s, e) => calculate();
            cmbFrom.SelectedIndexChanged += (s, e) => calculate();
            cmbTo.SelectedIndexChanged += (s, e) => calculate();

            btnSwap.Click += (s, e) =>
            {
                var tmp = cmbFrom.SelectedItem;
                cmbFrom.SelectedItem = cmbTo.SelectedItem;
                cmbTo.SelectedItem = tmp;
                calculate();
            };

            btnAddFav.Click += (s, e) =>
            {
                string from = cmbFrom.SelectedItem?.ToString();
                string to = cmbTo.SelectedItem?.ToString();
                bool added = _manager.AddToFavorites(from, to);
                MessageBox.Show(added ? "تمت إضافة الزوج إلى المفضلة." : "الزوج موجود مسبقاً أو غير صالح.", "المفضلة");
            };

            if (!string.IsNullOrWhiteSpace(presetFrom) && codes.Contains(presetFrom)) cmbFrom.SelectedItem = presetFrom;
            else if (codes.Contains("USD")) cmbFrom.SelectedItem = "USD";

            if (!string.IsNullOrWhiteSpace(presetTo) && codes.Contains(presetTo)) cmbTo.SelectedItem = presetTo;
            else if (codes.Contains("ILS")) cmbTo.SelectedItem = "ILS";

            panel.Controls.AddRange(new Control[]
            {
                lblHeader, cmbFrom, btnSwap, cmbTo, lblAmount, txtAmount,
                lblResultTitle, txtResult, lblUnitRate, btnConvert, btnAddFav
            });
            LoadView(panel);
            calculate();
        }

        // 4. شاشة التحويلات المفضلة
        private void ShowFavoritesView()
        {
            var panel = new Panel { BackColor = Color.White, Padding = new Padding(16) };
            var topBar = new Panel { Dock = DockStyle.Top, Height = 48 };
            var btnUse = new Button { Text = "استخدام الزوج", Dock = DockStyle.Right, Width = 130, BackColor = Color.FromArgb(29, 112, 184), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnDelete = new Button { Text = "حذف المحدد", Dock = DockStyle.Right, Width = 130 };
            topBar.Controls.AddRange(new Control[] { btnDelete, btnUse });

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "من عملة", DataPropertyName = "FromCurrency", FillWeight = 50 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "إلى عملة", DataPropertyName = "ToCurrency", FillWeight = 50 });
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Action reload = () =>
            {
                grid.DataSource = _manager.Favorites.Select(f => new { f.FromCurrency, f.ToCurrency }).ToList();
            };

            Action useSelected = () =>
            {
                if (grid.CurrentRow == null || grid.CurrentRow.Index < 0) return;
                var pair = _manager.Favorites[grid.CurrentRow.Index];
                ShowConvertView(pair.FromCurrency, pair.ToCurrency);
            };

            btnUse.Click += (s, e) => useSelected();
            btnDelete.Click += (s, e) =>
            {
                if (grid.CurrentRow == null || grid.CurrentRow.Index < 0) return;
                _manager.RemoveFromFavorites(grid.CurrentRow.Index);
                reload();
            };

            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) useSelected();
            };

            panel.Controls.Add(grid);
            panel.Controls.Add(topBar);
            LoadView(panel);
            reload();
        }

        // 5. شاشة التحليل التاريخي
        private void ShowHistoryView()
        {
            var panel = new Panel { BackColor = Color.White, Padding = new Padding(16) };
            var allDates = _manager.Archive.Keys.ToList();

            var topBar = new Panel { Dock = DockStyle.Top, Height = 50 };
            var cmbFromDate = new ComboBox { Dock = DockStyle.Right, Width = 135, DropDownStyle = ComboBoxStyle.DropDownList };
            var cmbToDate = new ComboBox { Dock = DockStyle.Right, Width = 135, DropDownStyle = ComboBoxStyle.DropDownList };
            var cmbCurrency = new ComboBox { Dock = DockStyle.Right, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            var btnPlot = new Button { Text = "عرض الرسم", Dock = DockStyle.Right, Width = 120, BackColor = Color.FromArgb(29, 112, 184), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            var dateLabels = allDates.Select(d => d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)).ToList();
            cmbFromDate.DataSource = dateLabels.ToList();
            cmbToDate.DataSource = dateLabels.ToList();
            if (cmbToDate.Items.Count > 0) cmbToDate.SelectedIndex = cmbToDate.Items.Count - 1;

            var currencies = allDates.SelectMany(d => _manager.Archive[d].Rates.Keys).Distinct().Where(c => c != "USD").OrderBy(c => c).ToList();
            cmbCurrency.DataSource = currencies;
            if (currencies.Contains("ILS")) cmbCurrency.SelectedItem = "ILS";

            topBar.Controls.AddRange(new Control[] { btnPlot, cmbCurrency, cmbToDate, cmbFromDate });

            var lblStats = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            List<Tuple<DateTime, decimal>> points = new List<Tuple<DateTime, decimal>>();
            var chartPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 252, 255) };

            chartPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                if (points.Count == 0) return;

                int padL = 65, padR = 30, padT = 30, padB = 45;
                int w = Math.Max(100, chartPanel.Width - padL - padR);
                int h = Math.Max(100, chartPanel.Height - padT - padB);

                decimal minVal = points.Min(p => p.Item2);
                decimal maxVal = points.Max(p => p.Item2);
                decimal range = maxVal == minVal ? 0.01m : (maxVal - minVal);

                using (var axisPen = new Pen(Color.Gray, 1.5f))
                {
                    g.DrawLine(axisPen, padL, padT, padL, padT + h);
                    g.DrawLine(axisPen, padL, padT + h, padL + w, padT + h);
                }

                PointF[] screenPts = new PointF[points.Count];
                for (int i = 0; i < points.Count; i++)
                {
                    float x = padL + (points.Count == 1 ? w / 2f : (float)i / (points.Count - 1) * w);
                    float normY = (float)((points[i].Item2 - minVal) / range);
                    float y = padT + h - (normY * h);
                    screenPts[i] = new PointF(x, y);

                    g.DrawString(points[i].Item1.ToString("dd-MM"), Font, Brushes.Black, x - 18, padT + h + 8);
                    g.FillEllipse(Brushes.DodgerBlue, x - 4, y - 4, 8, 8);
                }

                if (screenPts.Length > 1)
                {
                    using (var linePen = new Pen(Color.FromArgb(29, 112, 184), 2.5f))
                        g.DrawLines(linePen, screenPts);
                }
            };

            btnPlot.Click += (s, e) =>
            {
                if (cmbFromDate.SelectedItem == null || cmbToDate.SelectedItem == null || cmbCurrency.SelectedItem == null) return;
                DateTime start = DateTime.ParseExact(cmbFromDate.SelectedItem.ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                DateTime end = DateTime.ParseExact(cmbToDate.SelectedItem.ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
                string code = cmbCurrency.SelectedItem.ToString();

                if (start > end)
                {
                    MessageBox.Show("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية.", "تنبيه");
                    return;
                }

                points = _manager.Archive
                    .Where(kv => kv.Key >= start && kv.Key <= end && kv.Value.Rates.ContainsKey(code))
                    .OrderBy(kv => kv.Key)
                    .Select(kv => Tuple.Create(kv.Key, kv.Value.Rates[code]))
                    .ToList();

                if (points.Count == 0)
                {
                    lblStats.Text = "لا توجد بيانات متوفرة للفترة المحددة.";
                    chartPanel.Invalidate();
                    return;
                }

                decimal minVal = points.Min(p => p.Item2);
                decimal maxVal = points.Max(p => p.Item2);
                decimal avgVal = points.Average(p => p.Item2);

                lblStats.Text = $"عدد الأيام: {points.Count} | أدنى: {minVal:N4} | أعلى: {maxVal:N4} | المتوسط: {avgVal:N4}";
                chartPanel.Invalidate();
            };

            panel.Controls.Add(chartPanel);
            panel.Controls.Add(lblStats);
            panel.Controls.Add(topBar);
            LoadView(panel);
            if (cmbFromDate.Items.Count > 0) btnPlot.PerformClick();
        }

        private string GetCurrencyArabicName(string code)
        {
            switch (code)
            {
                case "USD": return "دولار أمريكي";
                case "ILS": return "شيكل";
                case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري";
                case "SAR": return "ريال سعودي";
                case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي";
                case "QAR": return "ريال قطري";
                case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عماني";
                case "TRY": return "ليرة تركية";
                default: return code;
            }
        }
    }
}