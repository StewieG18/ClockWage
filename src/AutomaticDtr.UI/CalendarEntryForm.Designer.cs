namespace AutomaticDtr.UI;

partial class CalendarEntryForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Panel fields;
    private Label dateLabel;
    private Label kindLabel;
    private ComboBox kind;
    private Label kindInfo;
    private Label nameLabel;
    private TextBox description;
    private Label appliesLabel;
    private RadioButton company;
    private RadioButton specific;
    private CheckedListBox departments;
    private Label note;
    private Label error;
    private Button save;
    private Button cancel;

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
        fields = new Panel();
        dateLabel = new Label();
        kindLabel = new Label();
        kind = new ComboBox();
        kindInfo = new Label();
        nameLabel = new Label();
        description = new TextBox();
        appliesLabel = new Label();
        company = new RadioButton();
        specific = new RadioButton();
        departments = new CheckedListBox();
        note = new Label();
        error = new Label();
        save = new Button();
        cancel = new Button();
        fields.SuspendLayout();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(560, 530);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "CalendarEntryForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(576, 569);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(528, 36);
        heading.TabIndex = 0;
        heading.Text = "Set calendar day";
        Controls.Add(heading);
        // fields
        fields.BackColor = Color.White;
        fields.Location = new Point(16, 48);
        fields.Name = "fields";
        fields.Size = new Size(528, 412);
        fields.TabIndex = 1;
        // dateLabel
        dateLabel.TextAlign = ContentAlignment.MiddleLeft;
        dateLabel.AutoEllipsis = true;
        dateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dateLabel.Location = new Point(16, 12);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(496, 24);
        dateLabel.TabIndex = 2;
        fields.Controls.Add(dateLabel);
        // kindLabel
        kindLabel.TextAlign = ContentAlignment.MiddleLeft;
        kindLabel.AutoEllipsis = true;
        kindLabel.Location = new Point(16, 48);
        kindLabel.Name = "kindLabel";
        kindLabel.Size = new Size(96, 24);
        kindLabel.TabIndex = 3;
        kindLabel.Text = "Day &type";
        fields.Controls.Add(kindLabel);
        // kind
        kind.DropDownStyle = ComboBoxStyle.DropDownList;
        kind.Location = new Point(120, 48);
        kind.Name = "kind";
        kind.Size = new Size(376, 23);
        kind.TabIndex = 4;
        kind.AccessibleName = "Day type";
        fields.Controls.Add(kind);
        // kindInfo
        kindInfo.TextAlign = ContentAlignment.MiddleLeft;
        kindInfo.AutoEllipsis = true;
        kindInfo.Location = new Point(120, 76);
        kindInfo.Name = "kindInfo";
        kindInfo.Size = new Size(376, 26);
        kindInfo.TabIndex = 5;
        kindInfo.Padding = new Padding(8, 0, 0, 0);
        fields.Controls.Add(kindInfo);
        // nameLabel
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        nameLabel.AutoEllipsis = true;
        nameLabel.Location = new Point(16, 112);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(496, 22);
        nameLabel.TabIndex = 6;
        nameLabel.Text = "Holiday &name or note (optional)";
        fields.Controls.Add(nameLabel);
        // description
        description.Location = new Point(16, 136);
        description.Name = "description";
        description.Size = new Size(496, 23);
        description.TabIndex = 7;
        description.MaxLength = 200;
        description.AccessibleName = "Holiday name or note";
        fields.Controls.Add(description);
        // appliesLabel
        appliesLabel.TextAlign = ContentAlignment.MiddleLeft;
        appliesLabel.AutoEllipsis = true;
        appliesLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        appliesLabel.Location = new Point(16, 172);
        appliesLabel.Name = "appliesLabel";
        appliesLabel.Size = new Size(96, 24);
        appliesLabel.TabIndex = 8;
        appliesLabel.Text = "Apply to";
        fields.Controls.Add(appliesLabel);
        // company
        company.Location = new Point(120, 172);
        company.Name = "company";
        company.Size = new Size(168, 24);
        company.TabIndex = 9;
        company.Text = "&All departments";
        fields.Controls.Add(company);
        // specific
        specific.Location = new Point(296, 172);
        specific.Name = "specific";
        specific.Size = new Size(216, 24);
        specific.TabIndex = 10;
        specific.Text = "Selected &departments";
        fields.Controls.Add(specific);
        // departments
        departments.Location = new Point(16, 208);
        departments.Name = "departments";
        departments.Size = new Size(496, 134);
        departments.TabIndex = 11;
        departments.CheckOnClick = true;
        departments.IntegralHeight = false;
        departments.HorizontalScrollbar = true;
        departments.AccessibleName = "Departments to update";
        fields.Controls.Add(departments);
        // note
        note.TextAlign = ContentAlignment.MiddleLeft;
        note.AutoEllipsis = true;
        note.ForeColor = Color.FromArgb(95, 107, 122);
        note.Location = new Point(16, 348);
        note.Name = "note";
        note.Size = new Size(496, 56);
        note.TabIndex = 12;
        note.UseMnemonic = false;
        fields.Controls.Add(note);
        Controls.Add(fields);
        // error
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.AutoEllipsis = true;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.Location = new Point(16, 464);
        error.Name = "error";
        error.Size = new Size(272, 60);
        error.TabIndex = 13;
        error.UseMnemonic = false;
        Controls.Add(error);
        // save
        save.FlatStyle = FlatStyle.Flat;
        save.BackColor = Color.FromArgb(47, 102, 144);
        save.UseVisualStyleBackColor = false;
        save.ForeColor = Color.White;
        save.FlatAppearance.BorderSize = 0;
        save.Location = new Point(304, 478);
        save.Name = "save";
        save.Size = new Size(128, 32);
        save.TabIndex = 14;
        save.Text = "&Save";
        Controls.Add(save);
        // cancel
        cancel.FlatStyle = FlatStyle.Flat;
        cancel.BackColor = Color.White;
        cancel.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        cancel.UseVisualStyleBackColor = false;
        cancel.Location = new Point(440, 478);
        cancel.Name = "cancel";
        cancel.Size = new Size(104, 32);
        cancel.TabIndex = 15;
        cancel.Text = "Cancel";
        cancel.DialogResult = DialogResult.Cancel;
        Controls.Add(cancel);
        AcceptButton = save;
        CancelButton = cancel;
        fields.ResumeLayout(false);
        fields.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
