using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        private readonly Color darkBackground = Color.FromArgb(18, 25, 34);
        private readonly Color lightBackground = Color.FromArgb(244, 242, 235);
        private readonly Color accent = Color.FromArgb(190, 245, 100);
        private readonly Color darkSurface = Color.FromArgb(29, 39, 50);
        private readonly Color lightSurface = Color.FromArgb(255, 255, 252);
        private readonly Color darkMuted = Color.FromArgb(143, 157, 170);
        private readonly Color lightMuted = Color.FromArgb(119, 124, 120);

        private Label expressionLabel;
        private Label displayLabel;
        private Label brandLabel;
        private RoundButton themeButton;
        private TableLayoutPanel keypad;
        private bool isDark = true;
        private string currentEntry = "0";
        private decimal storedValue;
        private string pendingOperator = string.Empty;
        private bool startNewEntry = true;

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
            ApplyTheme();
        }

        private void BuildInterface()
        {
            SuspendLayout();
            Text = "NOVA · ماشین حساب";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(390, 650);
            MinimumSize = new Size(350, 600);
            MaximumSize = new Size(430, 760);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            KeyPreview = true;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            RightToLeft = RightToLeft.No;
            KeyDown += Form1_KeyDown;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(20, 16, 20, 18);
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 152F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(root);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            brandLabel = new Label();
            brandLabel.Text = "NOVA  /  حسابگر روزمره";
            brandLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            brandLabel.AutoSize = true;
            brandLabel.Location = new Point(2, 15);
            header.Controls.Add(brandLabel);

            themeButton = new RoundButton("◐", "utility");
            themeButton.Size = new Size(42, 42);
            themeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            themeButton.Location = new Point(Width - 105, 5);
            themeButton.Click += delegate { isDark = !isDark; ApplyTheme(); };
            header.Resize += delegate { themeButton.Location = new Point(header.ClientSize.Width - 44, 5); };
            header.Controls.Add(themeButton);
            root.Controls.Add(header, 0, 0);

            Panel displayPanel = new Panel();
            displayPanel.Dock = DockStyle.Fill;
            displayPanel.Padding = new Padding(16, 12, 16, 12);
            displayPanel.Paint += DisplayPanel_Paint;
            expressionLabel = new Label();
            expressionLabel.Text = "یک محاسبه‌ی تازه";
            expressionLabel.Dock = DockStyle.Top;
            expressionLabel.Height = 30;
            expressionLabel.TextAlign = ContentAlignment.MiddleRight;
            expressionLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            displayPanel.Controls.Add(expressionLabel);

            displayLabel = new Label();
            displayLabel.Text = "0";
            displayLabel.Dock = DockStyle.Fill;
            displayLabel.TextAlign = ContentAlignment.BottomRight;
            displayLabel.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
            displayLabel.AutoEllipsis = true;
            displayPanel.Controls.Add(displayLabel);
            root.Controls.Add(displayPanel, 0, 1);

            keypad = new TableLayoutPanel();
            keypad.Dock = DockStyle.Fill;
            keypad.Padding = new Padding(0, 14, 0, 0);
            keypad.ColumnCount = 4;
            keypad.RowCount = 5;
            for (int column = 0; column < 4; column++)
                keypad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            for (int row = 0; row < 5; row++)
                keypad.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));

            AddKey("AC", 0, 0, "utility", ClearAll);
            AddKey("±", 1, 0, "utility", ToggleSign);
            AddKey("%", 2, 0, "utility", ApplyPercent);
            AddKey("÷", 3, 0, "operator", delegate { ChooseOperator("/"); });
            AddKey("7", 0, 1, "number", delegate { EnterDigit("7"); });
            AddKey("8", 1, 1, "number", delegate { EnterDigit("8"); });
            AddKey("9", 2, 1, "number", delegate { EnterDigit("9"); });
            AddKey("×", 3, 1, "operator", delegate { ChooseOperator("*"); });
            AddKey("4", 0, 2, "number", delegate { EnterDigit("4"); });
            AddKey("5", 1, 2, "number", delegate { EnterDigit("5"); });
            AddKey("6", 2, 2, "number", delegate { EnterDigit("6"); });
            AddKey("−", 3, 2, "operator", delegate { ChooseOperator("-"); });
            AddKey("1", 0, 3, "number", delegate { EnterDigit("1"); });
            AddKey("2", 1, 3, "number", delegate { EnterDigit("2"); });
            AddKey("3", 2, 3, "number", delegate { EnterDigit("3"); });
            AddKey("+", 3, 3, "operator", delegate { ChooseOperator("+"); });
            AddKey("0", 0, 4, "number", delegate { EnterDigit("0"); });
            keypad.Controls[keypad.Controls.Count - 1].Text = "0";
            keypad.SetColumnSpan(keypad.Controls[keypad.Controls.Count - 1], 2);
            AddKey(".", 2, 4, "number", AddDecimalPoint);
            AddKey("=", 3, 4, "equals", CalculateResult);
            root.Controls.Add(keypad, 0, 2);
            ResumeLayout(true);
        }

        private void AddKey(string text, int column, int row, string kind, Action action)
        {
            RoundButton button = new RoundButton(text, kind);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(5);
            button.Click += delegate { action(); };
            keypad.Controls.Add(button, column, row);
        }

        private void ApplyTheme()
        {
            Color background = isDark ? darkBackground : lightBackground;
            Color surface = isDark ? darkSurface : lightSurface;
            Color foreground = isDark ? Color.FromArgb(239, 243, 238) : Color.FromArgb(34, 43, 42);
            Color muted = isDark ? darkMuted : lightMuted;
            BackColor = background;
            if (brandLabel != null) brandLabel.ForeColor = foreground;
            if (expressionLabel != null) expressionLabel.ForeColor = muted;
            if (displayLabel != null) displayLabel.ForeColor = foreground;
            if (themeButton != null)
            {
                themeButton.BackColor = surface;
                themeButton.ForeColor = accent;
                themeButton.Invalidate();
            }
            if (keypad != null)
            {
                foreach (Control control in keypad.Controls)
                {
                    RoundButton button = control as RoundButton;
                    if (button != null)
                    {
                        button.SetPalette(isDark, accent);
                        button.Invalidate();
                    }
                }
            }
            Invalidate(true);
        }

        private void DisplayPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = ((Control)sender).ClientRectangle;
            bounds.Inflate(-1, -1);
            using (GraphicsPath path = RoundedRectangle(bounds, 18))
            using (SolidBrush brush = new SolidBrush(isDark ? darkSurface : lightSurface))
                e.Graphics.FillPath(brush, path);
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void EnterDigit(string digit)
        {
            if (currentEntry == "خطا") ClearAll();
            if (startNewEntry)
            {
                currentEntry = digit;
                startNewEntry = false;
            }
            else if (currentEntry.Length < 16)
                currentEntry = currentEntry == "0" ? digit : currentEntry + digit;
            UpdateDisplay();
        }

        private void AddDecimalPoint()
        {
            if (currentEntry == "خطا") ClearAll();
            if (startNewEntry)
            {
                currentEntry = "0.";
                startNewEntry = false;
            }
            else if (currentEntry.IndexOf('.') < 0)
                currentEntry += ".";
            UpdateDisplay();
        }

        private void ChooseOperator(string operation)
        {
            decimal value;
            if (!TryGetCurrentValue(out value)) return;
            if (!string.IsNullOrEmpty(pendingOperator) && !startNewEntry)
            {
                if (!ApplyOperation(storedValue, value, pendingOperator, out storedValue)) return;
                currentEntry = Format(storedValue);
            }
            else
                storedValue = value;
            pendingOperator = operation;
            expressionLabel.Text = Format(storedValue) + "  " + DisplayOperator(operation);
            startNewEntry = true;
            UpdateDisplay();
        }

        private void CalculateResult()
        {
            decimal value;
            if (string.IsNullOrEmpty(pendingOperator) || !TryGetCurrentValue(out value)) return;
            decimal result;
            string previousExpression = Format(storedValue) + " " + DisplayOperator(pendingOperator) + " " + Format(value) + "  =";
            if (!ApplyOperation(storedValue, value, pendingOperator, out result)) return;
            currentEntry = Format(result);
            pendingOperator = string.Empty;
            expressionLabel.Text = previousExpression;
            startNewEntry = true;
            UpdateDisplay();
        }

        private bool ApplyOperation(decimal left, decimal right, string operation, out decimal result)
        {
            result = 0;
            try
            {
                switch (operation)
                {
                    case "+": result = left + right; break;
                    case "-": result = left - right; break;
                    case "*": result = left * right; break;
                    case "/":
                        if (right == 0)
                        {
                            ShowError("تقسیم بر صفر ممکن نیست");
                            return false;
                        }
                        result = left / right;
                        break;
                }
                return true;
            }
            catch (OverflowException)
            {
                ShowError("عدد خیلی بزرگ است");
                return false;
            }
        }

        private void ToggleSign()
        {
            decimal value;
            if (!TryGetCurrentValue(out value) || value == 0) return;
            currentEntry = Format(-value);
            startNewEntry = false;
            UpdateDisplay();
        }

        private void ApplyPercent()
        {
            decimal value;
            if (!TryGetCurrentValue(out value)) return;
            currentEntry = Format(value / 100m);
            startNewEntry = false;
            UpdateDisplay();
        }

        private void ClearAll()
        {
            currentEntry = "0";
            storedValue = 0;
            pendingOperator = string.Empty;
            startNewEntry = true;
            expressionLabel.Text = "یک محاسبه‌ی تازه";
            UpdateDisplay();
        }

        private void Backspace()
        {
            if (startNewEntry || currentEntry == "خطا") return;
            currentEntry = currentEntry.Length <= 1 || (currentEntry.Length == 2 && currentEntry[0] == '-')
                ? "0" : currentEntry.Substring(0, currentEntry.Length - 1);
            UpdateDisplay();
        }

        private bool TryGetCurrentValue(out decimal value)
        {
            return decimal.TryParse(currentEntry, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private static string Format(decimal value)
        {
            return value.ToString("0.############################", CultureInfo.InvariantCulture);
        }

        private static string DisplayOperator(string operation)
        {
            if (operation == "*") return "×";
            if (operation == "/") return "÷";
            if (operation == "-") return "−";
            return operation;
        }

        private void ShowError(string message)
        {
            currentEntry = "خطا";
            expressionLabel.Text = message;
            pendingOperator = string.Empty;
            startNewEntry = true;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (displayLabel != null) displayLabel.Text = currentEntry;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
                EnterDigit(((int)e.KeyCode - (int)Keys.D0).ToString(CultureInfo.InvariantCulture));
            else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
                EnterDigit(((int)e.KeyCode - (int)Keys.NumPad0).ToString(CultureInfo.InvariantCulture));
            else if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus && e.Shift) ChooseOperator("+");
            else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus) ChooseOperator("-");
            else if (e.KeyCode == Keys.Multiply) ChooseOperator("*");
            else if (e.KeyCode == Keys.Divide || e.KeyCode == Keys.Oem2) ChooseOperator("/");
            else if (e.KeyCode == Keys.Decimal || e.KeyCode == Keys.OemPeriod) AddDecimalPoint();
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return) CalculateResult();
            else if (e.KeyCode == Keys.Back) Backspace();
            else if (e.KeyCode == Keys.Escape) ClearAll();
            else return;
            e.SuppressKeyPress = true;
        }

        private sealed class RoundButton : Button
        {
            private readonly string kind;
            private bool dark = true;
            private Color accentColor = Color.FromArgb(190, 245, 100);
            private bool hovering;

            public RoundButton(string text, string buttonKind)
            {
                Text = text;
                kind = buttonKind;
                FlatStyle = FlatStyle.Flat;
                FlatAppearance.BorderSize = 0;
                UseVisualStyleBackColor = false;
                Font = new Font("Segoe UI", text == "=" ? 19F : 15F, FontStyle.Bold);
                Cursor = Cursors.Hand;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                MouseEnter += delegate { hovering = true; Invalidate(); };
                MouseLeave += delegate { hovering = false; Invalidate(); };
                SetPalette(true, accentColor);
            }

            public void SetPalette(bool darkMode, Color accent)
            {
                dark = darkMode;
                accentColor = accent;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle bounds = ClientRectangle;
                bounds.Inflate(-1, -1);
                Color fill;
                Color textColor;
                if (kind == "equals")
                {
                    fill = accentColor;
                    textColor = Color.FromArgb(25, 35, 29);
                }
                else if (kind == "operator")
                {
                    fill = dark ? Color.FromArgb(48, 62, 74) : Color.FromArgb(228, 231, 220);
                    textColor = dark ? accentColor : Color.FromArgb(45, 80, 57);
                }
                else if (kind == "utility")
                {
                    fill = dark ? Color.FromArgb(43, 54, 65) : Color.FromArgb(232, 232, 222);
                    textColor = dark ? Color.FromArgb(190, 203, 210) : Color.FromArgb(74, 83, 78);
                }
                else
                {
                    fill = dark ? Color.FromArgb(29, 39, 50) : Color.FromArgb(255, 255, 252);
                    textColor = dark ? Color.FromArgb(239, 243, 238) : Color.FromArgb(34, 43, 42);
                }
                if (hovering && kind != "equals")
                    fill = dark ? ControlPaint.Light(fill, 0.12F) : ControlPaint.Dark(fill, 0.04F);
                using (GraphicsPath path = CreateRoundedPath(bounds, 13))
                using (SolidBrush brush = new SolidBrush(fill))
                    e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(e.Graphics, Text, Font, bounds, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }

            private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
            {
                int diameter = radius * 2;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                return path;
            }
        }
    }
}
