namespace AutomaticDtr.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel sidebar;
    private Label appLabel;
    private Label areaLabel;
    private ListBox areaList;
    private Label versionLabel;
    private TableLayoutPanel content;
    private Label titleLabel;
    private TableLayoutPanel toolbar;
    private Label searchLabel;
    private TextBox searchBox;
    private Label tableLabel;
    private ComboBox tableFilter;
    private Button checkButton;
    private Panel gridBorder;
    private DataGridView grid;
    private DataGridViewTextBoxColumn tableColumn;
    private DataGridViewTextBoxColumn nameColumn;
    private DataGridViewTextBoxColumn typeColumn;
    private DataGridViewTextBoxColumn nullableColumn;
    private DataGridViewTextBoxColumn keyColumn;
    private DataGridViewTextBoxColumn referenceColumn;
    private TableLayoutPanel status;
    private Label resultLabel;
    private Label checkResult;
    private TextBox filePath;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
        sidebar = new Panel();
        areaList = new ListBox();
        areaLabel = new Label();
        appLabel = new Label();
        versionLabel = new Label();
        content = new TableLayoutPanel();
        titleLabel = new Label();
        toolbar = new TableLayoutPanel();
        searchLabel = new Label();
        searchBox = new TextBox();
        tableLabel = new Label();
        tableFilter = new ComboBox();
        checkButton = new Button();
        gridBorder = new Panel();
        grid = new DataGridView();
        tableColumn = new DataGridViewTextBoxColumn();
        nameColumn = new DataGridViewTextBoxColumn();
        typeColumn = new DataGridViewTextBoxColumn();
        nullableColumn = new DataGridViewTextBoxColumn();
        keyColumn = new DataGridViewTextBoxColumn();
        referenceColumn = new DataGridViewTextBoxColumn();
        status = new TableLayoutPanel();
        resultLabel = new Label();
        checkResult = new Label();
        filePath = new TextBox();
        sidebar.SuspendLayout();
        content.SuspendLayout();
        toolbar.SuspendLayout();
        gridBorder.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        status.SuspendLayout();
        SuspendLayout();
        // sidebar
        sidebar.BackColor = Color.FromArgb(31, 58, 95);
        sidebar.Controls.Add(areaList);
        sidebar.Controls.Add(areaLabel);
        sidebar.Controls.Add(appLabel);
        sidebar.Controls.Add(versionLabel);
        sidebar.Dock = DockStyle.Left;
        sidebar.ForeColor = Color.White;
        sidebar.Name = "sidebar";
        sidebar.Size = new Size(184, 680);
        sidebar.TabIndex = 1;
        // appLabel
        appLabel.Dock = DockStyle.Top;
        appLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        appLabel.Height = 56;
        appLabel.Name = "appLabel";
        appLabel.Padding = new Padding(16, 0, 0, 0);
        appLabel.Text = "Automatic DTR";
        appLabel.TextAlign = ContentAlignment.MiddleLeft;
        // areaLabel
        areaLabel.Dock = DockStyle.Top;
        areaLabel.ForeColor = Color.FromArgb(214, 228, 240);
        areaLabel.Height = 32;
        areaLabel.Name = "areaLabel";
        areaLabel.Padding = new Padding(16, 0, 0, 0);
        areaLabel.Text = "Filter by &area";
        areaLabel.TextAlign = ContentAlignment.MiddleLeft;
        areaLabel.TabIndex = 0;
        // areaList
        areaList.AccessibleName = "Filter by area";
        areaList.BackColor = Color.FromArgb(31, 58, 95);
        areaList.BorderStyle = BorderStyle.None;
        areaList.Dock = DockStyle.Fill;
        areaList.DrawMode = DrawMode.OwnerDrawFixed;
        areaList.ForeColor = Color.White;
        areaList.IntegralHeight = false;
        areaList.ItemHeight = 36;
        areaList.Name = "areaList";
        areaList.TabIndex = 1;
        areaList.DrawItem += DrawArea;
        areaList.SelectedIndexChanged += AreaChanged;
        // versionLabel
        versionLabel.Dock = DockStyle.Bottom;
        versionLabel.ForeColor = Color.FromArgb(214, 228, 240);
        versionLabel.Height = 40;
        versionLabel.Name = "versionLabel";
        versionLabel.Padding = new Padding(16, 0, 0, 0);
        versionLabel.TextAlign = ContentAlignment.MiddleLeft;
        // content
        content.ColumnCount = 1;
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        content.Controls.Add(titleLabel, 0, 0);
        content.Controls.Add(toolbar, 0, 1);
        content.Controls.Add(gridBorder, 0, 2);
        content.Controls.Add(status, 0, 3);
        content.Controls.Add(filePath, 0, 4);
        content.Dock = DockStyle.Fill;
        content.Name = "content";
        content.Padding = new Padding(16, 8, 16, 8);
        content.RowCount = 5;
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        content.TabIndex = 0;
        // titleLabel
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Database structure";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // toolbar
        toolbar.BackColor = Color.White;
        toolbar.ColumnCount = 5;
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 216F));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        toolbar.Controls.Add(searchLabel, 0, 0);
        toolbar.Controls.Add(searchBox, 1, 0);
        toolbar.Controls.Add(tableLabel, 2, 0);
        toolbar.Controls.Add(tableFilter, 3, 0);
        toolbar.Controls.Add(checkButton, 4, 0);
        toolbar.Dock = DockStyle.Fill;
        toolbar.Margin = new Padding(0, 0, 0, 8);
        toolbar.Name = "toolbar";
        toolbar.RowCount = 1;
        toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        toolbar.TabIndex = 0;
        // searchLabel
        searchLabel.Anchor = AnchorStyles.Left;
        searchLabel.AutoSize = true;
        searchLabel.Margin = new Padding(8, 0, 8, 0);
        searchLabel.Name = "searchLabel";
        searchLabel.Text = "&Search";
        searchLabel.TabIndex = 0;
        // searchBox
        searchBox.AccessibleName = "Search tables and fields";
        searchBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        searchBox.Margin = new Padding(0);
        searchBox.Name = "searchBox";
        searchBox.PlaceholderText = "Table or field (Ctrl+F)";
        searchBox.TabIndex = 1;
        searchBox.TextChanged += FilterChanged;
        // tableLabel
        tableLabel.Anchor = AnchorStyles.Left;
        tableLabel.AutoSize = true;
        tableLabel.Margin = new Padding(16, 0, 8, 0);
        tableLabel.Name = "tableLabel";
        tableLabel.Text = "&Table";
        tableLabel.TabIndex = 2;
        // tableFilter
        tableFilter.AccessibleName = "Table";
        tableFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        tableFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        tableFilter.Margin = new Padding(0);
        tableFilter.Name = "tableFilter";
        tableFilter.TabIndex = 3;
        tableFilter.SelectedIndexChanged += FilterChanged;
        // checkButton
        checkButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        checkButton.BackColor = Color.FromArgb(47, 102, 144);
        checkButton.FlatAppearance.BorderSize = 0;
        checkButton.FlatStyle = FlatStyle.Flat;
        checkButton.ForeColor = Color.White;
        checkButton.Margin = new Padding(16, 0, 8, 0);
        checkButton.Name = "checkButton";
        checkButton.Size = new Size(128, 28);
        checkButton.TabIndex = 4;
        checkButton.Text = "&Check database";
        checkButton.UseVisualStyleBackColor = false;
        checkButton.Click += CheckDatabase;
        // gridBorder
        gridBorder.BackColor = Color.FromArgb(208, 213, 221);
        gridBorder.Controls.Add(grid);
        gridBorder.Dock = DockStyle.Fill;
        gridBorder.Margin = new Padding(0);
        gridBorder.Name = "gridBorder";
        gridBorder.Padding = new Padding(1);
        gridBorder.TabIndex = 1;
        // grid
        grid.AccessibleName = "Database fields";
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoGenerateColumns = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        headerStyle.BackColor = Color.FromArgb(244, 245, 247);
        headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        headerStyle.ForeColor = Color.FromArgb(31, 41, 51);
        headerStyle.Padding = new Padding(4, 0, 0, 0);
        headerStyle.SelectionBackColor = Color.FromArgb(244, 245, 247);
        headerStyle.SelectionForeColor = Color.FromArgb(31, 41, 51);
        grid.ColumnHeadersDefaultCellStyle = headerStyle;
        grid.ColumnHeadersHeight = 30;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.Columns.AddRange(tableColumn, nameColumn, typeColumn, nullableColumn, keyColumn, referenceColumn);
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        cellStyle.BackColor = Color.White;
        cellStyle.ForeColor = Color.FromArgb(31, 41, 51);
        cellStyle.Padding = new Padding(4, 0, 0, 0);
        cellStyle.SelectionBackColor = Color.FromArgb(214, 228, 240);
        cellStyle.SelectionForeColor = Color.FromArgb(31, 41, 51);
        grid.DefaultCellStyle = cellStyle;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Color.FromArgb(208, 213, 221);
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.MinimumHeight = 24;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.TabIndex = 0;
        // tableColumn
        tableColumn.DataPropertyName = "Table";
        tableColumn.FillWeight = 22F;
        tableColumn.HeaderText = "Table";
        tableColumn.MinimumWidth = 160;
        tableColumn.Name = "tableColumn";
        tableColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // nameColumn
        nameColumn.DataPropertyName = "Column";
        nameColumn.FillWeight = 25F;
        nameColumn.HeaderText = "Field";
        nameColumn.MinimumWidth = 200;
        nameColumn.Name = "nameColumn";
        nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // typeColumn
        typeColumn.DataPropertyName = "Type";
        typeColumn.FillWeight = 11F;
        typeColumn.HeaderText = "Type";
        typeColumn.MinimumWidth = 80;
        typeColumn.Name = "typeColumn";
        typeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // nullableColumn
        nullableColumn.DataPropertyName = "Nullable";
        nullableColumn.FillWeight = 11F;
        nullableColumn.HeaderText = "Nullable";
        nullableColumn.MinimumWidth = 80;
        nullableColumn.Name = "nullableColumn";
        nullableColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // keyColumn
        keyColumn.DataPropertyName = "Key";
        keyColumn.FillWeight = 8F;
        keyColumn.HeaderText = "Key";
        keyColumn.MinimumWidth = 56;
        keyColumn.Name = "keyColumn";
        keyColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // referenceColumn
        referenceColumn.DataPropertyName = "References";
        referenceColumn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        referenceColumn.FillWeight = 25F;
        referenceColumn.HeaderText = "References";
        referenceColumn.MinimumWidth = 200;
        referenceColumn.Name = "referenceColumn";
        referenceColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // status
        status.ColumnCount = 2;
        status.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        status.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        status.Controls.Add(resultLabel, 0, 0);
        status.Controls.Add(checkResult, 1, 0);
        status.Dock = DockStyle.Fill;
        status.Margin = new Padding(0);
        status.Name = "status";
        status.RowCount = 1;
        status.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // resultLabel
        resultLabel.Dock = DockStyle.Fill;
        resultLabel.Margin = new Padding(0);
        resultLabel.Name = "resultLabel";
        resultLabel.TextAlign = ContentAlignment.MiddleLeft;
        // checkResult
        checkResult.Dock = DockStyle.Fill;
        checkResult.Margin = new Padding(0);
        checkResult.Name = "checkResult";
        checkResult.TextAlign = ContentAlignment.MiddleRight;
        // filePath
        filePath.AccessibleName = "Database location";
        filePath.BackColor = Color.FromArgb(244, 245, 247);
        filePath.BorderStyle = BorderStyle.None;
        filePath.Dock = DockStyle.Fill;
        filePath.ForeColor = Color.FromArgb(95, 107, 122);
        filePath.Margin = new Padding(0);
        filePath.Name = "filePath";
        filePath.ReadOnly = true;
        filePath.TabIndex = 2;
        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(1136, 680);
        Controls.Add(content);
        Controls.Add(sidebar);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        MinimumSize = new Size(900, 480);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Automatic DTR";
        sidebar.ResumeLayout(false);
        content.ResumeLayout(false);
        content.PerformLayout();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        gridBorder.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        status.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
