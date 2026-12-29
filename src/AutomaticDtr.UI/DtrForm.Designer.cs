namespace AutomaticDtr.UI;

partial class DtrForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Label summary;
    private Panel toolbar;
    private Label fromLabel;
    private DateTimePicker from;
    private Label throughLabel;
    private DateTimePicker through;
    private Label statusLabel;
    private ComboBox filter;
    private Button refresh;
    private Button generate;
    private Panel staff;
    private Label listLabel;
    private TextBox search;
    private ComboBox department;
    private CheckBox inactive;
    private DataGridView employees;
    private Label employeeTitle;
    private DataGridView records;
    private Label totals;
    private Panel selection;
    private Label schedule;
    private Label dayDetails;
    private Label dayNote;
    private Button review;
    private Label message;
    private Button close;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        heading = new Label();
        summary = new Label();
        toolbar = new Panel();
        fromLabel = new Label();
        from = new DateTimePicker();
        throughLabel = new Label();
        through = new DateTimePicker();
        statusLabel = new Label();
        filter = new ComboBox();
        refresh = new Button();
        generate = new Button();
        staff = new Panel();
        listLabel = new Label();
        search = new TextBox();
        department = new ComboBox();
        inactive = new CheckBox();
        employees = new DataGridView();
        employeeTitle = new Label();
        records = new DataGridView();
        totals = new Label();
        selection = new Panel();
        schedule = new Label();
        dayDetails = new Label();
        dayNote = new Label();
        review = new Button();
        message = new Label();
        close = new Button();
        toolbar.SuspendLayout();
        staff.SuspendLayout();
        selection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)employees).BeginInit();
        ((System.ComponentModel.ISupportInitialize)records).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(1240, 700);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "DtrForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(1040, 580);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Text = "Daily time records";
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(430, 36);
        heading.TabIndex = 0;
        Controls.Add(heading);
        // summary
        summary.TextAlign = ContentAlignment.MiddleRight;
        summary.AutoEllipsis = true;
        summary.ForeColor = Color.FromArgb(95, 107, 122);
        summary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        summary.Location = new Point(480, 8);
        summary.Name = "summary";
        summary.Size = new Size(632, 36);
        summary.TabIndex = 1;
        Controls.Add(summary);
        // toolbar
        toolbar.BackColor = Color.White;
        toolbar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        toolbar.Location = new Point(16, 52);
        toolbar.Name = "toolbar";
        toolbar.Size = new Size(1208, 52);
        toolbar.TabIndex = 2;
        Controls.Add(toolbar);
        // fromLabel
        fromLabel.TextAlign = ContentAlignment.MiddleLeft;
        fromLabel.AutoEllipsis = true;
        fromLabel.Text = "&From";
        fromLabel.Location = new Point(16, 12);
        fromLabel.Name = "fromLabel";
        fromLabel.Size = new Size(40, 27);
        fromLabel.TabIndex = 0;
        toolbar.Controls.Add(fromLabel);
        // from
        from.Format = DateTimePickerFormat.Custom;
        from.CustomFormat = "dd MMM yyyy";
        from.Location = new Point(60, 14);
        from.Name = "from";
        from.Size = new Size(142, 23);
        from.TabIndex = 1;
        from.AccessibleName = "From date";
        toolbar.Controls.Add(from);
        // throughLabel
        throughLabel.TextAlign = ContentAlignment.MiddleLeft;
        throughLabel.AutoEllipsis = true;
        throughLabel.Text = "&Through";
        throughLabel.Location = new Point(220, 12);
        throughLabel.Name = "throughLabel";
        throughLabel.Size = new Size(56, 27);
        throughLabel.TabIndex = 2;
        toolbar.Controls.Add(throughLabel);
        // through
        through.Format = DateTimePickerFormat.Custom;
        through.CustomFormat = "dd MMM yyyy";
        through.Location = new Point(284, 14);
        through.Name = "through";
        through.Size = new Size(142, 23);
        through.TabIndex = 3;
        through.AccessibleName = "Through date";
        toolbar.Controls.Add(through);
        // statusLabel
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.AutoEllipsis = true;
        statusLabel.Text = "&Show";
        statusLabel.Location = new Point(450, 12);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(44, 27);
        statusLabel.TabIndex = 4;
        toolbar.Controls.Add(statusLabel);
        // filter
        filter.DropDownStyle = ComboBoxStyle.DropDownList;
        filter.IntegralHeight = false;
        filter.DropDownHeight = 240;
        filter.Location = new Point(502, 14);
        filter.Name = "filter";
        filter.Size = new Size(158, 23);
        filter.TabIndex = 5;
        filter.AccessibleName = "Filter daily records";
        toolbar.Controls.Add(filter);
        // refresh
        refresh.FlatStyle = FlatStyle.Flat;
        refresh.BackColor = Color.White;
        refresh.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        refresh.UseVisualStyleBackColor = false;
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refresh.Text = "Refresh   F5";
        refresh.Location = new Point(940, 10);
        refresh.Name = "refresh";
        refresh.Size = new Size(112, 32);
        refresh.TabIndex = 6;
        toolbar.Controls.Add(refresh);
        // generate
        generate.FlatStyle = FlatStyle.Flat;
        generate.BackColor = Color.FromArgb(47, 102, 144);
        generate.UseVisualStyleBackColor = false;
        generate.ForeColor = Color.White;
        generate.FlatAppearance.BorderSize = 0;
        generate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        generate.Text = "&Generate DTR";
        generate.Location = new Point(1060, 10);
        generate.Name = "generate";
        generate.Size = new Size(132, 32);
        generate.TabIndex = 7;
        toolbar.Controls.Add(generate);
        // staff
        staff.BackColor = Color.White;
        staff.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
        staff.Location = new Point(16, 116);
        staff.Name = "staff";
        staff.Size = new Size(240, 536);
        staff.TabIndex = 3;
        Controls.Add(staff);
        // listLabel
        listLabel.TextAlign = ContentAlignment.MiddleLeft;
        listLabel.AutoEllipsis = true;
        listLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        listLabel.Text = "&Employees";
        listLabel.Location = new Point(12, 8);
        listLabel.Name = "listLabel";
        listLabel.Size = new Size(210, 24);
        listLabel.TabIndex = 0;
        staff.Controls.Add(listLabel);
        // search
        search.Location = new Point(12, 40);
        search.Name = "search";
        search.Size = new Size(216, 23);
        search.TabIndex = 1;
        search.PlaceholderText = "Name or ID    Ctrl+F";
        search.AccessibleName = "Search employees";
        staff.Controls.Add(search);
        // department
        department.DropDownStyle = ComboBoxStyle.DropDownList;
        department.IntegralHeight = false;
        department.DropDownHeight = 240;
        department.Location = new Point(12, 72);
        department.Name = "department";
        department.Size = new Size(216, 23);
        department.TabIndex = 2;
        department.AccessibleName = "Employee department at end date";
        staff.Controls.Add(department);
        // inactive
        inactive.Text = "Include &inactive employees";
        inactive.Location = new Point(12, 100);
        inactive.Name = "inactive";
        inactive.Size = new Size(208, 26);
        inactive.TabIndex = 3;
        staff.Controls.Add(inactive);
        // employees
        employees.AllowUserToAddRows = false;
        employees.AllowUserToDeleteRows = false;
        employees.AllowUserToResizeRows = false;
        employees.ReadOnly = true;
        employees.RowHeadersVisible = false;
        employees.MultiSelect = false;
        employees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        employees.BackgroundColor = Color.White;
        employees.BorderStyle = BorderStyle.None;
        employees.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        employees.GridColor = Color.FromArgb(208, 213, 221);
        employees.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
        employees.Location = new Point(0, 132);
        employees.Name = "employees";
        employees.Size = new Size(240, 404);
        employees.TabIndex = 4;
        employees.AccessibleName = "Employees";
        staff.Controls.Add(employees);
        // employeeTitle
        employeeTitle.TextAlign = ContentAlignment.MiddleLeft;
        employeeTitle.AutoEllipsis = true;
        employeeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        employeeTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        employeeTitle.Location = new Point(268, 112);
        employeeTitle.Name = "employeeTitle";
        employeeTitle.Size = new Size(956, 38);
        employeeTitle.TabIndex = 4;
        employeeTitle.UseMnemonic = false;
        Controls.Add(employeeTitle);
        // records
        records.AllowUserToAddRows = false;
        records.AllowUserToDeleteRows = false;
        records.AllowUserToResizeRows = false;
        records.ReadOnly = true;
        records.RowHeadersVisible = false;
        records.MultiSelect = false;
        records.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        records.BackgroundColor = Color.White;
        records.BorderStyle = BorderStyle.None;
        records.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        records.GridColor = Color.FromArgb(208, 213, 221);
        records.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        records.Location = new Point(268, 152);
        records.Name = "records";
        records.Size = new Size(956, 370);
        records.TabIndex = 5;
        records.AccessibleName = "Daily time records";
        Controls.Add(records);
        // totals
        totals.TextAlign = ContentAlignment.MiddleLeft;
        totals.AutoEllipsis = true;
        totals.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        totals.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        totals.Location = new Point(268, 522);
        totals.Name = "totals";
        totals.Size = new Size(956, 40);
        totals.TabIndex = 6;
        totals.BackColor = Color.White;
        totals.Padding = new Padding(10, 0, 0, 0);
        Controls.Add(totals);
        // selection
        selection.BackColor = Color.White;
        selection.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        selection.Location = new Point(268, 572);
        selection.Name = "selection";
        selection.Size = new Size(956, 80);
        selection.TabIndex = 7;
        Controls.Add(selection);
        // schedule
        schedule.TextAlign = ContentAlignment.MiddleLeft;
        schedule.AutoEllipsis = true;
        schedule.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        schedule.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        schedule.Location = new Point(12, 6);
        schedule.Name = "schedule";
        schedule.Size = new Size(760, 24);
        schedule.TabIndex = 0;
        schedule.UseMnemonic = false;
        selection.Controls.Add(schedule);
        // dayDetails
        dayDetails.TextAlign = ContentAlignment.MiddleLeft;
        dayDetails.AutoEllipsis = true;
        dayDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dayDetails.Location = new Point(12, 30);
        dayDetails.Name = "dayDetails";
        dayDetails.Size = new Size(760, 22);
        dayDetails.TabIndex = 1;
        dayDetails.UseMnemonic = false;
        selection.Controls.Add(dayDetails);
        // dayNote
        dayNote.TextAlign = ContentAlignment.MiddleLeft;
        dayNote.AutoEllipsis = true;
        dayNote.ForeColor = Color.FromArgb(95, 107, 122);
        dayNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dayNote.Location = new Point(12, 52);
        dayNote.Name = "dayNote";
        dayNote.Size = new Size(760, 22);
        dayNote.TabIndex = 2;
        dayNote.UseMnemonic = false;
        selection.Controls.Add(dayNote);
        // review
        review.FlatStyle = FlatStyle.Flat;
        review.BackColor = Color.White;
        review.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        review.UseVisualStyleBackColor = false;
        review.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        review.Text = "&Review day…";
        review.Location = new Point(784, 22);
        review.Name = "review";
        review.Size = new Size(156, 36);
        review.TabIndex = 3;
        selection.Controls.Add(review);
        // message
        message.TextAlign = ContentAlignment.MiddleLeft;
        message.AutoEllipsis = true;
        message.ForeColor = Color.FromArgb(95, 107, 122);
        message.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        message.Location = new Point(16, 660);
        message.Name = "message";
        message.Size = new Size(1208, 32);
        message.TabIndex = 8;
        message.UseMnemonic = false;
        Controls.Add(message);
        // close
        close.FlatStyle = FlatStyle.Flat;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.UseVisualStyleBackColor = false;
        close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        close.Text = "Close";
        close.Location = new Point(1128, 10);
        close.Name = "close";
        close.Size = new Size(96, 32);
        close.TabIndex = 9;
        close.DialogResult = DialogResult.Cancel;
        Controls.Add(close);
        CancelButton = close;
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        staff.ResumeLayout(false);
        staff.PerformLayout();
        selection.ResumeLayout(false);
        selection.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)employees).EndInit();
        ((System.ComponentModel.ISupportInitialize)records).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
