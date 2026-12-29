namespace AutomaticDtr.UI;

partial class EmployeesForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel sidebar;
    private Label brand;
    private Button employeesButton;
    private Button shiftsButton;
    private Button importButton;
    private Button calendarButton;
    private Button dtrButton;
    private Button payrollButton;
    private Button reportsButton;
    private Button accountsButton;
    private Button databaseButton;
    private Label userLabel;
    private Label roleLabel;
    private Button passwordButton;
    private Button logoutButton;
    private Label heading;
    private Label asOfLabel;
    private DateTimePicker asOf;
    private Panel toolbar;
    private Label searchLabel;
    private TextBox search;
    private Label deptLabel;
    private ComboBox department;
    private Label statusLabel;
    private ComboBox status;
    private Button add;
    private Button edit;
    private Button wages;
    private Button refresh;
    private DataGridView grid;
    private Label results;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        sidebar = new Panel();
        brand = new Label();
        employeesButton = new Button();
        shiftsButton = new Button();
        importButton = new Button();
        calendarButton = new Button();
        dtrButton = new Button();
        payrollButton = new Button();
        reportsButton = new Button();
        accountsButton = new Button();
        databaseButton = new Button();
        userLabel = new Label();
        roleLabel = new Label();
        passwordButton = new Button();
        logoutButton = new Button();
        heading = new Label();
        asOfLabel = new Label();
        asOf = new DateTimePicker();
        toolbar = new Panel();
        searchLabel = new Label();
        search = new TextBox();
        deptLabel = new Label();
        department = new ComboBox();
        statusLabel = new Label();
        status = new ComboBox();
        add = new Button();
        edit = new Button();
        wages = new Button();
        refresh = new Button();
        grid = new DataGridView();
        results = new Label();
        sidebar.SuspendLayout();
        toolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(1224, 688);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "EmployeesForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Automatic DTR";
        MinimumSize = new Size(1000, 628);
        // sidebar
        sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
        sidebar.ForeColor = Color.White;
        sidebar.BackColor = Color.FromArgb(31, 58, 95);
        sidebar.Location = new Point(0, 0);
        sidebar.Name = "sidebar";
        sidebar.Size = new Size(176, 688);
        sidebar.TabIndex = 0;
        // brand
        brand.TextAlign = ContentAlignment.MiddleLeft;
        brand.AutoEllipsis = true;
        brand.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        brand.ForeColor = Color.White;
        brand.BackColor = Color.FromArgb(31, 58, 95);
        brand.Padding = new Padding(12, 0, 0, 0);
        brand.Location = new Point(0, 8);
        brand.Name = "brand";
        brand.Size = new Size(176, 40);
        brand.TabIndex = 1;
        brand.Text = "Automatic DTR";
        sidebar.Controls.Add(brand);
        // employeesButton
        employeesButton.FlatStyle = FlatStyle.Flat;
        employeesButton.BackColor = Color.FromArgb(47, 102, 144);
        employeesButton.UseVisualStyleBackColor = false;
        employeesButton.ForeColor = Color.White;
        employeesButton.FlatAppearance.BorderSize = 0;
        employeesButton.TextAlign = ContentAlignment.MiddleLeft;
        employeesButton.Padding = new Padding(12, 0, 0, 0);
        employeesButton.Location = new Point(0, 64);
        employeesButton.Name = "employeesButton";
        employeesButton.Size = new Size(176, 38);
        employeesButton.TabIndex = 2;
        employeesButton.Text = "&Employees";
        sidebar.Controls.Add(employeesButton);
        // shiftsButton
        shiftsButton.FlatStyle = FlatStyle.Flat;
        shiftsButton.BackColor = Color.FromArgb(31, 58, 95);
        shiftsButton.UseVisualStyleBackColor = false;
        shiftsButton.ForeColor = Color.White;
        shiftsButton.FlatAppearance.BorderSize = 0;
        shiftsButton.TextAlign = ContentAlignment.MiddleLeft;
        shiftsButton.Padding = new Padding(12, 0, 0, 0);
        shiftsButton.Location = new Point(0, 104);
        shiftsButton.Name = "shiftsButton";
        shiftsButton.Size = new Size(176, 38);
        shiftsButton.TabIndex = 3;
        shiftsButton.Text = "S&hifts";
        sidebar.Controls.Add(shiftsButton);
        // importButton
        importButton.FlatStyle = FlatStyle.Flat;
        importButton.BackColor = Color.FromArgb(31, 58, 95);
        importButton.UseVisualStyleBackColor = false;
        importButton.ForeColor = Color.White;
        importButton.FlatAppearance.BorderSize = 0;
        importButton.TextAlign = ContentAlignment.MiddleLeft;
        importButton.Padding = new Padding(12, 0, 0, 0);
        importButton.Location = new Point(0, 144);
        importButton.Name = "importButton";
        importButton.Size = new Size(176, 38);
        importButton.TabIndex = 4;
        importButton.Text = "Import &attendance";
        sidebar.Controls.Add(importButton);
        // calendarButton
        calendarButton.FlatStyle = FlatStyle.Flat;
        calendarButton.BackColor = Color.FromArgb(31, 58, 95);
        calendarButton.UseVisualStyleBackColor = false;
        calendarButton.ForeColor = Color.White;
        calendarButton.FlatAppearance.BorderSize = 0;
        calendarButton.TextAlign = ContentAlignment.MiddleLeft;
        calendarButton.Padding = new Padding(12, 0, 0, 0);
        calendarButton.Location = new Point(0, 184);
        calendarButton.Name = "calendarButton";
        calendarButton.Size = new Size(176, 38);
        calendarButton.TabIndex = 5;
        calendarButton.Text = "&Calendar";
        sidebar.Controls.Add(calendarButton);
        // dtrButton
        dtrButton.FlatStyle = FlatStyle.Flat;
        dtrButton.BackColor = Color.FromArgb(31, 58, 95);
        dtrButton.UseVisualStyleBackColor = false;
        dtrButton.ForeColor = Color.White;
        dtrButton.FlatAppearance.BorderSize = 0;
        dtrButton.TextAlign = ContentAlignment.MiddleLeft;
        dtrButton.Padding = new Padding(12, 0, 0, 0);
        dtrButton.Location = new Point(0, 224);
        dtrButton.Name = "dtrButton";
        dtrButton.Size = new Size(176, 38);
        dtrButton.TabIndex = 6;
        dtrButton.Text = "Daily &time records";
        sidebar.Controls.Add(dtrButton);
        // payrollButton
        payrollButton.FlatStyle = FlatStyle.Flat;
        payrollButton.BackColor = Color.FromArgb(31, 58, 95);
        payrollButton.UseVisualStyleBackColor = false;
        payrollButton.ForeColor = Color.White;
        payrollButton.FlatAppearance.BorderSize = 0;
        payrollButton.TextAlign = ContentAlignment.MiddleLeft;
        payrollButton.Padding = new Padding(12, 0, 0, 0);
        payrollButton.Location = new Point(0, 264);
        payrollButton.Name = "payrollButton";
        payrollButton.Size = new Size(176, 38);
        payrollButton.TabIndex = 7;
        payrollButton.Text = "Pa&yroll";
        sidebar.Controls.Add(payrollButton);
        // reportsButton
        reportsButton.FlatStyle = FlatStyle.Flat;
        reportsButton.BackColor = Color.FromArgb(31, 58, 95);
        reportsButton.UseVisualStyleBackColor = false;
        reportsButton.ForeColor = Color.White;
        reportsButton.FlatAppearance.BorderSize = 0;
        reportsButton.TextAlign = ContentAlignment.MiddleLeft;
        reportsButton.Padding = new Padding(12, 0, 0, 0);
        reportsButton.Location = new Point(0, 304);
        reportsButton.Name = "reportsButton";
        reportsButton.Size = new Size(176, 38);
        reportsButton.TabIndex = 8;
        reportsButton.Text = "Reports and print";
        sidebar.Controls.Add(reportsButton);
        // accountsButton
        accountsButton.FlatStyle = FlatStyle.Flat;
        accountsButton.BackColor = Color.FromArgb(31, 58, 95);
        accountsButton.UseVisualStyleBackColor = false;
        accountsButton.ForeColor = Color.White;
        accountsButton.FlatAppearance.BorderSize = 0;
        accountsButton.TextAlign = ContentAlignment.MiddleLeft;
        accountsButton.Padding = new Padding(12, 0, 0, 0);
        accountsButton.Location = new Point(0, 344);
        accountsButton.Name = "accountsButton";
        accountsButton.Size = new Size(176, 38);
        accountsButton.TabIndex = 9;
        accountsButton.Text = "&User accounts";
        sidebar.Controls.Add(accountsButton);
        // databaseButton
        databaseButton.FlatStyle = FlatStyle.Flat;
        databaseButton.BackColor = Color.FromArgb(31, 58, 95);
        databaseButton.UseVisualStyleBackColor = false;
        databaseButton.ForeColor = Color.White;
        databaseButton.FlatAppearance.BorderSize = 0;
        databaseButton.TextAlign = ContentAlignment.MiddleLeft;
        databaseButton.Padding = new Padding(12, 0, 0, 0);
        databaseButton.Location = new Point(0, 384);
        databaseButton.Name = "databaseButton";
        databaseButton.Size = new Size(176, 38);
        databaseButton.TabIndex = 10;
        databaseButton.Text = "Au&dit and backup";
        sidebar.Controls.Add(databaseButton);
        // userLabel
        userLabel.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        userLabel.TextAlign = ContentAlignment.MiddleLeft;
        userLabel.AutoEllipsis = true;
        userLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        userLabel.ForeColor = Color.White;
        userLabel.BackColor = Color.FromArgb(31, 58, 95);
        userLabel.Location = new Point(16, 538);
        userLabel.Name = "userLabel";
        userLabel.Size = new Size(144, 24);
        userLabel.TabIndex = 6;
        userLabel.UseMnemonic = false;
        sidebar.Controls.Add(userLabel);
        // roleLabel
        roleLabel.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        roleLabel.TextAlign = ContentAlignment.MiddleLeft;
        roleLabel.AutoEllipsis = true;
        roleLabel.ForeColor = Color.White;
        roleLabel.BackColor = Color.FromArgb(31, 58, 95);
        roleLabel.Location = new Point(16, 562);
        roleLabel.Name = "roleLabel";
        roleLabel.Size = new Size(144, 20);
        roleLabel.TabIndex = 7;
        sidebar.Controls.Add(roleLabel);
        // passwordButton
        passwordButton.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        passwordButton.FlatStyle = FlatStyle.Flat;
        passwordButton.BackColor = Color.FromArgb(31, 58, 95);
        passwordButton.UseVisualStyleBackColor = false;
        passwordButton.ForeColor = Color.White;
        passwordButton.FlatAppearance.BorderSize = 0;
        passwordButton.TextAlign = ContentAlignment.MiddleLeft;
        passwordButton.Padding = new Padding(12, 0, 0, 0);
        passwordButton.Location = new Point(0, 594);
        passwordButton.Name = "passwordButton";
        passwordButton.Size = new Size(176, 36);
        passwordButton.TabIndex = 11;
        passwordButton.Text = "Change &password";
        sidebar.Controls.Add(passwordButton);
        // logoutButton
        logoutButton.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        logoutButton.FlatStyle = FlatStyle.Flat;
        logoutButton.BackColor = Color.FromArgb(31, 58, 95);
        logoutButton.UseVisualStyleBackColor = false;
        logoutButton.ForeColor = Color.White;
        logoutButton.FlatAppearance.BorderSize = 0;
        logoutButton.TextAlign = ContentAlignment.MiddleLeft;
        logoutButton.Padding = new Padding(12, 0, 0, 0);
        logoutButton.Location = new Point(0, 634);
        logoutButton.Name = "logoutButton";
        logoutButton.Size = new Size(176, 36);
        logoutButton.TabIndex = 12;
        logoutButton.Text = "Sign &out";
        sidebar.Controls.Add(logoutButton);
        Controls.Add(sidebar);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(192, 12);
        heading.Name = "heading";
        heading.Size = new Size(284, 36);
        heading.TabIndex = 10;
        heading.Text = "Employees";
        Controls.Add(heading);
        // asOfLabel
        asOfLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        asOfLabel.TextAlign = ContentAlignment.MiddleLeft;
        asOfLabel.AutoEllipsis = true;
        asOfLabel.Location = new Point(936, 18);
        asOfLabel.Name = "asOfLabel";
        asOfLabel.Size = new Size(112, 24);
        asOfLabel.TabIndex = 11;
        asOfLabel.Text = "Rates and shifts on";
        Controls.Add(asOfLabel);
        // asOf
        asOf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        asOf.Format = DateTimePickerFormat.Custom;
        asOf.CustomFormat = "dd MMM yyyy";
        asOf.Location = new Point(1056, 18);
        asOf.Name = "asOf";
        asOf.Size = new Size(152, 23);
        asOf.TabIndex = 12;
        Controls.Add(asOf);
        // toolbar
        toolbar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        toolbar.BackColor = Color.White;
        toolbar.Location = new Point(192, 56);
        toolbar.Name = "toolbar";
        toolbar.Size = new Size(1016, 88);
        toolbar.TabIndex = 13;
        // searchLabel
        searchLabel.TextAlign = ContentAlignment.MiddleLeft;
        searchLabel.AutoEllipsis = true;
        searchLabel.Location = new Point(8, 8);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(52, 24);
        searchLabel.TabIndex = 14;
        searchLabel.Text = "&Search";
        toolbar.Controls.Add(searchLabel);
        // search
        search.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        search.Location = new Point(64, 9);
        search.Name = "search";
        search.Size = new Size(412, 23);
        search.TabIndex = 15;
        search.PlaceholderText = "ID, name, position or shift   (Ctrl+F)";
        toolbar.Controls.Add(search);
        // deptLabel
        deptLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        deptLabel.TextAlign = ContentAlignment.MiddleLeft;
        deptLabel.AutoEllipsis = true;
        deptLabel.Location = new Point(492, 8);
        deptLabel.Name = "deptLabel";
        deptLabel.Size = new Size(80, 24);
        deptLabel.TabIndex = 16;
        deptLabel.Text = "Department";
        toolbar.Controls.Add(deptLabel);
        // department
        department.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        department.DropDownStyle = ComboBoxStyle.DropDownList;
        department.Location = new Point(576, 9);
        department.Name = "department";
        department.Size = new Size(224, 23);
        department.TabIndex = 17;
        toolbar.Controls.Add(department);
        // statusLabel
        statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.AutoEllipsis = true;
        statusLabel.Location = new Point(816, 8);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(44, 24);
        statusLabel.TabIndex = 18;
        statusLabel.Text = "Status";
        toolbar.Controls.Add(statusLabel);
        // status
        status.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        status.DropDownStyle = ComboBoxStyle.DropDownList;
        status.Location = new Point(864, 9);
        status.Name = "status";
        status.Size = new Size(144, 23);
        status.TabIndex = 19;
        toolbar.Controls.Add(status);
        // add
        add.FlatStyle = FlatStyle.Flat;
        add.BackColor = Color.FromArgb(47, 102, 144);
        add.UseVisualStyleBackColor = false;
        add.ForeColor = Color.White;
        add.FlatAppearance.BorderSize = 0;
        add.Location = new Point(8, 48);
        add.Name = "add";
        add.Size = new Size(144, 32);
        add.TabIndex = 20;
        add.Text = "&New employee";
        toolbar.Controls.Add(add);
        // edit
        edit.FlatStyle = FlatStyle.Flat;
        edit.BackColor = Color.White;
        edit.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        edit.UseVisualStyleBackColor = false;
        edit.Location = new Point(160, 48);
        edit.Name = "edit";
        edit.Size = new Size(108, 32);
        edit.TabIndex = 21;
        edit.Text = "Ed&it";
        toolbar.Controls.Add(edit);
        // wages
        wages.FlatStyle = FlatStyle.Flat;
        wages.BackColor = Color.White;
        wages.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        wages.UseVisualStyleBackColor = false;
        wages.Location = new Point(276, 48);
        wages.Name = "wages";
        wages.Size = new Size(136, 32);
        wages.TabIndex = 22;
        wages.Text = "&Wage history";
        toolbar.Controls.Add(wages);
        // refresh
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refresh.FlatStyle = FlatStyle.Flat;
        refresh.BackColor = Color.White;
        refresh.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        refresh.UseVisualStyleBackColor = false;
        refresh.Location = new Point(896, 48);
        refresh.Name = "refresh";
        refresh.Size = new Size(112, 32);
        refresh.TabIndex = 23;
        refresh.Text = "&Refresh   F5";
        toolbar.Controls.Add(refresh);
        Controls.Add(toolbar);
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
        grid.Location = new Point(192, 152);
        grid.Name = "grid";
        grid.Size = new Size(1016, 496);
        grid.TabIndex = 24;
        grid.AccessibleName = "Employees";
        Controls.Add(grid);
        // results
        results.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        results.TextAlign = ContentAlignment.MiddleLeft;
        results.AutoEllipsis = true;
        results.ForeColor = Color.FromArgb(95, 107, 122);
        results.Location = new Point(192, 652);
        results.Name = "results";
        results.Size = new Size(1016, 28);
        results.TabIndex = 25;
        results.UseMnemonic = false;
        Controls.Add(results);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        sidebar.ResumeLayout(false);
        sidebar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
