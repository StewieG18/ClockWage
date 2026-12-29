namespace AutomaticDtr.UI;

partial class CutoffForm
{
    private System.ComponentModel.IContainer components = null;
    private Label header;
    private Panel fields;
    private Label first;
    private DateTimePicker start;
    private Label last;
    private DateTimePicker end;
    private CheckBox active;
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
        header = new Label();
        fields = new Panel();
        first = new Label();
        start = new DateTimePicker();
        last = new Label();
        end = new DateTimePicker();
        active = new CheckBox();
        error = new Label();
        save = new Button();
        close = new Button();
        fields.SuspendLayout();

        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(500, 290);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "CutoffForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(510, 325);
        // header
        header.AutoEllipsis = true;
        header.TextAlign = ContentAlignment.MiddleLeft;
        header.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        header.Text = "New payroll cutoff";
        header.Location = new Point(16, 8);
        header.Size = new Size(455, 38);
        header.Name = "header";
        header.TabIndex = 0;
        Controls.Add(header);
        // fields
        fields.BackColor = Color.White;
        fields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fields.Location = new Point(16, 52);
        fields.Size = new Size(468, 118);
        fields.Name = "fields";
        fields.TabIndex = 1;
        Controls.Add(fields);
        // first
        first.AutoEllipsis = true;
        first.TextAlign = ContentAlignment.MiddleLeft;
        first.Text = "&From";
        first.Location = new Point(16, 8);
        first.Size = new Size(180, 24);
        first.Name = "first";
        first.TabIndex = 2;
        fields.Controls.Add(first);
        // start
        start.Format = DateTimePickerFormat.Custom;
        start.CustomFormat = "dd MMM yyyy";
        start.Location = new Point(16, 36);
        start.Size = new Size(196, 23);
        start.Name = "start";
        start.TabIndex = 3;
        fields.Controls.Add(start);
        // last
        last.AutoEllipsis = true;
        last.TextAlign = ContentAlignment.MiddleLeft;
        last.Text = "&Through";
        last.Location = new Point(234, 8);
        last.Size = new Size(194, 24);
        last.Name = "last";
        last.TabIndex = 4;
        fields.Controls.Add(last);
        // end
        end.Format = DateTimePickerFormat.Custom;
        end.CustomFormat = "dd MMM yyyy";
        end.Location = new Point(234, 36);
        end.Size = new Size(196, 23);
        end.Name = "end";
        end.TabIndex = 5;
        fields.Controls.Add(end);
        // active
        active.Text = "Include active employees with an assignment by the end date";
        active.Location = new Point(16, 74);
        active.Size = new Size(432, 28);
        active.Name = "active";
        active.TabIndex = 6;
        fields.Controls.Add(active);
        // error
        error.AutoEllipsis = true;
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.UseMnemonic = false;
        error.Location = new Point(16, 172);
        error.Size = new Size(468, 56);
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
        save.Text = "&Create draft";
        save.Location = new Point(220, 240);
        save.Size = new Size(146, 34);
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
        close.Text = "Cancel";
        close.Location = new Point(374, 240);
        close.Size = new Size(110, 34);
        close.Name = "close";
        close.TabIndex = 9;
        Controls.Add(close);
        CancelButton = close;
        fields.ResumeLayout(false);
        fields.PerformLayout();

        ResumeLayout(false);
        PerformLayout();
    }
    #endregion
}
