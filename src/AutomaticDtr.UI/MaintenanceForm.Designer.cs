namespace AutomaticDtr.UI;

partial class MaintenanceForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Button schema;
    private Button backup;
    private Button restore;
    private Button close;
    private Panel toolbar;
    private Label first;
    private DateTimePicker from;
    private Label last;
    private DateTimePicker through;
    private ComboBox filter;
    private TextBox search;
    private Button refresh;
    private DataGridView grid;
    private Label status;
    private TextBox details;
    private Label pathLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        heading = new Label();
        schema = new Button();
        backup = new Button();
        restore = new Button();
        close = new Button();
        toolbar = new Panel();
        first = new Label();
        from = new DateTimePicker();
        last = new Label();
        through = new DateTimePicker();
        filter = new ComboBox();
        search = new TextBox();
        refresh = new Button();
        grid = new DataGridView();
        status = new Label();
        details = new TextBox();
        pathLabel = new Label();
        toolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(1120, 664);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "MaintenanceForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(1030, 560);
        // heading
        heading.AutoEllipsis = true;
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Text = "Audit log and backup";
        heading.Location = new Point(16, 8);
        heading.Size = new Size(360, 36);
        heading.Name = "heading";
        heading.TabIndex = 0;
        Controls.Add(heading);
        // schema
        schema.FlatStyle = FlatStyle.Flat;
        schema.UseVisualStyleBackColor = false;
        schema.BackColor = Color.White;
        schema.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        schema.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        schema.Text = "Database &structure";
        schema.Location = new Point(518, 10);
        schema.Size = new Size(158, 32);
        schema.Name = "schema";
        schema.TabIndex = 1;
        Controls.Add(schema);
        // backup
        backup.FlatStyle = FlatStyle.Flat;
        backup.UseVisualStyleBackColor = false;
        backup.BackColor = Color.FromArgb(47, 102, 144);
        backup.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        backup.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        backup.ForeColor = Color.White;
        backup.FlatAppearance.BorderSize = 0;
        backup.Text = "&Back up…";
        backup.Location = new Point(684, 10);
        backup.Size = new Size(142, 32);
        backup.Name = "backup";
        backup.TabIndex = 2;
        Controls.Add(backup);
        // restore
        restore.FlatStyle = FlatStyle.Flat;
        restore.UseVisualStyleBackColor = false;
        restore.BackColor = Color.White;
        restore.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        restore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        restore.Text = "&Restore…";
        restore.Location = new Point(834, 10);
        restore.Size = new Size(142, 32);
        restore.Name = "restore";
        restore.TabIndex = 3;
        Controls.Add(restore);
        // close
        close.FlatStyle = FlatStyle.Flat;
        close.UseVisualStyleBackColor = false;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        close.DialogResult = DialogResult.Cancel;
        close.Text = "Close";
        close.Location = new Point(984, 10);
        close.Size = new Size(120, 32);
        close.Name = "close";
        close.TabIndex = 4;
        Controls.Add(close);
        // toolbar
        toolbar.BackColor = Color.White;
        toolbar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        toolbar.Location = new Point(16, 52);
        toolbar.Size = new Size(1088, 56);
        toolbar.Name = "toolbar";
        toolbar.TabIndex = 5;
        Controls.Add(toolbar);
        // first
        first.AutoEllipsis = true;
        first.TextAlign = ContentAlignment.MiddleLeft;
        first.Text = "&From";
        first.Location = new Point(12, 14);
        first.Size = new Size(44, 26);
        first.Name = "first";
        first.TabIndex = 6;
        toolbar.Controls.Add(first);
        // from
        from.Format = DateTimePickerFormat.Custom;
        from.CustomFormat = "dd MMM yyyy";
        from.Location = new Point(60, 16);
        from.Size = new Size(140, 23);
        from.Name = "from";
        from.TabIndex = 7;
        toolbar.Controls.Add(from);
        // last
        last.AutoEllipsis = true;
        last.TextAlign = ContentAlignment.MiddleLeft;
        last.Text = "&Through";
        last.Location = new Point(212, 14);
        last.Size = new Size(60, 26);
        last.Name = "last";
        last.TabIndex = 8;
        toolbar.Controls.Add(last);
        // through
        through.Format = DateTimePickerFormat.Custom;
        through.CustomFormat = "dd MMM yyyy";
        through.Location = new Point(278, 16);
        through.Size = new Size(140, 23);
        through.Name = "through";
        through.TabIndex = 9;
        toolbar.Controls.Add(through);
        // filter
        filter.DropDownStyle = ComboBoxStyle.DropDownList;
        filter.AccessibleName = "Audit area";
        filter.Location = new Point(432, 16);
        filter.Size = new Size(160, 23);
        filter.Name = "filter";
        filter.TabIndex = 10;
        toolbar.Controls.Add(filter);
        // search
        search.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        search.PlaceholderText = "Search activity    Ctrl+F";
        search.Location = new Point(608, 16);
        search.Size = new Size(330, 23);
        search.Name = "search";
        search.TabIndex = 11;
        toolbar.Controls.Add(search);
        // refresh
        refresh.FlatStyle = FlatStyle.Flat;
        refresh.UseVisualStyleBackColor = false;
        refresh.BackColor = Color.White;
        refresh.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refresh.Text = "Refresh   F5";
        refresh.Location = new Point(954, 12);
        refresh.Size = new Size(120, 32);
        refresh.Name = "refresh";
        refresh.TabIndex = 12;
        toolbar.Controls.Add(refresh);
        // grid
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(208, 213, 221);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        grid.AccessibleName = "Audit log";
        grid.Location = new Point(16, 120);
        grid.Size = new Size(1088, 396);
        grid.Name = "grid";
        grid.TabIndex = 13;
        Controls.Add(grid);
        // status
        status.AutoEllipsis = true;
        status.TextAlign = ContentAlignment.MiddleLeft;
        status.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        status.ForeColor = Color.FromArgb(95, 107, 122);
        status.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        status.Location = new Point(16, 522);
        status.Size = new Size(1088, 26);
        status.Name = "status";
        status.TabIndex = 14;
        Controls.Add(status);
        // details
        details.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        details.Multiline = true;
        details.ReadOnly = true;
        details.ScrollBars = ScrollBars.Vertical;
        details.BackColor = Color.White;
        details.AccessibleName = "Audit detail";
        details.Location = new Point(16, 554);
        details.Size = new Size(1088, 58);
        details.Name = "details";
        details.TabIndex = 15;
        Controls.Add(details);
        // pathLabel
        pathLabel.AutoEllipsis = true;
        pathLabel.TextAlign = ContentAlignment.MiddleLeft;
        pathLabel.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        pathLabel.ForeColor = Color.FromArgb(95, 107, 122);
        pathLabel.UseMnemonic = false;
        pathLabel.Location = new Point(16, 620);
        pathLabel.Size = new Size(1088, 32);
        pathLabel.Name = "pathLabel";
        pathLabel.TabIndex = 16;
        Controls.Add(pathLabel);
        CancelButton = close;
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion
}
