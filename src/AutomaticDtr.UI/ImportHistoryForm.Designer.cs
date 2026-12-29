namespace AutomaticDtr.UI;

partial class ImportHistoryForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private TextBox search;
    private DataGridView batches;
    private Label detail;
    private ComboBox filter;
    private DataGridView rows;
    private Label info;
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
        search = new TextBox();
        batches = new DataGridView();
        detail = new Label();
        filter = new ComboBox();
        rows = new DataGridView();
        info = new Label();
        close = new Button();
        ((System.ComponentModel.ISupportInitialize)batches).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rows).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(996, 600);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "ImportHistoryForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(930, 534);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(360, 36);
        heading.TabIndex = 0;
        heading.Text = "Import history";
        Controls.Add(heading);
        // search
        search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        search.Location = new Point(656, 14);
        search.Name = "search";
        search.Size = new Size(324, 23);
        search.TabIndex = 1;
        search.AccessibleName = "Search import history";
        search.PlaceholderText = "Search file, user or batch number";
        Controls.Add(search);
        // batches
        batches.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        batches.AllowUserToAddRows = false;
        batches.AllowUserToDeleteRows = false;
        batches.AllowUserToResizeRows = false;
        batches.AutoGenerateColumns = false;
        batches.BackgroundColor = Color.White;
        batches.BorderStyle = BorderStyle.None;
        batches.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        batches.ColumnHeadersHeight = 30;
        batches.GridColor = Color.FromArgb(208, 213, 221);
        batches.MultiSelect = false;
        batches.ReadOnly = true;
        batches.RowHeadersVisible = false;
        batches.RowTemplate.Height = 26;
        batches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        batches.Location = new Point(16, 56);
        batches.Name = "batches";
        batches.Size = new Size(964, 216);
        batches.TabIndex = 2;
        batches.AccessibleName = "Import batches";
        Controls.Add(batches);
        // detail
        detail.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        detail.TextAlign = ContentAlignment.MiddleLeft;
        detail.AutoEllipsis = true;
        detail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        detail.Location = new Point(16, 280);
        detail.Name = "detail";
        detail.Size = new Size(720, 28);
        detail.TabIndex = 3;
        detail.UseMnemonic = false;
        Controls.Add(detail);
        // filter
        filter.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        filter.DropDownStyle = ComboBoxStyle.DropDownList;
        filter.Location = new Point(748, 282);
        filter.Name = "filter";
        filter.Size = new Size(232, 23);
        filter.TabIndex = 4;
        filter.AccessibleName = "Batch detail";
        Controls.Add(filter);
        // rows
        rows.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        rows.AllowUserToAddRows = false;
        rows.AllowUserToDeleteRows = false;
        rows.AllowUserToResizeRows = false;
        rows.AutoGenerateColumns = false;
        rows.BackgroundColor = Color.White;
        rows.BorderStyle = BorderStyle.None;
        rows.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        rows.ColumnHeadersHeight = 30;
        rows.GridColor = Color.FromArgb(208, 213, 221);
        rows.MultiSelect = false;
        rows.ReadOnly = true;
        rows.RowHeadersVisible = false;
        rows.RowTemplate.Height = 26;
        rows.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        rows.Location = new Point(16, 316);
        rows.Name = "rows";
        rows.Size = new Size(964, 212);
        rows.TabIndex = 5;
        rows.AccessibleName = "Batch rows";
        Controls.Add(rows);
        // info
        info.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        info.TextAlign = ContentAlignment.MiddleLeft;
        info.AutoEllipsis = true;
        info.ForeColor = Color.FromArgb(95, 107, 122);
        info.Location = new Point(16, 542);
        info.Name = "info";
        info.Size = new Size(788, 38);
        info.TabIndex = 6;
        Controls.Add(info);
        // close
        close.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        close.FlatStyle = FlatStyle.Flat;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.UseVisualStyleBackColor = false;
        close.Location = new Point(868, 552);
        close.Name = "close";
        close.Size = new Size(112, 32);
        close.TabIndex = 7;
        close.Text = "Close";
        close.DialogResult = DialogResult.Cancel;
        Controls.Add(close);
        CancelButton = close;
        ((System.ComponentModel.ISupportInitialize)rows).EndInit();
        ((System.ComponentModel.ISupportInitialize)batches).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
