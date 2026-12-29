namespace AutomaticDtr.UI;

partial class AttendanceImportForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Button historyButton;
    private Panel files;
    private Button browse;
    private TextBox filePath;
    private Label formatLabel;
    private Label profileLabel;
    private ComboBox profiles;
    private Label nameLabel;
    private TextBox profileName;
    private Button saveProfile;
    private Panel layout;
    private Label sourceLabel;
    private ComboBox sheet;
    private Label separatorLabel;
    private ComboBox separator;
    private Label headerLabel;
    private NumericUpDown headers;
    private Button applyLayout;
    private Label patternLabel;
    private ComboBox pattern;
    private Label idLabel;
    private ComboBox idColumn;
    private Label stampLabel;
    private ComboBox stampColumn;
    private Label timeLabel;
    private ComboBox timeColumn;
    private Label directionLabel;
    private ComboBox directionColumn;
    private Label help;
    private Button previewButton;
    private Label filterLabel;
    private ComboBox filter;
    private TextBox search;
    private Label counts;
    private DataGridView grid;
    private Label status;
    private Label rowCount;
    private Button commit;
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
        historyButton = new Button();
        files = new Panel();
        browse = new Button();
        filePath = new TextBox();
        formatLabel = new Label();
        profileLabel = new Label();
        profiles = new ComboBox();
        nameLabel = new Label();
        profileName = new TextBox();
        saveProfile = new Button();
        layout = new Panel();
        sourceLabel = new Label();
        sheet = new ComboBox();
        separatorLabel = new Label();
        separator = new ComboBox();
        headerLabel = new Label();
        headers = new NumericUpDown();
        applyLayout = new Button();
        patternLabel = new Label();
        pattern = new ComboBox();
        idLabel = new Label();
        idColumn = new ComboBox();
        stampLabel = new Label();
        stampColumn = new ComboBox();
        timeLabel = new Label();
        timeColumn = new ComboBox();
        directionLabel = new Label();
        directionColumn = new ComboBox();
        help = new Label();
        previewButton = new Button();
        filterLabel = new Label();
        filter = new ComboBox();
        search = new TextBox();
        counts = new Label();
        grid = new DataGridView();
        status = new Label();
        rowCount = new Label();
        commit = new Button();
        close = new Button();
        files.SuspendLayout();
        layout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)headers).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(1120, 704);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "AttendanceImportForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(1032, 610);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(520, 36);
        heading.TabIndex = 0;
        heading.Text = "Import attendance";
        Controls.Add(heading);
        // historyButton
        historyButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        historyButton.FlatStyle = FlatStyle.Flat;
        historyButton.BackColor = Color.White;
        historyButton.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        historyButton.UseVisualStyleBackColor = false;
        historyButton.Location = new Point(952, 10);
        historyButton.Name = "historyButton";
        historyButton.Size = new Size(152, 30);
        historyButton.TabIndex = 1;
        historyButton.Text = "Import &history";
        Controls.Add(historyButton);
        // files
        files.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        files.BackColor = Color.White;
        files.Location = new Point(16, 48);
        files.Name = "files";
        files.Size = new Size(1088, 88);
        files.TabIndex = 2;
        // browse
        browse.FlatStyle = FlatStyle.Flat;
        browse.BackColor = Color.FromArgb(47, 102, 144);
        browse.UseVisualStyleBackColor = false;
        browse.ForeColor = Color.White;
        browse.FlatAppearance.BorderSize = 0;
        browse.Location = new Point(8, 8);
        browse.Name = "browse";
        browse.Size = new Size(124, 32);
        browse.TabIndex = 3;
        browse.Text = "&Choose file…";
        files.Controls.Add(browse);
        // filePath
        filePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        filePath.Location = new Point(144, 12);
        filePath.Name = "filePath";
        filePath.Size = new Size(780, 23);
        filePath.TabIndex = 4;
        filePath.ReadOnly = true;
        filePath.PlaceholderText = "DAT, TXT, CSV, XLS, XLSX or MDB";
        filePath.AccessibleName = "Attendance export";
        files.Controls.Add(filePath);
        // formatLabel
        formatLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        formatLabel.TextAlign = ContentAlignment.MiddleLeft;
        formatLabel.AutoEllipsis = true;
        formatLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        formatLabel.Location = new Point(936, 8);
        formatLabel.Name = "formatLabel";
        formatLabel.Size = new Size(144, 32);
        formatLabel.TabIndex = 5;
        files.Controls.Add(formatLabel);
        // profileLabel
        profileLabel.TextAlign = ContentAlignment.MiddleLeft;
        profileLabel.AutoEllipsis = true;
        profileLabel.Location = new Point(8, 48);
        profileLabel.Name = "profileLabel";
        profileLabel.Size = new Size(128, 28);
        profileLabel.TabIndex = 6;
        profileLabel.Text = "Mapping pro&file";
        files.Controls.Add(profileLabel);
        // profiles
        profiles.DropDownStyle = ComboBoxStyle.DropDownList;
        profiles.Location = new Point(144, 50);
        profiles.Name = "profiles";
        profiles.Size = new Size(300, 23);
        profiles.TabIndex = 7;
        files.Controls.Add(profiles);
        // nameLabel
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        nameLabel.AutoEllipsis = true;
        nameLabel.Location = new Point(460, 48);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(96, 28);
        nameLabel.TabIndex = 8;
        nameLabel.Text = "Profile &name";
        files.Controls.Add(nameLabel);
        // profileName
        profileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        profileName.Location = new Point(556, 50);
        profileName.Name = "profileName";
        profileName.Size = new Size(376, 23);
        profileName.TabIndex = 9;
        profileName.MaxLength = 80;
        profileName.PlaceholderText = "Name for this layout";
        files.Controls.Add(profileName);
        // saveProfile
        saveProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        saveProfile.FlatStyle = FlatStyle.Flat;
        saveProfile.BackColor = Color.White;
        saveProfile.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        saveProfile.UseVisualStyleBackColor = false;
        saveProfile.Location = new Point(944, 46);
        saveProfile.Name = "saveProfile";
        saveProfile.Size = new Size(136, 32);
        saveProfile.TabIndex = 10;
        saveProfile.Text = "&Save profile";
        files.Controls.Add(saveProfile);
        Controls.Add(files);
        // layout
        layout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        layout.BackColor = Color.White;
        layout.Location = new Point(16, 144);
        layout.Name = "layout";
        layout.Size = new Size(1088, 148);
        layout.TabIndex = 11;
        // sourceLabel
        sourceLabel.TextAlign = ContentAlignment.MiddleLeft;
        sourceLabel.AutoEllipsis = true;
        sourceLabel.Location = new Point(8, 4);
        sourceLabel.Name = "sourceLabel";
        sourceLabel.Size = new Size(224, 20);
        sourceLabel.TabIndex = 12;
        sourceLabel.Text = "Sheet or &table";
        layout.Controls.Add(sourceLabel);
        // sheet
        sheet.DropDownStyle = ComboBoxStyle.DropDownList;
        sheet.Location = new Point(8, 26);
        sheet.Name = "sheet";
        sheet.Size = new Size(224, 23);
        sheet.TabIndex = 13;
        layout.Controls.Add(sheet);
        // separatorLabel
        separatorLabel.TextAlign = ContentAlignment.MiddleLeft;
        separatorLabel.AutoEllipsis = true;
        separatorLabel.Location = new Point(248, 4);
        separatorLabel.Name = "separatorLabel";
        separatorLabel.Size = new Size(136, 20);
        separatorLabel.TabIndex = 14;
        separatorLabel.Text = "&Delimiter";
        layout.Controls.Add(separatorLabel);
        // separator
        separator.DropDownStyle = ComboBoxStyle.DropDownList;
        separator.Location = new Point(248, 26);
        separator.Name = "separator";
        separator.Size = new Size(136, 23);
        separator.TabIndex = 15;
        layout.Controls.Add(separator);
        // headerLabel
        headerLabel.TextAlign = ContentAlignment.MiddleLeft;
        headerLabel.AutoEllipsis = true;
        headerLabel.Location = new Point(400, 4);
        headerLabel.Name = "headerLabel";
        headerLabel.Size = new Size(112, 20);
        headerLabel.TabIndex = 16;
        headerLabel.Text = "Header &rows";
        layout.Controls.Add(headerLabel);
        // headers
        headers.Location = new Point(400, 26);
        headers.Name = "headers";
        headers.Size = new Size(112, 23);
        headers.TabIndex = 17;
        headers.Maximum = 250000;
        layout.Controls.Add(headers);
        // applyLayout
        applyLayout.FlatStyle = FlatStyle.Flat;
        applyLayout.BackColor = Color.White;
        applyLayout.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        applyLayout.UseVisualStyleBackColor = false;
        applyLayout.Location = new Point(528, 20);
        applyLayout.Name = "applyLayout";
        applyLayout.Size = new Size(144, 32);
        applyLayout.TabIndex = 18;
        applyLayout.Text = "Read co&lumns";
        layout.Controls.Add(applyLayout);
        // patternLabel
        patternLabel.TextAlign = ContentAlignment.MiddleLeft;
        patternLabel.AutoEllipsis = true;
        patternLabel.Location = new Point(688, 4);
        patternLabel.Name = "patternLabel";
        patternLabel.Size = new Size(350, 20);
        patternLabel.TabIndex = 19;
        patternLabel.Text = "Date and time format (local time)";
        layout.Controls.Add(patternLabel);
        // pattern
        pattern.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pattern.Location = new Point(688, 26);
        pattern.Name = "pattern";
        pattern.Size = new Size(392, 23);
        pattern.TabIndex = 20;
        pattern.AccessibleName = "Timestamp format";
        layout.Controls.Add(pattern);
        // idLabel
        idLabel.TextAlign = ContentAlignment.MiddleLeft;
        idLabel.AutoEllipsis = true;
        idLabel.Location = new Point(8, 60);
        idLabel.Name = "idLabel";
        idLabel.Size = new Size(232, 20);
        idLabel.TabIndex = 21;
        idLabel.Text = "&Biometric user ID";
        layout.Controls.Add(idLabel);
        // idColumn
        idColumn.DropDownStyle = ComboBoxStyle.DropDownList;
        idColumn.Location = new Point(8, 82);
        idColumn.Name = "idColumn";
        idColumn.Size = new Size(232, 23);
        idColumn.TabIndex = 22;
        layout.Controls.Add(idColumn);
        // stampLabel
        stampLabel.TextAlign = ContentAlignment.MiddleLeft;
        stampLabel.AutoEllipsis = true;
        stampLabel.Location = new Point(256, 60);
        stampLabel.Name = "stampLabel";
        stampLabel.Size = new Size(260, 20);
        stampLabel.TabIndex = 23;
        stampLabel.Text = "Time&stamp or date";
        layout.Controls.Add(stampLabel);
        // stampColumn
        stampColumn.DropDownStyle = ComboBoxStyle.DropDownList;
        stampColumn.Location = new Point(256, 82);
        stampColumn.Name = "stampColumn";
        stampColumn.Size = new Size(260, 23);
        stampColumn.TabIndex = 24;
        layout.Controls.Add(stampColumn);
        // timeLabel
        timeLabel.TextAlign = ContentAlignment.MiddleLeft;
        timeLabel.AutoEllipsis = true;
        timeLabel.Location = new Point(532, 60);
        timeLabel.Name = "timeLabel";
        timeLabel.Size = new Size(212, 20);
        timeLabel.TabIndex = 25;
        timeLabel.Text = "Separate time (optional)";
        layout.Controls.Add(timeLabel);
        // timeColumn
        timeColumn.DropDownStyle = ComboBoxStyle.DropDownList;
        timeColumn.Location = new Point(532, 82);
        timeColumn.Name = "timeColumn";
        timeColumn.Size = new Size(212, 23);
        timeColumn.TabIndex = 26;
        timeColumn.AccessibleName = "Separate time column";
        layout.Controls.Add(timeColumn);
        // directionLabel
        directionLabel.TextAlign = ContentAlignment.MiddleLeft;
        directionLabel.AutoEllipsis = true;
        directionLabel.Location = new Point(760, 60);
        directionLabel.Name = "directionLabel";
        directionLabel.Size = new Size(250, 20);
        directionLabel.TabIndex = 27;
        directionLabel.Text = "Direction (optional)";
        layout.Controls.Add(directionLabel);
        // directionColumn
        directionColumn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        directionColumn.DropDownStyle = ComboBoxStyle.DropDownList;
        directionColumn.Location = new Point(760, 82);
        directionColumn.Name = "directionColumn";
        directionColumn.Size = new Size(320, 23);
        directionColumn.TabIndex = 28;
        directionColumn.AccessibleName = "Direction column";
        layout.Controls.Add(directionColumn);
        // help
        help.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        help.TextAlign = ContentAlignment.MiddleLeft;
        help.AutoEllipsis = true;
        help.ForeColor = Color.FromArgb(95, 107, 122);
        help.Location = new Point(8, 114);
        help.Name = "help";
        help.Size = new Size(1064, 24);
        help.TabIndex = 29;
        help.Text = "The last header row supplies column names. Use 0 for a log without headers. Direction codes 0 and 1 mean In and Out.";
        layout.Controls.Add(help);
        Controls.Add(layout);
        // previewButton
        previewButton.FlatStyle = FlatStyle.Flat;
        previewButton.BackColor = Color.White;
        previewButton.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        previewButton.UseVisualStyleBackColor = false;
        previewButton.Location = new Point(16, 304);
        previewButton.Name = "previewButton";
        previewButton.Size = new Size(124, 32);
        previewButton.TabIndex = 30;
        previewButton.Text = "&Preview";
        Controls.Add(previewButton);
        // filterLabel
        filterLabel.TextAlign = ContentAlignment.MiddleLeft;
        filterLabel.AutoEllipsis = true;
        filterLabel.Location = new Point(156, 306);
        filterLabel.Name = "filterLabel";
        filterLabel.Size = new Size(56, 26);
        filterLabel.TabIndex = 31;
        filterLabel.Text = "Result";
        Controls.Add(filterLabel);
        // filter
        filter.DropDownStyle = ComboBoxStyle.DropDownList;
        filter.Location = new Point(208, 308);
        filter.Name = "filter";
        filter.Size = new Size(144, 23);
        filter.TabIndex = 32;
        filter.AccessibleName = "Filter by result";
        Controls.Add(filter);
        // search
        search.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        search.Location = new Point(368, 308);
        search.Name = "search";
        search.Size = new Size(296, 23);
        search.TabIndex = 33;
        search.PlaceholderText = "Search ID, name, row or reason   (Ctrl+F)";
        search.AccessibleName = "Search preview";
        Controls.Add(search);
        // counts
        counts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        counts.TextAlign = ContentAlignment.MiddleRight;
        counts.AutoEllipsis = true;
        counts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        counts.Location = new Point(672, 304);
        counts.Name = "counts";
        counts.Size = new Size(432, 32);
        counts.TabIndex = 34;
        Controls.Add(counts);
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
        grid.Location = new Point(16, 344);
        grid.Name = "grid";
        grid.Size = new Size(1088, 268);
        grid.TabIndex = 35;
        grid.AccessibleName = "Attendance preview";
        Controls.Add(grid);
        // status
        status.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        status.TextAlign = ContentAlignment.MiddleLeft;
        status.AutoEllipsis = true;
        status.ForeColor = Color.FromArgb(95, 107, 122);
        status.Location = new Point(16, 620);
        status.Name = "status";
        status.Size = new Size(1088, 28);
        status.TabIndex = 36;
        status.Text = "Choose an attendance export to preview its punches.";
        status.UseMnemonic = false;
        Controls.Add(status);
        // rowCount
        rowCount.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        rowCount.TextAlign = ContentAlignment.MiddleLeft;
        rowCount.AutoEllipsis = true;
        rowCount.ForeColor = Color.FromArgb(95, 107, 122);
        rowCount.Location = new Point(16, 654);
        rowCount.Name = "rowCount";
        rowCount.Size = new Size(656, 32);
        rowCount.TabIndex = 37;
        Controls.Add(rowCount);
        // commit
        commit.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        commit.FlatStyle = FlatStyle.Flat;
        commit.BackColor = Color.FromArgb(47, 102, 144);
        commit.UseVisualStyleBackColor = false;
        commit.ForeColor = Color.White;
        commit.FlatAppearance.BorderSize = 0;
        commit.Location = new Point(784, 654);
        commit.Name = "commit";
        commit.Size = new Size(200, 32);
        commit.TabIndex = 38;
        commit.Text = "&Import";
        Controls.Add(commit);
        // close
        close.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        close.FlatStyle = FlatStyle.Flat;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.UseVisualStyleBackColor = false;
        close.Location = new Point(992, 654);
        close.Name = "close";
        close.Size = new Size(112, 32);
        close.TabIndex = 39;
        close.Text = "Close";
        Controls.Add(close);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)headers).EndInit();
        layout.ResumeLayout(false);
        layout.PerformLayout();
        files.ResumeLayout(false);
        files.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
