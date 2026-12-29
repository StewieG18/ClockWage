namespace AutomaticDtr.UI;

partial class DtrReviewForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Label scheduled;
    private Label current;
    private Label rawLabel;
    private DataGridView raw;
    private Label historyLabel;
    private DataGridView history;
    private Panel editor;
    private Label changeLabel;
    private ComboBox change;
    private Label inLabel;
    private DateTimePicker timeIn;
    private Label outLabel;
    private DateTimePicker timeOut;
    private Label explanation;
    private Label reasonLabel;
    private TextBox reason;
    private Label error;
    private Label notice;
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
        scheduled = new Label();
        current = new Label();
        rawLabel = new Label();
        raw = new DataGridView();
        historyLabel = new Label();
        history = new DataGridView();
        editor = new Panel();
        changeLabel = new Label();
        change = new ComboBox();
        inLabel = new Label();
        timeIn = new DateTimePicker();
        outLabel = new Label();
        timeOut = new DateTimePicker();
        explanation = new Label();
        reasonLabel = new Label();
        reason = new TextBox();
        error = new Label();
        notice = new Label();
        save = new Button();
        close = new Button();
        editor.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)raw).BeginInit();
        ((System.ComponentModel.ISupportInitialize)history).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(900, 662);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "DtrReviewForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(826, 650);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        heading.Location = new Point(16, 6);
        heading.Name = "heading";
        heading.Size = new Size(868, 34);
        heading.TabIndex = 0;
        heading.UseMnemonic = false;
        Controls.Add(heading);
        // scheduled
        scheduled.TextAlign = ContentAlignment.MiddleLeft;
        scheduled.AutoEllipsis = true;
        scheduled.ForeColor = Color.FromArgb(95, 107, 122);
        scheduled.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        scheduled.Location = new Point(16, 40);
        scheduled.Name = "scheduled";
        scheduled.Size = new Size(868, 23);
        scheduled.TabIndex = 1;
        scheduled.UseMnemonic = false;
        Controls.Add(scheduled);
        // current
        current.TextAlign = ContentAlignment.MiddleLeft;
        current.AutoEllipsis = true;
        current.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        current.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        current.Location = new Point(16, 64);
        current.Name = "current";
        current.Size = new Size(868, 24);
        current.TabIndex = 2;
        current.UseMnemonic = false;
        Controls.Add(current);
        // rawLabel
        rawLabel.TextAlign = ContentAlignment.MiddleLeft;
        rawLabel.AutoEllipsis = true;
        rawLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        rawLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        rawLabel.Text = "Imported &punches";
        rawLabel.Location = new Point(16, 96);
        rawLabel.Name = "rawLabel";
        rawLabel.Size = new Size(868, 24);
        rawLabel.TabIndex = 3;
        Controls.Add(rawLabel);
        // raw
        raw.AllowUserToAddRows = false;
        raw.AllowUserToDeleteRows = false;
        raw.AllowUserToResizeRows = false;
        raw.ReadOnly = true;
        raw.RowHeadersVisible = false;
        raw.MultiSelect = false;
        raw.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        raw.BackgroundColor = Color.White;
        raw.BorderStyle = BorderStyle.None;
        raw.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        raw.GridColor = Color.FromArgb(208, 213, 221);
        raw.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        raw.Location = new Point(16, 124);
        raw.Name = "raw";
        raw.Size = new Size(868, 116);
        raw.TabIndex = 4;
        raw.AccessibleName = "Original attendance punches";
        Controls.Add(raw);
        // historyLabel
        historyLabel.TextAlign = ContentAlignment.MiddleLeft;
        historyLabel.AutoEllipsis = true;
        historyLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        historyLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        historyLabel.Text = "Correction &history";
        historyLabel.Location = new Point(16, 248);
        historyLabel.Name = "historyLabel";
        historyLabel.Size = new Size(868, 24);
        historyLabel.TabIndex = 5;
        Controls.Add(historyLabel);
        // history
        history.AllowUserToAddRows = false;
        history.AllowUserToDeleteRows = false;
        history.AllowUserToResizeRows = false;
        history.ReadOnly = true;
        history.RowHeadersVisible = false;
        history.MultiSelect = false;
        history.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        history.BackgroundColor = Color.White;
        history.BorderStyle = BorderStyle.None;
        history.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        history.GridColor = Color.FromArgb(208, 213, 221);
        history.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        history.Location = new Point(16, 276);
        history.Name = "history";
        history.Size = new Size(868, 124);
        history.TabIndex = 6;
        history.AccessibleName = "Correction history, latest first";
        Controls.Add(history);
        // editor
        editor.BackColor = Color.White;
        editor.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        editor.Location = new Point(16, 412);
        editor.Name = "editor";
        editor.Size = new Size(868, 184);
        editor.TabIndex = 7;
        Controls.Add(editor);
        // changeLabel
        changeLabel.TextAlign = ContentAlignment.MiddleLeft;
        changeLabel.AutoEllipsis = true;
        changeLabel.Text = "&Change";
        changeLabel.Location = new Point(16, 10);
        changeLabel.Name = "changeLabel";
        changeLabel.Size = new Size(244, 22);
        changeLabel.TabIndex = 0;
        editor.Controls.Add(changeLabel);
        // change
        change.DropDownStyle = ComboBoxStyle.DropDownList;
        change.IntegralHeight = false;
        change.DropDownHeight = 240;
        change.Location = new Point(16, 36);
        change.Name = "change";
        change.Size = new Size(242, 23);
        change.TabIndex = 1;
        change.AccessibleName = "Change type";
        editor.Controls.Add(change);
        // inLabel
        inLabel.TextAlign = ContentAlignment.MiddleLeft;
        inLabel.AutoEllipsis = true;
        inLabel.Text = "Time &in";
        inLabel.Location = new Point(282, 10);
        inLabel.Name = "inLabel";
        inLabel.Size = new Size(200, 22);
        inLabel.TabIndex = 2;
        editor.Controls.Add(inLabel);
        // timeIn
        timeIn.Format = DateTimePickerFormat.Custom;
        timeIn.CustomFormat = "dd MMM yyyy   HH:mm:ss";
        timeIn.Location = new Point(282, 36);
        timeIn.Name = "timeIn";
        timeIn.Size = new Size(220, 23);
        timeIn.TabIndex = 3;
        timeIn.ShowUpDown = true;
        timeIn.AccessibleName = "Time in with date";
        editor.Controls.Add(timeIn);
        // outLabel
        outLabel.TextAlign = ContentAlignment.MiddleLeft;
        outLabel.AutoEllipsis = true;
        outLabel.Text = "Time &out";
        outLabel.Location = new Point(526, 10);
        outLabel.Name = "outLabel";
        outLabel.Size = new Size(200, 22);
        outLabel.TabIndex = 4;
        editor.Controls.Add(outLabel);
        // timeOut
        timeOut.Format = DateTimePickerFormat.Custom;
        timeOut.CustomFormat = "dd MMM yyyy   HH:mm:ss";
        timeOut.Location = new Point(526, 36);
        timeOut.Name = "timeOut";
        timeOut.Size = new Size(220, 23);
        timeOut.TabIndex = 5;
        timeOut.ShowUpDown = true;
        timeOut.AccessibleName = "Time out with date";
        editor.Controls.Add(timeOut);
        // explanation
        explanation.TextAlign = ContentAlignment.MiddleLeft;
        explanation.AutoEllipsis = true;
        explanation.ForeColor = Color.FromArgb(95, 107, 122);
        explanation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        explanation.Location = new Point(16, 66);
        explanation.Name = "explanation";
        explanation.Size = new Size(836, 25);
        explanation.TabIndex = 6;
        editor.Controls.Add(explanation);
        // reasonLabel
        reasonLabel.TextAlign = ContentAlignment.MiddleLeft;
        reasonLabel.AutoEllipsis = true;
        reasonLabel.Text = "&Reason (required)";
        reasonLabel.Location = new Point(16, 92);
        reasonLabel.Name = "reasonLabel";
        reasonLabel.Size = new Size(680, 22);
        reasonLabel.TabIndex = 7;
        editor.Controls.Add(reasonLabel);
        // reason
        reason.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        reason.Location = new Point(16, 118);
        reason.Name = "reason";
        reason.Size = new Size(836, 23);
        reason.TabIndex = 8;
        reason.MaxLength = 500;
        reason.AccessibleName = "Reason for the correction";
        editor.Controls.Add(reason);
        // error
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.AutoEllipsis = true;
        error.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        error.Location = new Point(16, 146);
        error.Name = "error";
        error.Size = new Size(836, 32);
        error.TabIndex = 9;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.UseMnemonic = false;
        editor.Controls.Add(error);
        // notice
        notice.TextAlign = ContentAlignment.MiddleLeft;
        notice.AutoEllipsis = true;
        notice.ForeColor = Color.FromArgb(95, 107, 122);
        notice.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        notice.Text = "All changes are recorded. Imported punches are permanent.";
        notice.Location = new Point(16, 606);
        notice.Name = "notice";
        notice.Size = new Size(544, 40);
        notice.TabIndex = 8;
        Controls.Add(notice);
        // save
        save.FlatStyle = FlatStyle.Flat;
        save.BackColor = Color.FromArgb(47, 102, 144);
        save.UseVisualStyleBackColor = false;
        save.ForeColor = Color.White;
        save.FlatAppearance.BorderSize = 0;
        save.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        save.Text = "&Save correction";
        save.Location = new Point(614, 610);
        save.Name = "save";
        save.Size = new Size(156, 34);
        save.TabIndex = 9;
        Controls.Add(save);
        // close
        close.FlatStyle = FlatStyle.Flat;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.UseVisualStyleBackColor = false;
        close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        close.Text = "Close";
        close.Location = new Point(780, 610);
        close.Name = "close";
        close.Size = new Size(104, 34);
        close.TabIndex = 10;
        close.DialogResult = DialogResult.Cancel;
        Controls.Add(close);
        CancelButton = close;
        editor.ResumeLayout(false);
        editor.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)raw).EndInit();
        ((System.ComponentModel.ISupportInitialize)history).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
