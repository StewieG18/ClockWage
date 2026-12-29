namespace AutomaticDtr.UI;

partial class ShiftsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Label hint;
    private DataGridView shifts;
    private Label newLabel;
    private Panel entry;
    private Label nameLabel;
    private TextBox shiftName;
    private Label startLabel;
    private DateTimePicker start;
    private Label endLabel;
    private DateTimePicker end;
    private Label graceLabel;
    private NumericUpDown grace;
    private Label breakLabel;
    private DateTimePicker breakStart;
    private Label breakEndLabel;
    private DateTimePicker breakEnd;
    private CheckBox paid;
    private Button addBreak;
    private Button removeBreak;
    private DataGridView breaks;
    private Label overnight;
    private Label error;
    private Button create;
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
        hint = new Label();
        shifts = new DataGridView();
        newLabel = new Label();
        entry = new Panel();
        nameLabel = new Label();
        shiftName = new TextBox();
        startLabel = new Label();
        start = new DateTimePicker();
        endLabel = new Label();
        end = new DateTimePicker();
        graceLabel = new Label();
        grace = new NumericUpDown();
        breakLabel = new Label();
        breakStart = new DateTimePicker();
        breakEndLabel = new Label();
        breakEnd = new DateTimePicker();
        paid = new CheckBox();
        addBreak = new Button();
        removeBreak = new Button();
        breaks = new DataGridView();
        overnight = new Label();
        error = new Label();
        create = new Button();
        close = new Button();
        ((System.ComponentModel.ISupportInitialize)shifts).BeginInit();
        entry.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grace).BeginInit();
        ((System.ComponentModel.ISupportInitialize)breaks).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(776, 588);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "ShiftsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(792, 627);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(360, 32);
        heading.TabIndex = 0;
        heading.Text = "Shifts";
        Controls.Add(heading);
        // hint
        hint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        hint.TextAlign = ContentAlignment.MiddleLeft;
        hint.AutoEllipsis = true;
        hint.ForeColor = Color.FromArgb(95, 107, 122);
        hint.Location = new Point(16, 42);
        hint.Name = "hint";
        hint.Size = new Size(744, 24);
        hint.TabIndex = 1;
        hint.Text = "Create a new schedule to keep previously assigned shift times intact.";
        Controls.Add(hint);
        // shifts
        shifts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        shifts.AllowUserToAddRows = false;
        shifts.AllowUserToDeleteRows = false;
        shifts.AllowUserToResizeRows = false;
        shifts.AutoGenerateColumns = false;
        shifts.BackgroundColor = Color.White;
        shifts.BorderStyle = BorderStyle.None;
        shifts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        shifts.ColumnHeadersHeight = 30;
        shifts.GridColor = Color.FromArgb(208, 213, 221);
        shifts.MultiSelect = false;
        shifts.ReadOnly = true;
        shifts.RowHeadersVisible = false;
        shifts.RowTemplate.Height = 26;
        shifts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        shifts.Location = new Point(16, 72);
        shifts.Name = "shifts";
        shifts.Size = new Size(744, 158);
        shifts.TabIndex = 2;
        shifts.AccessibleName = "Saved shifts";
        Controls.Add(shifts);
        // newLabel
        newLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        newLabel.TextAlign = ContentAlignment.MiddleLeft;
        newLabel.AutoEllipsis = true;
        newLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        newLabel.Location = new Point(16, 238);
        newLabel.Name = "newLabel";
        newLabel.Size = new Size(744, 24);
        newLabel.TabIndex = 3;
        newLabel.Text = "New shift";
        Controls.Add(newLabel);
        // entry
        entry.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        entry.BackColor = Color.White;
        entry.Location = new Point(16, 268);
        entry.Name = "entry";
        entry.Size = new Size(744, 220);
        entry.TabIndex = 4;
        // nameLabel
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        nameLabel.AutoEllipsis = true;
        nameLabel.Location = new Point(16, 8);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(200, 20);
        nameLabel.TabIndex = 5;
        nameLabel.Text = "Shift &name";
        entry.Controls.Add(nameLabel);
        // shiftName
        shiftName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        shiftName.Location = new Point(16, 32);
        shiftName.Name = "shiftName";
        shiftName.Size = new Size(296, 23);
        shiftName.TabIndex = 6;
        entry.Controls.Add(shiftName);
        // startLabel
        startLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        startLabel.TextAlign = ContentAlignment.MiddleLeft;
        startLabel.AutoEllipsis = true;
        startLabel.Location = new Point(328, 8);
        startLabel.Name = "startLabel";
        startLabel.Size = new Size(112, 20);
        startLabel.TabIndex = 7;
        startLabel.Text = "&Start";
        entry.Controls.Add(startLabel);
        // start
        start.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        start.Format = DateTimePickerFormat.Custom;
        start.CustomFormat = "HH:mm";
        start.ShowUpDown = true;
        start.Location = new Point(328, 32);
        start.Name = "start";
        start.Size = new Size(112, 23);
        start.TabIndex = 8;
        entry.Controls.Add(start);
        // endLabel
        endLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        endLabel.TextAlign = ContentAlignment.MiddleLeft;
        endLabel.AutoEllipsis = true;
        endLabel.Location = new Point(456, 8);
        endLabel.Name = "endLabel";
        endLabel.Size = new Size(112, 20);
        endLabel.TabIndex = 9;
        endLabel.Text = "&End";
        entry.Controls.Add(endLabel);
        // end
        end.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        end.Format = DateTimePickerFormat.Custom;
        end.CustomFormat = "HH:mm";
        end.ShowUpDown = true;
        end.Location = new Point(456, 32);
        end.Name = "end";
        end.Size = new Size(112, 23);
        end.TabIndex = 10;
        entry.Controls.Add(end);
        // graceLabel
        graceLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        graceLabel.TextAlign = ContentAlignment.MiddleLeft;
        graceLabel.AutoEllipsis = true;
        graceLabel.Location = new Point(584, 8);
        graceLabel.Name = "graceLabel";
        graceLabel.Size = new Size(144, 20);
        graceLabel.TabIndex = 11;
        graceLabel.Text = "&Grace (minutes)";
        entry.Controls.Add(graceLabel);
        // grace
        grace.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        grace.Location = new Point(584, 32);
        grace.Name = "grace";
        grace.Size = new Size(144, 23);
        grace.TabIndex = 12;
        grace.Maximum = 1439;
        entry.Controls.Add(grace);
        // breakLabel
        breakLabel.TextAlign = ContentAlignment.MiddleLeft;
        breakLabel.AutoEllipsis = true;
        breakLabel.Location = new Point(16, 68);
        breakLabel.Name = "breakLabel";
        breakLabel.Size = new Size(192, 20);
        breakLabel.TabIndex = 13;
        breakLabel.Text = "Break &start";
        entry.Controls.Add(breakLabel);
        // breakStart
        breakStart.Format = DateTimePickerFormat.Custom;
        breakStart.CustomFormat = "HH:mm";
        breakStart.ShowUpDown = true;
        breakStart.Location = new Point(16, 92);
        breakStart.Name = "breakStart";
        breakStart.Size = new Size(112, 23);
        breakStart.TabIndex = 14;
        entry.Controls.Add(breakStart);
        // breakEndLabel
        breakEndLabel.TextAlign = ContentAlignment.MiddleLeft;
        breakEndLabel.AutoEllipsis = true;
        breakEndLabel.Location = new Point(144, 68);
        breakEndLabel.Name = "breakEndLabel";
        breakEndLabel.Size = new Size(112, 20);
        breakEndLabel.TabIndex = 15;
        breakEndLabel.Text = "Break &end";
        entry.Controls.Add(breakEndLabel);
        // breakEnd
        breakEnd.Format = DateTimePickerFormat.Custom;
        breakEnd.CustomFormat = "HH:mm";
        breakEnd.ShowUpDown = true;
        breakEnd.Location = new Point(144, 92);
        breakEnd.Name = "breakEnd";
        breakEnd.Size = new Size(112, 23);
        breakEnd.TabIndex = 16;
        entry.Controls.Add(breakEnd);
        // paid
        paid.Location = new Point(272, 92);
        paid.Name = "paid";
        paid.Size = new Size(92, 24);
        paid.TabIndex = 17;
        paid.Text = "&Paid";
        entry.Controls.Add(paid);
        // addBreak
        addBreak.FlatStyle = FlatStyle.Flat;
        addBreak.BackColor = Color.White;
        addBreak.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        addBreak.UseVisualStyleBackColor = false;
        addBreak.Location = new Point(16, 128);
        addBreak.Name = "addBreak";
        addBreak.Size = new Size(112, 30);
        addBreak.TabIndex = 18;
        addBreak.Text = "&Add break";
        entry.Controls.Add(addBreak);
        // removeBreak
        removeBreak.FlatStyle = FlatStyle.Flat;
        removeBreak.BackColor = Color.White;
        removeBreak.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        removeBreak.UseVisualStyleBackColor = false;
        removeBreak.Location = new Point(144, 128);
        removeBreak.Name = "removeBreak";
        removeBreak.Size = new Size(112, 30);
        removeBreak.TabIndex = 19;
        removeBreak.Text = "&Remove";
        entry.Controls.Add(removeBreak);
        // breaks
        breaks.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        breaks.AllowUserToAddRows = false;
        breaks.AllowUserToDeleteRows = false;
        breaks.AllowUserToResizeRows = false;
        breaks.AutoGenerateColumns = false;
        breaks.BackgroundColor = Color.White;
        breaks.BorderStyle = BorderStyle.None;
        breaks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        breaks.ColumnHeadersHeight = 30;
        breaks.GridColor = Color.FromArgb(208, 213, 221);
        breaks.MultiSelect = false;
        breaks.ReadOnly = true;
        breaks.RowHeadersVisible = false;
        breaks.RowTemplate.Height = 26;
        breaks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        breaks.Location = new Point(376, 72);
        breaks.Name = "breaks";
        breaks.Size = new Size(352, 104);
        breaks.TabIndex = 20;
        breaks.AccessibleName = "Breaks in new shift";
        entry.Controls.Add(breaks);
        // overnight
        overnight.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        overnight.TextAlign = ContentAlignment.MiddleLeft;
        overnight.AutoEllipsis = true;
        overnight.ForeColor = Color.FromArgb(95, 107, 122);
        overnight.Location = new Point(16, 184);
        overnight.Name = "overnight";
        overnight.Size = new Size(712, 24);
        overnight.TabIndex = 21;
        overnight.Text = "End times before the start time fall on the following day.";
        entry.Controls.Add(overnight);
        Controls.Add(entry);
        // error
        error.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.AutoEllipsis = true;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.Location = new Point(16, 492);
        error.Name = "error";
        error.Size = new Size(744, 38);
        error.TabIndex = 22;
        Controls.Add(error);
        // create
        create.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        create.FlatStyle = FlatStyle.Flat;
        create.BackColor = Color.FromArgb(47, 102, 144);
        create.UseVisualStyleBackColor = false;
        create.ForeColor = Color.White;
        create.FlatAppearance.BorderSize = 0;
        create.Location = new Point(504, 540);
        create.Name = "create";
        create.Size = new Size(144, 32);
        create.TabIndex = 23;
        create.Text = "Save s&hift";
        Controls.Add(create);
        // close
        close.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        close.FlatStyle = FlatStyle.Flat;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.UseVisualStyleBackColor = false;
        close.Location = new Point(656, 540);
        close.Name = "close";
        close.Size = new Size(104, 32);
        close.TabIndex = 24;
        close.Text = "Close";
        close.DialogResult = DialogResult.Cancel;
        Controls.Add(close);
        CancelButton = close;
        ((System.ComponentModel.ISupportInitialize)breaks).EndInit();
        ((System.ComponentModel.ISupportInitialize)grace).EndInit();
        entry.ResumeLayout(false);
        entry.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)shifts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
