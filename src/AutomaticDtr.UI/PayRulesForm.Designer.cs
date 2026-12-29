namespace AutomaticDtr.UI;

partial class PayRulesForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Label baseLabel;
    private ComboBox versions;
    private Label dateLabel;
    private DateTimePicker effective;
    private Label tip;
    private PropertyGrid values;
    private Label error;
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
        heading = new Label();
        baseLabel = new Label();
        versions = new ComboBox();
        dateLabel = new Label();
        effective = new DateTimePicker();
        tip = new Label();
        values = new PropertyGrid();
        error = new Label();
        save = new Button();
        close = new Button();


        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(786, 694);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "PayRulesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(736, 590);
        // heading
        heading.AutoEllipsis = true;
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Text = "Settings   /   Pay rules";
        heading.Location = new Point(16, 8);
        heading.Size = new Size(450, 34);
        heading.Name = "heading";
        heading.TabIndex = 0;
        Controls.Add(heading);
        // baseLabel
        baseLabel.AutoEllipsis = true;
        baseLabel.TextAlign = ContentAlignment.MiddleLeft;
        baseLabel.Text = "&Copy from";
        baseLabel.Location = new Point(16, 52);
        baseLabel.Size = new Size(90, 24);
        baseLabel.Name = "baseLabel";
        baseLabel.TabIndex = 1;
        Controls.Add(baseLabel);
        // versions
        versions.DropDownStyle = ComboBoxStyle.DropDownList;
        versions.Location = new Point(112, 52);
        versions.Size = new Size(290, 23);
        versions.Name = "versions";
        versions.TabIndex = 2;
        Controls.Add(versions);
        // dateLabel
        dateLabel.AutoEllipsis = true;
        dateLabel.TextAlign = ContentAlignment.MiddleLeft;
        dateLabel.Text = "&Effective from";
        dateLabel.Location = new Point(428, 52);
        dateLabel.Size = new Size(112, 24);
        dateLabel.Name = "dateLabel";
        dateLabel.TabIndex = 3;
        Controls.Add(dateLabel);
        // effective
        effective.Format = DateTimePickerFormat.Custom;
        effective.CustomFormat = "dd MMM yyyy";
        effective.Location = new Point(550, 52);
        effective.Size = new Size(160, 23);
        effective.Name = "effective";
        effective.TabIndex = 4;
        Controls.Add(effective);
        // tip
        tip.AutoEllipsis = true;
        tip.TextAlign = ContentAlignment.MiddleLeft;
        tip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tip.ForeColor = Color.FromArgb(95, 107, 122);
        tip.Text = "Enter percentages as 130 for 130%. Leave the monthly divisor blank until set by the company. Set both half-day fields together, or clear both to prorate by time.";
        tip.Location = new Point(16, 82);
        tip.Size = new Size(754, 42);
        tip.Name = "tip";
        tip.TabIndex = 5;
        Controls.Add(tip);
        // values
        values.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        values.ToolbarVisible = false;
        values.HelpVisible = false;
        values.PropertySort = PropertySort.Categorized;
        values.AccessibleName = "Pay rules";
        values.Location = new Point(16, 130);
        values.Size = new Size(754, 454);
        values.Name = "values";
        values.TabIndex = 6;
        Controls.Add(values);
        // error
        error.AutoEllipsis = true;
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.UseMnemonic = false;
        error.Location = new Point(16, 588);
        error.Size = new Size(754, 50);
        error.Name = "error";
        error.TabIndex = 7;
        Controls.Add(error);
        // save
        save.FlatStyle = FlatStyle.Flat;
        save.UseVisualStyleBackColor = false;
        save.BackColor = Color.FromArgb(47, 102, 144);
        save.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        save.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        save.ForeColor = Color.White;
        save.FlatAppearance.BorderSize = 0;
        save.Text = "&Save new version";
        save.Location = new Point(486, 646);
        save.Size = new Size(166, 34);
        save.Name = "save";
        save.TabIndex = 8;
        Controls.Add(save);
        // close
        close.FlatStyle = FlatStyle.Flat;
        close.UseVisualStyleBackColor = false;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        close.DialogResult = DialogResult.Cancel;
        close.Text = "Close";
        close.Location = new Point(660, 646);
        close.Size = new Size(110, 34);
        close.Name = "close";
        close.TabIndex = 9;
        Controls.Add(close);
        CancelButton = close;


        ResumeLayout(false);
        PerformLayout();
    }
    #endregion
}
