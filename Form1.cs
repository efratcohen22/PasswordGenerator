namespace PasswordGeneratorNew;

public partial class Form1 : Form
{
    private PasswordService passwordService;

    public Form1()
    {
        InitializeComponent();
        passwordService = new PasswordService();
        SetupForm();
    }

    private void SetupForm()
    {
        this.Text = "מחולל סיסמאות חזקות";
        this.Size = new Size(500, 450);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.Controls.Clear();
        AddControls();
        SetDefaultValues();
    }

    private void AddControls()
    {
        int yPos = 20, spacing = 35;

        var titleLabel = new Label()
        {
            Text = "מחולל סיסמאות מתקדם",
            Font = new Font("Arial", 16, FontStyle.Bold),
            ForeColor = Color.DarkBlue,
            Size = new Size(300, 30),
            Location = new Point(100, yPos),
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(titleLabel);
        yPos += 40;

        var lengthLabel = new Label()
        {
            Text = "אורך הסיסמה:",
            Size = new Size(100, 25),
            Location = new Point(350, yPos),
            TextAlign = ContentAlignment.MiddleRight
        };
        this.Controls.Add(lengthLabel);

        var lengthNumeric = new NumericUpDown()
        {
            Name = "lengthNumeric",
            Minimum = 4, Maximum = 128, Value = 12,
            Size = new Size(80, 25),
            Location = new Point(250, yPos)
        };
        this.Controls.Add(lengthNumeric);
        yPos += spacing;

        var uppercaseCheckBox = new CheckBox()
        {
            Name = "uppercaseCheckBox",
            Text = "אותיות גדולות (A-Z)",
            Checked = true,
            Size = new Size(200, 25),
            Location = new Point(250, yPos)
        };
        this.Controls.Add(uppercaseCheckBox);
        yPos += spacing;

        var lowercaseCheckBox = new CheckBox()
        {
            Name = "lowercaseCheckBox",
            Text = "אותיות קטנות (a-z)",
            Checked = true,
            Size = new Size(200, 25),
            Location = new Point(250, yPos)
        };
        this.Controls.Add(lowercaseCheckBox);
        yPos += spacing;

        var numbersCheckBox = new CheckBox()
        {
            Name = "numbersCheckBox",
            Text = "מספרים (0-9)",
            Checked = true,
            Size = new Size(200, 25),
            Location = new Point(250, yPos)
        };
        this.Controls.Add(numbersCheckBox);
        yPos += spacing;

        var symbolsCheckBox = new CheckBox()
        {
            Name = "symbolsCheckBox",
            Text = "סמלים (!@#$%^&*)",
            Checked = true,
            Size = new Size(200, 25),
            Location = new Point(250, yPos)
        };
        this.Controls.Add(symbolsCheckBox);
        yPos += spacing;

        var avoidSimilarCheckBox = new CheckBox()
        {
            Name = "avoidSimilarCheckBox",
            Text = "הימנע מתווים דומים (0,O,l,1)",
            Size = new Size(250, 25),
            Location = new Point(200, yPos)
        };
        this.Controls.Add(avoidSimilarCheckBox);
        yPos += spacing;

        var generateButton = new Button()
        {
            Name = "generateButton",
            Text = "צור סיסמה",
            Size = new Size(120, 35),
            Location = new Point(300, yPos),
            BackColor = Color.LightBlue,
            Font = new Font("Arial", 10, FontStyle.Bold)
        };
        generateButton.Click += GenerateButton_Click;
        this.Controls.Add(generateButton);

        var generateMultipleButton = new Button()
        {
            Name = "generateMultipleButton",
            Text = "צור 5 סיסמאות",
            Size = new Size(120, 35),
            Location = new Point(170, yPos),
            BackColor = Color.LightGreen,
            Font = new Font("Arial", 10, FontStyle.Bold)
        };
        generateMultipleButton.Click += GenerateMultipleButton_Click;
        this.Controls.Add(generateMultipleButton);
        yPos += 50;

        var resultTextBox = new TextBox()
        {
            Name = "resultTextBox",
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Size = new Size(400, 80),
            Location = new Point(50, yPos),
            Font = new Font("Courier New", 10),
            ReadOnly = true,
            BackColor = Color.LightYellow
        };
        this.Controls.Add(resultTextBox);
        yPos += 90;

        var copyButton = new Button()
        {
            Name = "copyButton",
            Text = "העתק ללוח",
            Size = new Size(100, 30),
            Location = new Point(200, yPos),
            BackColor = Color.LightCoral
        };
        copyButton.Click += CopyButton_Click;
        this.Controls.Add(copyButton);
    }

    private void SetDefaultValues()
    {
        var lengthNumeric = this.Controls.Find("lengthNumeric", true).FirstOrDefault() as NumericUpDown;
        if (lengthNumeric != null) lengthNumeric.Value = 12;
    }

    private void GenerateButton_Click(object sender, EventArgs e)
    {
        try
        {
            var options = GetPasswordOptions();
            var password = passwordService.GeneratePassword(options);
            var resultTextBox = this.Controls.Find("resultTextBox", true).FirstOrDefault() as TextBox;
            if (resultTextBox != null) resultTextBox.Text = password;
            var strength = passwordService.CalculatePasswordStrength(password);
            this.Text = $"מחולל סיסמאות - חוזק: {GetStrengthText(strength)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"שגיאה: {ex.Message}", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GenerateMultipleButton_Click(object sender, EventArgs e)
    {
        try
        {
            var options = GetPasswordOptions();
            var passwords = passwordService.GenerateMultiplePasswords(options, 5);
            var resultTextBox = this.Controls.Find("resultTextBox", true).FirstOrDefault() as TextBox;
            if (resultTextBox != null) resultTextBox.Text = string.Join(Environment.NewLine, passwords);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"שגיאה: {ex.Message}", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CopyButton_Click(object sender, EventArgs e)
    {
        var resultTextBox = this.Controls.Find("resultTextBox", true).FirstOrDefault() as TextBox;
        if (resultTextBox != null && !string.IsNullOrEmpty(resultTextBox.Text))
        {
            Clipboard.SetText(resultTextBox.Text);
            MessageBox.Show("הסיסמה הועתקה ללוח!", "הצלחה", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private PasswordOptions GetPasswordOptions()
    {
        var lengthNumeric = this.Controls.Find("lengthNumeric", true).FirstOrDefault() as NumericUpDown;
        var uppercaseCheckBox = this.Controls.Find("uppercaseCheckBox", true).FirstOrDefault() as CheckBox;
        var lowercaseCheckBox = this.Controls.Find("lowercaseCheckBox", true).FirstOrDefault() as CheckBox;
        var numbersCheckBox = this.Controls.Find("numbersCheckBox", true).FirstOrDefault() as CheckBox;
        var symbolsCheckBox = this.Controls.Find("symbolsCheckBox", true).FirstOrDefault() as CheckBox;
        var avoidSimilarCheckBox = this.Controls.Find("avoidSimilarCheckBox", true).FirstOrDefault() as CheckBox;

        return new PasswordOptions
        {
            Length = (int)(lengthNumeric?.Value ?? 12),
            IncludeUppercase = uppercaseCheckBox?.Checked ?? true,
            IncludeLowercase = lowercaseCheckBox?.Checked ?? true,
            IncludeNumbers = numbersCheckBox?.Checked ?? true,
            IncludeSymbols = symbolsCheckBox?.Checked ?? false,
            AvoidSimilarCharacters = avoidSimilarCheckBox?.Checked ?? false
        };
    }

    private string GetStrengthText(PasswordStrength strength)
    {
        return strength switch
        {
            PasswordStrength.VeryWeak => "חלש מאוד",
            PasswordStrength.Weak => "חלש",
            PasswordStrength.Medium => "בינוני",
            PasswordStrength.Strong => "חזק",
            PasswordStrength.VeryStrong => "חזק מאוד",
            _ => "לא ידוע"
        };
    }
}
