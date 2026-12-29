namespace AutomaticDtr.UI;

partial class WagesForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Label employee;
    private ComboBox employeePicker;
    private Button newEmployee;
    private Label asOfLabel;
    private DataGridView grid;
    private Panel entry;
    private Label effectiveLabel;
    private DateTimePicker effective;
    private Label typeLabel;
    private ComboBox rateType;
    private Label amountLabel;
    private TextBox amount;
    private Button save;
    private Label info;
    private Label error;
    private Button close;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        heading = new Label();
        employee = new Label();
        employeePicker = new ComboBox();
        newEmployee = new Button();
        asOfLabel = new Label();
        grid = new DataGridView();
        entry = new Panel();
        effectiveLabel = new Label();
        effective = new DateTimePicker();
        typeLabel = new Label();
        rateType = new ComboBox();
        amountLabel = new Label();
        amount = new TextBox();
        save = new Button();
        info = new Label();
        error = new Label();
        close = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        entry.SuspendLayout();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(792, 520);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "WagesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(808, 559);
        // heading
        heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(760, 36);
        heading.TabIndex = 0;
        heading.Text = "Wage history";
        Controls.Add(heading);
        // employee
        employee.TextAlign = ContentAlignment.MiddleLeft;
        employee.AutoEllipsis = true;
        employee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        employee.Location = new Point(16, 48);
        employee.Name = "employee";
        employee.Size = new Size(88, 24);
        employee.TabIndex = 1;
        employee.Text = "E&mployee";
        Controls.Add(employee);
        // employeePicker
        employeePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        employeePicker.AccessibleName = "Employee";
        employeePicker.DropDownStyle = ComboBoxStyle.DropDownList;
        employeePicker.Location = new Point(112, 48);
        employeePicker.Name = "employeePicker";
        employeePicker.Size = new Size(664, 23);
        employeePicker.TabIndex = 2;
        Controls.Add(employeePicker);
        // newEmployee
        newEmployee.BackColor = Color.FromArgb(47, 102, 144);
        newEmployee.FlatAppearance.BorderSize = 0;
        newEmployee.FlatStyle = FlatStyle.Flat;
        newEmployee.ForeColor = Color.White;
        newEmployee.Location = new Point(16, 108);
        newEmployee.Name = "newEmployee";
        newEmployee.Size = new Size(144, 32);
        newEmployee.TabIndex = 3;
        newEmployee.Text = "&New employee";
        newEmployee.Visible = false;
        Controls.Add(newEmployee);
        // asOfLabel
        asOfLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        asOfLabel.TextAlign = ContentAlignment.MiddleLeft;
        asOfLabel.AutoEllipsis = true;
        asOfLabel.ForeColor = Color.FromArgb(95, 107, 122);
        asOfLabel.Location = new Point(16, 76);
        asOfLabel.Name = "asOfLabel";
        asOfLabel.Size = new Size(760, 24);
        asOfLabel.TabIndex = 2;
        Controls.Add(asOfLabel);
        // grid
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoGenerateColumns = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersHeight = 30;
        grid.GridColor = Color.FromArgb(208, 213, 221);
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 26;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Location = new Point(16, 108);
        grid.Name = "grid";
        grid.Size = new Size(760, 208);
        grid.TabIndex = 3;
        grid.AccessibleName = "Wage history";
        Controls.Add(grid);
        // entry
        entry.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        entry.BackColor = Color.White;
        entry.Location = new Point(16, 328);
        entry.Name = "entry";
        entry.Size = new Size(760, 76);
        entry.TabIndex = 4;
        // effectiveLabel
        effectiveLabel.TextAlign = ContentAlignment.MiddleLeft;
        effectiveLabel.AutoEllipsis = true;
        effectiveLabel.Location = new Point(16, 8);
        effectiveLabel.Name = "effectiveLabel";
        effectiveLabel.Size = new Size(172, 24);
        effectiveLabel.TabIndex = 5;
        effectiveLabel.Text = "&Effective from";
        entry.Controls.Add(effectiveLabel);
        // effective
        effective.Format = DateTimePickerFormat.Custom;
        effective.CustomFormat = "dd MMM yyyy";
        effective.Location = new Point(16, 36);
        effective.Name = "effective";
        effective.Size = new Size(172, 23);
        effective.TabIndex = 6;
        entry.Controls.Add(effective);
        // typeLabel
        typeLabel.TextAlign = ContentAlignment.MiddleLeft;
        typeLabel.AutoEllipsis = true;
        typeLabel.Location = new Point(204, 8);
        typeLabel.Name = "typeLabel";
        typeLabel.Size = new Size(160, 24);
        typeLabel.TabIndex = 7;
        typeLabel.Text = "Rate &type";
        entry.Controls.Add(typeLabel);
        // rateType
        rateType.DropDownStyle = ComboBoxStyle.DropDownList;
        rateType.Location = new Point(204, 36);
        rateType.Name = "rateType";
        rateType.Size = new Size(160, 23);
        rateType.TabIndex = 8;
        entry.Controls.Add(rateType);
        // amountLabel
        amountLabel.TextAlign = ContentAlignment.MiddleLeft;
        amountLabel.AutoEllipsis = true;
        amountLabel.Location = new Point(380, 8);
        amountLabel.Name = "amountLabel";
        amountLabel.Size = new Size(188, 24);
        amountLabel.TabIndex = 9;
        amountLabel.Text = "A&mount (PHP)";
        entry.Controls.Add(amountLabel);
        // amount
        amount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        amount.Location = new Point(380, 36);
        amount.Name = "amount";
        amount.Size = new Size(200, 23);
        amount.TabIndex = 10;
        amount.PlaceholderText = "0.00";
        entry.Controls.Add(amount);
        // save
        save.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        save.FlatStyle = FlatStyle.Flat;
        save.BackColor = Color.FromArgb(47, 102, 144);
        save.UseVisualStyleBackColor = false;
        save.ForeColor = Color.White;
        save.FlatAppearance.BorderSize = 0;
        save.Location = new Point(596, 30);
        save.Name = "save";
        save.Size = new Size(148, 32);
        save.TabIndex = 11;
        save.Text = "&Add rate";
        entry.Controls.Add(save);
        Controls.Add(entry);
        // info
        info.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        info.TextAlign = ContentAlignment.MiddleLeft;
        info.AutoEllipsis = true;
        info.ForeColor = Color.FromArgb(95, 107, 122);
        info.Location = new Point(16, 412);
        info.Name = "info";
        info.Size = new Size(760, 28);
        info.TabIndex = 12;
        Controls.Add(info);
        // error
        error.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.AutoEllipsis = true;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.Location = new Point(16, 448);
        error.Name = "error";
        error.Size = new Size(624, 60);
        error.TabIndex = 13;
        Controls.Add(error);
        // close
        close.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        close.FlatStyle = FlatStyle.Flat;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.UseVisualStyleBackColor = false;
        close.Location = new Point(664, 472);
        close.Name = "close";
        close.Size = new Size(112, 32);
        close.TabIndex = 14;
        close.Text = "Close";
        close.DialogResult = DialogResult.Cancel;
        Controls.Add(close);
        CancelButton = close;
        entry.ResumeLayout(false);
        entry.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
