namespace AutomaticDtr.UI;

partial class EmployeeForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Panel profilePanel;
    private Label employeeLabel;
    private TextBox employeeNo;
    private Label bioLabel;
    private TextBox biometric;
    private CheckBox active;
    private Label nameLabel;
    private TextBox fullName;
    private Label assignmentLabel;
    private Panel assignmentPanel;
    private Label deptLabel;
    private ComboBox department;
    private Label positionLabel;
    private TextBox position;
    private Label shiftLabel;
    private ComboBox shift;
    private Button addShift;
    private Label restLabel;
    private ComboBox rest;
    private Label fromLabel;
    private DateTimePicker effective;
    private Panel ratePanel;
    private CheckBox setRate;
    private Label dateHint;
    private Label typeLabel;
    private ComboBox rateType;
    private Label amountLabel;
    private TextBox amount;
    private Label rateNote;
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
        profilePanel = new Panel();
        employeeLabel = new Label();
        employeeNo = new TextBox();
        bioLabel = new Label();
        biometric = new TextBox();
        active = new CheckBox();
        nameLabel = new Label();
        fullName = new TextBox();
        assignmentLabel = new Label();
        assignmentPanel = new Panel();
        deptLabel = new Label();
        department = new ComboBox();
        positionLabel = new Label();
        position = new TextBox();
        shiftLabel = new Label();
        shift = new ComboBox();
        addShift = new Button();
        restLabel = new Label();
        rest = new ComboBox();
        fromLabel = new Label();
        effective = new DateTimePicker();
        ratePanel = new Panel();
        setRate = new CheckBox();
        dateHint = new Label();
        typeLabel = new Label();
        rateType = new ComboBox();
        amountLabel = new Label();
        amount = new TextBox();
        rateNote = new Label();
        error = new Label();
        save = new Button();
        cancel = new Button();
        profilePanel.SuspendLayout();
        assignmentPanel.SuspendLayout();
        ratePanel.SuspendLayout();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(680, 530);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "EmployeeForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(696, 569);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(580, 36);
        heading.TabIndex = 0;
        heading.Text = "New employee";
        Controls.Add(heading);
        // profilePanel
        profilePanel.BackColor = Color.White;
        profilePanel.Location = new Point(16, 48);
        profilePanel.Name = "profilePanel";
        profilePanel.Size = new Size(648, 112);
        profilePanel.TabIndex = 1;
        // employeeLabel
        employeeLabel.TextAlign = ContentAlignment.MiddleLeft;
        employeeLabel.AutoEllipsis = true;
        employeeLabel.Location = new Point(16, 10);
        employeeLabel.Name = "employeeLabel";
        employeeLabel.Size = new Size(120, 21);
        employeeLabel.TabIndex = 2;
        employeeLabel.Text = "&Employee ID";
        profilePanel.Controls.Add(employeeLabel);
        // employeeNo
        employeeNo.Location = new Point(16, 34);
        employeeNo.Name = "employeeNo";
        employeeNo.Size = new Size(176, 23);
        employeeNo.TabIndex = 3;
        profilePanel.Controls.Add(employeeNo);
        // bioLabel
        bioLabel.TextAlign = ContentAlignment.MiddleLeft;
        bioLabel.AutoEllipsis = true;
        bioLabel.Location = new Point(208, 10);
        bioLabel.Name = "bioLabel";
        bioLabel.Size = new Size(180, 21);
        bioLabel.TabIndex = 4;
        bioLabel.Text = "&Biometric user ID";
        profilePanel.Controls.Add(bioLabel);
        // biometric
        biometric.Location = new Point(208, 34);
        biometric.Name = "biometric";
        biometric.Size = new Size(224, 23);
        biometric.TabIndex = 5;
        profilePanel.Controls.Add(biometric);
        // active
        active.Location = new Point(456, 33);
        active.Name = "active";
        active.Size = new Size(160, 24);
        active.TabIndex = 6;
        active.Text = "&Active employee";
        active.Checked = true;
        profilePanel.Controls.Add(active);
        // nameLabel
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        nameLabel.AutoEllipsis = true;
        nameLabel.Location = new Point(16, 70);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(84, 24);
        nameLabel.TabIndex = 7;
        nameLabel.Text = "Full &name";
        profilePanel.Controls.Add(nameLabel);
        // fullName
        fullName.Location = new Point(104, 71);
        fullName.Name = "fullName";
        fullName.Size = new Size(528, 23);
        fullName.TabIndex = 8;
        profilePanel.Controls.Add(fullName);
        Controls.Add(profilePanel);
        // assignmentLabel
        assignmentLabel.TextAlign = ContentAlignment.MiddleLeft;
        assignmentLabel.AutoEllipsis = true;
        assignmentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        assignmentLabel.Location = new Point(16, 168);
        assignmentLabel.Name = "assignmentLabel";
        assignmentLabel.Size = new Size(648, 24);
        assignmentLabel.TabIndex = 9;
        assignmentLabel.Text = "Assignment";
        Controls.Add(assignmentLabel);
        // assignmentPanel
        assignmentPanel.BackColor = Color.White;
        assignmentPanel.Location = new Point(16, 200);
        assignmentPanel.Name = "assignmentPanel";
        assignmentPanel.Size = new Size(648, 156);
        assignmentPanel.TabIndex = 10;
        // deptLabel
        deptLabel.TextAlign = ContentAlignment.MiddleLeft;
        deptLabel.AutoEllipsis = true;
        deptLabel.Location = new Point(16, 8);
        deptLabel.Name = "deptLabel";
        deptLabel.Size = new Size(296, 22);
        deptLabel.TabIndex = 11;
        deptLabel.Text = "&Department  (select or type a new name)";
        assignmentPanel.Controls.Add(deptLabel);
        // department
        department.Location = new Point(16, 32);
        department.Name = "department";
        department.Size = new Size(296, 23);
        department.TabIndex = 12;
        assignmentPanel.Controls.Add(department);
        // positionLabel
        positionLabel.TextAlign = ContentAlignment.MiddleLeft;
        positionLabel.AutoEllipsis = true;
        positionLabel.Location = new Point(328, 8);
        positionLabel.Name = "positionLabel";
        positionLabel.Size = new Size(180, 22);
        positionLabel.TabIndex = 13;
        positionLabel.Text = "&Position";
        assignmentPanel.Controls.Add(positionLabel);
        // position
        position.Location = new Point(328, 32);
        position.Name = "position";
        position.Size = new Size(304, 23);
        position.TabIndex = 14;
        assignmentPanel.Controls.Add(position);
        // shiftLabel
        shiftLabel.TextAlign = ContentAlignment.MiddleLeft;
        shiftLabel.AutoEllipsis = true;
        shiftLabel.Location = new Point(16, 68);
        shiftLabel.Name = "shiftLabel";
        shiftLabel.Size = new Size(64, 24);
        shiftLabel.TabIndex = 15;
        shiftLabel.Text = "&Shift";
        assignmentPanel.Controls.Add(shiftLabel);
        // shift
        shift.DropDownStyle = ComboBoxStyle.DropDownList;
        shift.Location = new Point(88, 69);
        shift.Name = "shift";
        shift.Size = new Size(416, 23);
        shift.TabIndex = 16;
        assignmentPanel.Controls.Add(shift);
        // addShift
        addShift.FlatStyle = FlatStyle.Flat;
        addShift.BackColor = Color.White;
        addShift.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        addShift.UseVisualStyleBackColor = false;
        addShift.Location = new Point(512, 66);
        addShift.Name = "addShift";
        addShift.Size = new Size(120, 30);
        addShift.TabIndex = 17;
        addShift.Text = "Ne&w shift";
        assignmentPanel.Controls.Add(addShift);
        // restLabel
        restLabel.TextAlign = ContentAlignment.MiddleLeft;
        restLabel.AutoEllipsis = true;
        restLabel.Location = new Point(16, 112);
        restLabel.Name = "restLabel";
        restLabel.Size = new Size(72, 24);
        restLabel.TabIndex = 18;
        restLabel.Text = "&Rest day";
        assignmentPanel.Controls.Add(restLabel);
        // rest
        rest.DropDownStyle = ComboBoxStyle.DropDownList;
        rest.Location = new Point(88, 113);
        rest.Name = "rest";
        rest.Size = new Size(172, 23);
        rest.TabIndex = 19;
        assignmentPanel.Controls.Add(rest);
        // fromLabel
        fromLabel.TextAlign = ContentAlignment.MiddleLeft;
        fromLabel.AutoEllipsis = true;
        fromLabel.Location = new Point(328, 112);
        fromLabel.Name = "fromLabel";
        fromLabel.Size = new Size(126, 24);
        fromLabel.TabIndex = 20;
        fromLabel.Text = "E&ffective from";
        assignmentPanel.Controls.Add(fromLabel);
        // effective
        effective.Format = DateTimePickerFormat.Custom;
        effective.CustomFormat = "dd MMM yyyy";
        effective.Location = new Point(456, 113);
        effective.Name = "effective";
        effective.Size = new Size(176, 23);
        effective.TabIndex = 21;
        assignmentPanel.Controls.Add(effective);
        Controls.Add(assignmentPanel);
        // ratePanel
        ratePanel.BackColor = Color.White;
        ratePanel.Location = new Point(16, 368);
        ratePanel.Name = "ratePanel";
        ratePanel.Size = new Size(648, 68);
        ratePanel.TabIndex = 22;
        // setRate
        setRate.Location = new Point(16, 8);
        setRate.Name = "setRate";
        setRate.Size = new Size(196, 24);
        setRate.TabIndex = 23;
        setRate.Text = "Set &initial wage";
        ratePanel.Controls.Add(setRate);
        // dateHint
        dateHint.TextAlign = ContentAlignment.MiddleLeft;
        dateHint.AutoEllipsis = true;
        dateHint.ForeColor = Color.FromArgb(95, 107, 122);
        dateHint.Location = new Point(16, 32);
        dateHint.Name = "dateHint";
        dateHint.Size = new Size(200, 22);
        dateHint.TabIndex = 24;
        dateHint.Text = "Uses the assignment date";
        ratePanel.Controls.Add(dateHint);
        // typeLabel
        typeLabel.TextAlign = ContentAlignment.MiddleLeft;
        typeLabel.AutoEllipsis = true;
        typeLabel.Location = new Point(232, 6);
        typeLabel.Name = "typeLabel";
        typeLabel.Size = new Size(146, 22);
        typeLabel.TabIndex = 25;
        typeLabel.Text = "Rate &type";
        ratePanel.Controls.Add(typeLabel);
        // rateType
        rateType.DropDownStyle = ComboBoxStyle.DropDownList;
        rateType.Location = new Point(232, 30);
        rateType.Name = "rateType";
        rateType.Size = new Size(156, 23);
        rateType.TabIndex = 26;
        ratePanel.Controls.Add(rateType);
        // amountLabel
        amountLabel.TextAlign = ContentAlignment.MiddleLeft;
        amountLabel.AutoEllipsis = true;
        amountLabel.Location = new Point(408, 6);
        amountLabel.Name = "amountLabel";
        amountLabel.Size = new Size(220, 22);
        amountLabel.TabIndex = 27;
        amountLabel.Text = "A&mount (PHP)";
        ratePanel.Controls.Add(amountLabel);
        // amount
        amount.Location = new Point(408, 30);
        amount.Name = "amount";
        amount.Size = new Size(224, 23);
        amount.TabIndex = 28;
        amount.PlaceholderText = "0.00";
        ratePanel.Controls.Add(amount);
        Controls.Add(ratePanel);
        // rateNote
        rateNote.TextAlign = ContentAlignment.MiddleLeft;
        rateNote.AutoEllipsis = true;
        rateNote.ForeColor = Color.FromArgb(95, 107, 122);
        rateNote.Location = new Point(16, 376);
        rateNote.Name = "rateNote";
        rateNote.Size = new Size(648, 48);
        rateNote.TabIndex = 29;
        Controls.Add(rateNote);
        // error
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.AutoEllipsis = true;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.Location = new Point(16, 440);
        error.Name = "error";
        error.Size = new Size(648, 32);
        error.TabIndex = 30;
        Controls.Add(error);
        // save
        save.FlatStyle = FlatStyle.Flat;
        save.BackColor = Color.FromArgb(47, 102, 144);
        save.UseVisualStyleBackColor = false;
        save.ForeColor = Color.White;
        save.FlatAppearance.BorderSize = 0;
        save.Location = new Point(432, 480);
        save.Name = "save";
        save.Size = new Size(128, 32);
        save.TabIndex = 31;
        save.Text = "&Save employee";
        Controls.Add(save);
        // cancel
        cancel.FlatStyle = FlatStyle.Flat;
        cancel.BackColor = Color.White;
        cancel.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        cancel.UseVisualStyleBackColor = false;
        cancel.Location = new Point(568, 480);
        cancel.Name = "cancel";
        cancel.Size = new Size(96, 32);
        cancel.TabIndex = 32;
        cancel.Text = "Cancel";
        cancel.DialogResult = DialogResult.Cancel;
        Controls.Add(cancel);
        AcceptButton = save;
        CancelButton = cancel;
        ratePanel.ResumeLayout(false);
        ratePanel.PerformLayout();
        assignmentPanel.ResumeLayout(false);
        assignmentPanel.PerformLayout();
        profilePanel.ResumeLayout(false);
        profilePanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
