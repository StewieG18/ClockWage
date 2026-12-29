namespace AutomaticDtr.UI;

partial class CalendarForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Label summary;
    private Panel toolbar;
    private Button previous;
    private ComboBox month;
    private NumericUpDown year;
    private Button next;
    private Button today;
    private Label viewLabel;
    private ComboBox department;
    private Button refresh;
    private DataGridView calendar;
    private Panel detail;
    private Label dateLabel;
    private Label typeLabel;
    private Label descriptionLabel;
    private Label scopeLabel;
    private Label authorLabel;
    private Button setDay;
    private Button remove;
    private Panel records;
    private Label entriesLabel;
    private TextBox search;
    private DataGridView entries;
    private Label listStatus;
    private Panel legend;
    private Label regular;
    private Label special;
    private Label doublePay;
    private Label half;
    private Label noWork;
    private Label ordinary;
    private Label deptHint;
    private Label status;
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
        summary = new Label();
        toolbar = new Panel();
        previous = new Button();
        month = new ComboBox();
        year = new NumericUpDown();
        next = new Button();
        today = new Button();
        viewLabel = new Label();
        department = new ComboBox();
        refresh = new Button();
        calendar = new DataGridView();
        detail = new Panel();
        dateLabel = new Label();
        typeLabel = new Label();
        descriptionLabel = new Label();
        scopeLabel = new Label();
        authorLabel = new Label();
        setDay = new Button();
        remove = new Button();
        records = new Panel();
        entriesLabel = new Label();
        search = new TextBox();
        entries = new DataGridView();
        listStatus = new Label();
        legend = new Panel();
        regular = new Label();
        special = new Label();
        doublePay = new Label();
        half = new Label();
        noWork = new Label();
        ordinary = new Label();
        deptHint = new Label();
        status = new Label();
        close = new Button();
        toolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)year).BeginInit();
        ((System.ComponentModel.ISupportInitialize)calendar).BeginInit();
        detail.SuspendLayout();
        records.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)entries).BeginInit();
        legend.SuspendLayout();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(1224, 704);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "CalendarForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(1088, 660);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(480, 36);
        heading.TabIndex = 0;
        heading.Text = "Calendar and holidays";
        Controls.Add(heading);
        // summary
        summary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        summary.TextAlign = ContentAlignment.MiddleRight;
        summary.AutoEllipsis = true;
        summary.ForeColor = Color.FromArgb(95, 107, 122);
        summary.Location = new Point(600, 12);
        summary.Name = "summary";
        summary.Size = new Size(608, 28);
        summary.TabIndex = 1;
        summary.UseMnemonic = false;
        Controls.Add(summary);
        // toolbar
        toolbar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        toolbar.BackColor = Color.White;
        toolbar.Location = new Point(16, 48);
        toolbar.Name = "toolbar";
        toolbar.Size = new Size(1192, 48);
        toolbar.TabIndex = 2;
        // previous
        previous.FlatStyle = FlatStyle.Flat;
        previous.BackColor = Color.White;
        previous.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        previous.UseVisualStyleBackColor = false;
        previous.Location = new Point(8, 8);
        previous.Name = "previous";
        previous.Size = new Size(96, 32);
        previous.TabIndex = 3;
        previous.Text = "&Previous";
        toolbar.Controls.Add(previous);
        // month
        month.DropDownStyle = ComboBoxStyle.DropDownList;
        month.Location = new Point(112, 12);
        month.Name = "month";
        month.Size = new Size(144, 23);
        month.TabIndex = 4;
        month.AccessibleName = "Month";
        toolbar.Controls.Add(month);
        // year
        year.Location = new Point(264, 12);
        year.Name = "year";
        year.Size = new Size(88, 23);
        year.TabIndex = 5;
        year.AccessibleName = "Year";
        year.Maximum = 9999;
        year.Minimum = 1;
        toolbar.Controls.Add(year);
        // next
        next.FlatStyle = FlatStyle.Flat;
        next.BackColor = Color.White;
        next.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        next.UseVisualStyleBackColor = false;
        next.Location = new Point(360, 8);
        next.Name = "next";
        next.Size = new Size(80, 32);
        next.TabIndex = 6;
        next.Text = "&Next";
        toolbar.Controls.Add(next);
        // today
        today.FlatStyle = FlatStyle.Flat;
        today.BackColor = Color.White;
        today.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        today.UseVisualStyleBackColor = false;
        today.Location = new Point(448, 8);
        today.Name = "today";
        today.Size = new Size(88, 32);
        today.TabIndex = 7;
        today.Text = "&Today";
        toolbar.Controls.Add(today);
        // viewLabel
        viewLabel.TextAlign = ContentAlignment.MiddleLeft;
        viewLabel.AutoEllipsis = true;
        viewLabel.Location = new Point(568, 12);
        viewLabel.Name = "viewLabel";
        viewLabel.Size = new Size(72, 24);
        viewLabel.TabIndex = 8;
        viewLabel.Text = "&View";
        toolbar.Controls.Add(viewLabel);
        // department
        department.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        department.DropDownStyle = ComboBoxStyle.DropDownList;
        department.Location = new Point(616, 12);
        department.Name = "department";
        department.Size = new Size(440, 23);
        department.TabIndex = 9;
        department.AccessibleName = "Calendar view";
        toolbar.Controls.Add(department);
        // refresh
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refresh.FlatStyle = FlatStyle.Flat;
        refresh.BackColor = Color.White;
        refresh.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        refresh.UseVisualStyleBackColor = false;
        refresh.Location = new Point(1072, 8);
        refresh.Name = "refresh";
        refresh.Size = new Size(112, 32);
        refresh.TabIndex = 10;
        refresh.Text = "Refresh   F5";
        toolbar.Controls.Add(refresh);
        Controls.Add(toolbar);
        // calendar
        calendar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        calendar.AllowUserToAddRows = false;
        calendar.AllowUserToDeleteRows = false;
        calendar.AllowUserToResizeRows = false;
        calendar.AutoGenerateColumns = false;
        calendar.BackgroundColor = Color.White;
        calendar.BorderStyle = BorderStyle.None;
        calendar.CellBorderStyle = DataGridViewCellBorderStyle.Single;
        calendar.ColumnHeadersHeight = 30;
        calendar.GridColor = Color.FromArgb(208, 213, 221);
        calendar.MultiSelect = false;
        calendar.ReadOnly = true;
        calendar.RowHeadersVisible = false;
        calendar.RowTemplate.Height = 26;
        calendar.SelectionMode = DataGridViewSelectionMode.CellSelect;
        calendar.Location = new Point(16, 104);
        calendar.Name = "calendar";
        calendar.Size = new Size(816, 516);
        calendar.TabIndex = 11;
        calendar.AccessibleName = "Monthly calendar";
        calendar.ScrollBars = ScrollBars.None;
        calendar.AllowUserToResizeColumns = false;
        Controls.Add(calendar);
        // detail
        detail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        detail.BackColor = Color.White;
        detail.Location = new Point(848, 104);
        detail.Name = "detail";
        detail.Size = new Size(360, 208);
        detail.TabIndex = 12;
        // dateLabel
        dateLabel.TextAlign = ContentAlignment.MiddleLeft;
        dateLabel.AutoEllipsis = true;
        dateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dateLabel.Location = new Point(12, 8);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(336, 24);
        dateLabel.TabIndex = 13;
        detail.Controls.Add(dateLabel);
        // typeLabel
        typeLabel.TextAlign = ContentAlignment.MiddleLeft;
        typeLabel.AutoEllipsis = true;
        typeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        typeLabel.Location = new Point(12, 36);
        typeLabel.Name = "typeLabel";
        typeLabel.Size = new Size(336, 28);
        typeLabel.TabIndex = 14;
        typeLabel.Padding = new Padding(8, 0, 0, 0);
        detail.Controls.Add(typeLabel);
        // descriptionLabel
        descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
        descriptionLabel.AutoEllipsis = true;
        descriptionLabel.Location = new Point(12, 68);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Size = new Size(336, 40);
        descriptionLabel.TabIndex = 15;
        descriptionLabel.UseMnemonic = false;
        detail.Controls.Add(descriptionLabel);
        // scopeLabel
        scopeLabel.TextAlign = ContentAlignment.MiddleLeft;
        scopeLabel.AutoEllipsis = true;
        scopeLabel.ForeColor = Color.FromArgb(95, 107, 122);
        scopeLabel.Location = new Point(12, 110);
        scopeLabel.Name = "scopeLabel";
        scopeLabel.Size = new Size(336, 22);
        scopeLabel.TabIndex = 16;
        scopeLabel.UseMnemonic = false;
        detail.Controls.Add(scopeLabel);
        // authorLabel
        authorLabel.TextAlign = ContentAlignment.MiddleLeft;
        authorLabel.AutoEllipsis = true;
        authorLabel.ForeColor = Color.FromArgb(95, 107, 122);
        authorLabel.Location = new Point(12, 132);
        authorLabel.Name = "authorLabel";
        authorLabel.Size = new Size(336, 22);
        authorLabel.TabIndex = 17;
        authorLabel.UseMnemonic = false;
        detail.Controls.Add(authorLabel);
        // setDay
        setDay.FlatStyle = FlatStyle.Flat;
        setDay.BackColor = Color.FromArgb(47, 102, 144);
        setDay.UseVisualStyleBackColor = false;
        setDay.ForeColor = Color.White;
        setDay.FlatAppearance.BorderSize = 0;
        setDay.Location = new Point(12, 164);
        setDay.Name = "setDay";
        setDay.Size = new Size(188, 32);
        setDay.TabIndex = 18;
        setDay.Text = "&Set day…";
        detail.Controls.Add(setDay);
        // remove
        remove.FlatStyle = FlatStyle.Flat;
        remove.BackColor = Color.White;
        remove.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        remove.UseVisualStyleBackColor = false;
        remove.Location = new Point(208, 164);
        remove.Name = "remove";
        remove.Size = new Size(140, 32);
        remove.TabIndex = 19;
        remove.Text = "&Remove";
        detail.Controls.Add(remove);
        Controls.Add(detail);
        // records
        records.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        records.BackColor = Color.White;
        records.Location = new Point(848, 320);
        records.Name = "records";
        records.Size = new Size(360, 300);
        records.TabIndex = 20;
        // entriesLabel
        entriesLabel.TextAlign = ContentAlignment.MiddleLeft;
        entriesLabel.AutoEllipsis = true;
        entriesLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        entriesLabel.Location = new Point(12, 8);
        entriesLabel.Name = "entriesLabel";
        entriesLabel.Size = new Size(336, 24);
        entriesLabel.TabIndex = 21;
        entriesLabel.Text = "Saved entries this month";
        records.Controls.Add(entriesLabel);
        // search
        search.Location = new Point(12, 36);
        search.Name = "search";
        search.Size = new Size(336, 23);
        search.TabIndex = 22;
        search.PlaceholderText = "Search name, department or type   (Ctrl+F)";
        search.AccessibleName = "Search all monthly entries";
        records.Controls.Add(search);
        // entries
        entries.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
        entries.AllowUserToAddRows = false;
        entries.AllowUserToDeleteRows = false;
        entries.AllowUserToResizeRows = false;
        entries.AutoGenerateColumns = false;
        entries.BackgroundColor = Color.White;
        entries.BorderStyle = BorderStyle.None;
        entries.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        entries.ColumnHeadersHeight = 30;
        entries.GridColor = Color.FromArgb(208, 213, 221);
        entries.MultiSelect = false;
        entries.ReadOnly = true;
        entries.RowHeadersVisible = false;
        entries.RowTemplate.Height = 26;
        entries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        entries.Location = new Point(0, 68);
        entries.Name = "entries";
        entries.Size = new Size(360, 202);
        entries.TabIndex = 23;
        entries.AccessibleName = "Calendar entries for all departments";
        records.Controls.Add(entries);
        // listStatus
        listStatus.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        listStatus.TextAlign = ContentAlignment.MiddleLeft;
        listStatus.AutoEllipsis = true;
        listStatus.ForeColor = Color.FromArgb(95, 107, 122);
        listStatus.Location = new Point(12, 272);
        listStatus.Name = "listStatus";
        listStatus.Size = new Size(336, 24);
        listStatus.TabIndex = 24;
        records.Controls.Add(listStatus);
        Controls.Add(records);
        // legend
        legend.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        legend.BackColor = Color.White;
        legend.Location = new Point(16, 628);
        legend.Name = "legend";
        legend.Size = new Size(1192, 32);
        legend.TabIndex = 25;
        // regular
        regular.TextAlign = ContentAlignment.MiddleCenter;
        regular.AutoEllipsis = true;
        regular.Location = new Point(8, 4);
        regular.Name = "regular";
        regular.Size = new Size(148, 24);
        regular.TabIndex = 26;
        regular.Text = "Regular Holiday";
        regular.BackColor = Color.FromArgb(246, 213, 211);
        legend.Controls.Add(regular);
        // special
        special.TextAlign = ContentAlignment.MiddleCenter;
        special.AutoEllipsis = true;
        special.Location = new Point(164, 4);
        special.Name = "special";
        special.Size = new Size(168, 24);
        special.TabIndex = 27;
        special.Text = "Special Non-Working";
        special.BackColor = Color.FromArgb(252, 232, 195);
        legend.Controls.Add(special);
        // doublePay
        doublePay.TextAlign = ContentAlignment.MiddleCenter;
        doublePay.AutoEllipsis = true;
        doublePay.Location = new Point(340, 4);
        doublePay.Name = "doublePay";
        doublePay.Size = new Size(128, 24);
        doublePay.TabIndex = 28;
        doublePay.Text = "Double Pay";
        doublePay.BackColor = Color.FromArgb(213, 232, 218);
        legend.Controls.Add(doublePay);
        // half
        half.TextAlign = ContentAlignment.MiddleCenter;
        half.AutoEllipsis = true;
        half.Location = new Point(476, 4);
        half.Name = "half";
        half.Size = new Size(120, 24);
        half.TabIndex = 29;
        half.Text = "Half Day";
        half.BackColor = Color.FromArgb(214, 228, 240);
        legend.Controls.Add(half);
        // noWork
        noWork.TextAlign = ContentAlignment.MiddleCenter;
        noWork.AutoEllipsis = true;
        noWork.Location = new Point(604, 4);
        noWork.Name = "noWork";
        noWork.Size = new Size(120, 24);
        noWork.TabIndex = 30;
        noWork.Text = "No Work";
        noWork.BackColor = Color.FromArgb(228, 231, 235);
        legend.Controls.Add(noWork);
        // ordinary
        ordinary.TextAlign = ContentAlignment.MiddleCenter;
        ordinary.AutoEllipsis = true;
        ordinary.BackColor = Color.White;
        ordinary.Location = new Point(732, 4);
        ordinary.Name = "ordinary";
        ordinary.Size = new Size(112, 24);
        ordinary.TabIndex = 31;
        ordinary.Text = "Ordinary";
        legend.Controls.Add(ordinary);
        // deptHint
        deptHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        deptHint.TextAlign = ContentAlignment.MiddleRight;
        deptHint.AutoEllipsis = true;
        deptHint.ForeColor = Color.FromArgb(95, 107, 122);
        deptHint.Location = new Point(852, 4);
        deptHint.Name = "deptHint";
        deptHint.Size = new Size(332, 24);
        deptHint.TabIndex = 32;
        deptHint.Text = "Dept. = department entry";
        legend.Controls.Add(deptHint);
        Controls.Add(legend);
        // status
        status.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        status.TextAlign = ContentAlignment.MiddleLeft;
        status.AutoEllipsis = true;
        status.ForeColor = Color.FromArgb(95, 107, 122);
        status.Location = new Point(16, 666);
        status.Name = "status";
        status.Size = new Size(1064, 30);
        status.TabIndex = 33;
        status.UseMnemonic = false;
        Controls.Add(status);
        // close
        close.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        close.FlatStyle = FlatStyle.Flat;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.UseVisualStyleBackColor = false;
        close.Location = new Point(1096, 666);
        close.Name = "close";
        close.Size = new Size(112, 30);
        close.TabIndex = 34;
        close.Text = "Close";
        close.DialogResult = DialogResult.Cancel;
        Controls.Add(close);
        CancelButton = close;
        legend.ResumeLayout(false);
        legend.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)entries).EndInit();
        records.ResumeLayout(false);
        records.PerformLayout();
        detail.ResumeLayout(false);
        detail.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)calendar).EndInit();
        ((System.ComponentModel.ISupportInitialize)year).EndInit();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
