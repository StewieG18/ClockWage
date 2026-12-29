namespace AutomaticDtr.UI;

partial class StatutoryForm
{
    private System.ComponentModel.IContainer components = null;
    private Label title;
    private Label who;
    private Panel bar;
    private Label viewLabel;
    private ComboBox mode;
    private Label dateLabel;
    private DateTimePicker effective;
    private Label access;
    private Label status;
    private DataGridView breakdown;
    private PropertyGrid values;
    private Label explain;
    private Label message;
    private Button save;
    private Button close;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        title = new Label();
        who = new Label();
        bar = new Panel();
        viewLabel = new Label();
        mode = new ComboBox();
        dateLabel = new Label();
        effective = new DateTimePicker();
        access = new Label();
        status = new Label();
        breakdown = new DataGridView();
        values = new PropertyGrid();
        explain = new Label();
        message = new Label();
        save = new Button();
        close = new Button();
        bar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)breakdown).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(830, 608);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "StatutoryForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(762, 580);
        // title
        title.AutoEllipsis = true;
        title.TextAlign = ContentAlignment.MiddleLeft;
        title.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        title.Text = "Statutory deductions";
        title.Location = new Point(16, 8);
        title.Size = new Size(342, 36);
        title.Name = "title";
        title.TabIndex = 0;
        Controls.Add(title);
        // who
        who.AutoEllipsis = true;
        who.TextAlign = ContentAlignment.MiddleRight;
        who.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        who.UseMnemonic = false;
        who.Location = new Point(364, 8);
        who.Size = new Size(450, 36);
        who.Name = "who";
        who.TabIndex = 1;
        Controls.Add(who);
        // bar
        bar.BackColor = Color.White;
        bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        bar.Location = new Point(16, 52);
        bar.Size = new Size(798, 54);
        bar.Name = "bar";
        bar.TabIndex = 2;
        Controls.Add(bar);
        // viewLabel
        viewLabel.AutoEllipsis = true;
        viewLabel.TextAlign = ContentAlignment.MiddleLeft;
        viewLabel.Text = "&View";
        viewLabel.Location = new Point(12, 12);
        viewLabel.Size = new Size(44, 28);
        viewLabel.Name = "viewLabel";
        viewLabel.TabIndex = 3;
        bar.Controls.Add(viewLabel);
        // mode
        mode.DropDownStyle = ComboBoxStyle.DropDownList;
        mode.AccessibleName = "View";
        mode.Location = new Point(58, 15);
        mode.Size = new Size(216, 23);
        mode.Name = "mode";
        mode.TabIndex = 4;
        bar.Controls.Add(mode);
        // dateLabel
        dateLabel.AutoEllipsis = true;
        dateLabel.TextAlign = ContentAlignment.MiddleLeft;
        dateLabel.Text = "&Effective month";
        dateLabel.Location = new Point(298, 12);
        dateLabel.Size = new Size(100, 28);
        dateLabel.Name = "dateLabel";
        dateLabel.TabIndex = 5;
        bar.Controls.Add(dateLabel);
        // effective
        effective.Format = DateTimePickerFormat.Custom;
        effective.CustomFormat = "MMMM yyyy";
        effective.ShowUpDown = true;
        effective.AccessibleName = "Effective month";
        effective.Location = new Point(404, 15);
        effective.Size = new Size(160, 23);
        effective.Name = "effective";
        effective.TabIndex = 6;
        bar.Controls.Add(effective);
        // access
        access.AutoEllipsis = true;
        access.TextAlign = ContentAlignment.MiddleRight;
        access.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        access.ForeColor = Color.FromArgb(95, 107, 122);
        access.Location = new Point(578, 12);
        access.Size = new Size(206, 28);
        access.Name = "access";
        access.TabIndex = 7;
        bar.Controls.Add(access);
        // status
        status.AutoEllipsis = true;
        status.TextAlign = ContentAlignment.MiddleLeft;
        status.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        status.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        status.UseMnemonic = false;
        status.Location = new Point(16, 112);
        status.Size = new Size(798, 40);
        status.Name = "status";
        status.TabIndex = 8;
        Controls.Add(status);
        // breakdown
        breakdown.AllowUserToAddRows = false;
        breakdown.AllowUserToDeleteRows = false;
        breakdown.AllowUserToResizeRows = false;
        breakdown.ReadOnly = true;
        breakdown.RowHeadersVisible = false;
        breakdown.MultiSelect = false;
        breakdown.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        breakdown.BackgroundColor = Color.White;
        breakdown.BorderStyle = BorderStyle.None;
        breakdown.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        breakdown.GridColor = Color.FromArgb(208, 213, 221);
        breakdown.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        breakdown.AccessibleName = "Deduction calculation in PHP";
        breakdown.Location = new Point(16, 156);
        breakdown.Size = new Size(798, 314);
        breakdown.Name = "breakdown";
        breakdown.TabIndex = 9;
        Controls.Add(breakdown);
        // values
        values.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        values.ToolbarVisible = false;
        values.PropertySort = PropertySort.Categorized;
        values.AccessibleName = "Deduction settings";
        values.Location = new Point(16, 156);
        values.Size = new Size(798, 314);
        values.Name = "values";
        values.TabIndex = 10;
        Controls.Add(values);
        // explain
        explain.AutoEllipsis = true;
        explain.TextAlign = ContentAlignment.MiddleLeft;
        explain.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        explain.ForeColor = Color.FromArgb(95, 107, 122);
        explain.UseMnemonic = false;
        explain.Location = new Point(16, 480);
        explain.Size = new Size(798, 56);
        explain.Name = "explain";
        explain.TabIndex = 11;
        Controls.Add(explain);
        // message
        message.AutoEllipsis = true;
        message.TextAlign = ContentAlignment.MiddleLeft;
        message.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        message.ForeColor = Color.FromArgb(179, 38, 30);
        message.UseMnemonic = false;
        message.Location = new Point(16, 544);
        message.Size = new Size(496, 54);
        message.Name = "message";
        message.TabIndex = 12;
        Controls.Add(message);
        // save
        save.FlatStyle = FlatStyle.Flat;
        save.UseVisualStyleBackColor = false;
        save.BackColor = Color.FromArgb(47, 102, 144);
        save.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        save.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        save.ForeColor = Color.White;
        save.FlatAppearance.BorderSize = 0;
        save.Text = "&Save settings";
        save.Location = new Point(526, 552);
        save.Size = new Size(158, 36);
        save.Name = "save";
        save.TabIndex = 13;
        Controls.Add(save);
        // close
        close.FlatStyle = FlatStyle.Flat;
        close.UseVisualStyleBackColor = false;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        close.DialogResult = DialogResult.Cancel;
        close.Text = "Close";
        close.Location = new Point(694, 552);
        close.Size = new Size(120, 36);
        close.Name = "close";
        close.TabIndex = 14;
        Controls.Add(close);
        CancelButton = close;
        bar.ResumeLayout(false);
        bar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)breakdown).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion
}
