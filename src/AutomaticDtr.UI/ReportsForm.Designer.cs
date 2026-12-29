namespace AutomaticDtr.UI;

partial class ReportsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Button print;
    private Button excel;
    private Button pdf;
    private Button close;
    private Panel toolbar;
    private ComboBox kind;
    private Label kindLabel;
    private Label fromLabel;
    private DateTimePicker from;
    private Label throughLabel;
    private DateTimePicker through;
    private Label cutoffLabel;
    private ComboBox cutoff;
    private Label staffLabel;
    private ComboBox staff;
    private Button preview;
    private Label hint;
    private Panel viewer;
    private PictureBox page;
    private Label message;
    private Button previous;
    private Label pageNo;
    private Button next;
    private Button zoom;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        heading = new Label();
        print = new Button();
        excel = new Button();
        pdf = new Button();
        close = new Button();
        toolbar = new Panel();
        kind = new ComboBox();
        kindLabel = new Label();
        fromLabel = new Label();
        from = new DateTimePicker();
        throughLabel = new Label();
        through = new DateTimePicker();
        cutoffLabel = new Label();
        cutoff = new ComboBox();
        staffLabel = new Label();
        staff = new ComboBox();
        preview = new Button();
        hint = new Label();
        viewer = new Panel();
        page = new PictureBox();
        message = new Label();
        previous = new Button();
        pageNo = new Label();
        next = new Button();
        zoom = new Button();
        toolbar.SuspendLayout();
        viewer.SuspendLayout();

        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(1120, 730);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "ReportsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(1030, 620);
        // heading
        heading.AutoEllipsis = true;
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Text = "Reports";
        heading.Location = new Point(16, 8);
        heading.Size = new Size(376, 36);
        heading.Name = "heading";
        heading.TabIndex = 0;
        Controls.Add(heading);
        // print
        print.FlatStyle = FlatStyle.Flat;
        print.UseVisualStyleBackColor = false;
        print.BackColor = Color.White;
        print.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        print.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        print.Text = "&Print…";
        print.Location = new Point(664, 10);
        print.Size = new Size(98, 32);
        print.Name = "print";
        print.TabIndex = 1;
        Controls.Add(print);
        // excel
        excel.FlatStyle = FlatStyle.Flat;
        excel.UseVisualStyleBackColor = false;
        excel.BackColor = Color.White;
        excel.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        excel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        excel.Text = "&Excel…";
        excel.Location = new Point(770, 10);
        excel.Size = new Size(112, 32);
        excel.Name = "excel";
        excel.TabIndex = 2;
        Controls.Add(excel);
        // pdf
        pdf.FlatStyle = FlatStyle.Flat;
        pdf.UseVisualStyleBackColor = false;
        pdf.BackColor = Color.White;
        pdf.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        pdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pdf.Text = "Save P&DF…";
        pdf.Location = new Point(890, 10);
        pdf.Size = new Size(110, 32);
        pdf.Name = "pdf";
        pdf.TabIndex = 3;
        Controls.Add(pdf);
        // close
        close.FlatStyle = FlatStyle.Flat;
        close.UseVisualStyleBackColor = false;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        close.DialogResult = DialogResult.Cancel;
        close.Text = "Close";
        close.Location = new Point(1008, 10);
        close.Size = new Size(96, 32);
        close.Name = "close";
        close.TabIndex = 4;
        Controls.Add(close);
        // toolbar
        toolbar.BackColor = Color.White;
        toolbar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        toolbar.Location = new Point(16, 52);
        toolbar.Size = new Size(1088, 98);
        toolbar.Name = "toolbar";
        toolbar.TabIndex = 5;
        Controls.Add(toolbar);
        // kind
        kind.DropDownStyle = ComboBoxStyle.DropDownList;
        kind.AccessibleName = "Report type";
        kind.Location = new Point(12, 34);
        kind.Size = new Size(148, 23);
        kind.Name = "kind";
        kind.TabIndex = 6;
        toolbar.Controls.Add(kind);
        // kindLabel
        kindLabel.AutoEllipsis = true;
        kindLabel.TextAlign = ContentAlignment.MiddleLeft;
        kindLabel.Text = "Report type";
        kindLabel.Location = new Point(12, 8);
        kindLabel.Size = new Size(144, 22);
        kindLabel.Name = "kindLabel";
        kindLabel.TabIndex = 7;
        toolbar.Controls.Add(kindLabel);
        // fromLabel
        fromLabel.AutoEllipsis = true;
        fromLabel.TextAlign = ContentAlignment.MiddleLeft;
        fromLabel.Text = "&From";
        fromLabel.Location = new Point(176, 8);
        fromLabel.Size = new Size(110, 22);
        fromLabel.Name = "fromLabel";
        fromLabel.TabIndex = 8;
        toolbar.Controls.Add(fromLabel);
        // from
        from.Format = DateTimePickerFormat.Custom;
        from.CustomFormat = "dd MMM yyyy";
        from.Location = new Point(176, 34);
        from.Size = new Size(144, 23);
        from.Name = "from";
        from.TabIndex = 9;
        toolbar.Controls.Add(from);
        // throughLabel
        throughLabel.AutoEllipsis = true;
        throughLabel.TextAlign = ContentAlignment.MiddleLeft;
        throughLabel.Text = "&Through";
        throughLabel.Location = new Point(332, 8);
        throughLabel.Size = new Size(110, 22);
        throughLabel.Name = "throughLabel";
        throughLabel.TabIndex = 10;
        toolbar.Controls.Add(throughLabel);
        // through
        through.Format = DateTimePickerFormat.Custom;
        through.CustomFormat = "dd MMM yyyy";
        through.Location = new Point(332, 34);
        through.Size = new Size(144, 23);
        through.Name = "through";
        through.TabIndex = 11;
        toolbar.Controls.Add(through);
        // cutoffLabel
        cutoffLabel.AutoEllipsis = true;
        cutoffLabel.TextAlign = ContentAlignment.MiddleLeft;
        cutoffLabel.Text = "&Cutoff";
        cutoffLabel.Location = new Point(176, 8);
        cutoffLabel.Size = new Size(200, 22);
        cutoffLabel.Name = "cutoffLabel";
        cutoffLabel.TabIndex = 12;
        toolbar.Controls.Add(cutoffLabel);
        // cutoff
        cutoff.DropDownStyle = ComboBoxStyle.DropDownList;
        cutoff.Location = new Point(176, 34);
        cutoff.Size = new Size(300, 23);
        cutoff.Name = "cutoff";
        cutoff.TabIndex = 13;
        toolbar.Controls.Add(cutoff);
        // staffLabel
        staffLabel.AutoEllipsis = true;
        staffLabel.TextAlign = ContentAlignment.MiddleLeft;
        staffLabel.Text = "E&mployee";
        staffLabel.Location = new Point(492, 8);
        staffLabel.Size = new Size(236, 22);
        staffLabel.Name = "staffLabel";
        staffLabel.TabIndex = 14;
        toolbar.Controls.Add(staffLabel);
        // staff
        staff.DropDownStyle = ComboBoxStyle.DropDownList;
        staff.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        staff.DropDownWidth = 410;
        staff.Location = new Point(492, 34);
        staff.Size = new Size(420, 23);
        staff.Name = "staff";
        staff.TabIndex = 15;
        toolbar.Controls.Add(staff);
        // preview
        preview.FlatStyle = FlatStyle.Flat;
        preview.UseVisualStyleBackColor = false;
        preview.BackColor = Color.FromArgb(47, 102, 144);
        preview.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        preview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        preview.ForeColor = Color.White;
        preview.FlatAppearance.BorderSize = 0;
        preview.Text = "Pre&view    F5";
        preview.Location = new Point(932, 28);
        preview.Size = new Size(140, 34);
        preview.Name = "preview";
        preview.TabIndex = 16;
        toolbar.Controls.Add(preview);
        // hint
        hint.AutoEllipsis = true;
        hint.TextAlign = ContentAlignment.MiddleLeft;
        hint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        hint.ForeColor = Color.FromArgb(95, 107, 122);
        hint.UseMnemonic = false;
        hint.Location = new Point(12, 66);
        hint.Size = new Size(1048, 24);
        hint.Name = "hint";
        hint.TabIndex = 17;
        toolbar.Controls.Add(hint);
        // viewer
        viewer.BackColor = Color.White;
        viewer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        viewer.AutoScroll = true;
        viewer.BorderStyle = BorderStyle.FixedSingle;
        viewer.Location = new Point(16, 162);
        viewer.Size = new Size(1088, 508);
        viewer.Name = "viewer";
        viewer.TabIndex = 18;
        Controls.Add(viewer);
        // page
        page.SizeMode = PictureBoxSizeMode.Zoom;
        page.Location = new Point(0, 0);
        page.Size = new Size(800, 480);
        page.Name = "page";
        page.TabIndex = 19;
        viewer.Controls.Add(page);
        // message
        message.AutoEllipsis = true;
        message.TextAlign = ContentAlignment.MiddleLeft;
        message.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        message.ForeColor = Color.FromArgb(95, 107, 122);
        message.UseMnemonic = false;
        message.Location = new Point(16, 680);
        message.Size = new Size(680, 36);
        message.Name = "message";
        message.TabIndex = 20;
        Controls.Add(message);
        // previous
        previous.FlatStyle = FlatStyle.Flat;
        previous.UseVisualStyleBackColor = false;
        previous.BackColor = Color.White;
        previous.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        previous.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        previous.Text = "Previous";
        previous.Location = new Point(720, 682);
        previous.Size = new Size(92, 32);
        previous.Name = "previous";
        previous.TabIndex = 21;
        Controls.Add(previous);
        // pageNo
        pageNo.AutoEllipsis = true;
        pageNo.TextAlign = ContentAlignment.MiddleCenter;
        pageNo.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        pageNo.Location = new Point(820, 682);
        pageNo.Size = new Size(92, 32);
        pageNo.Name = "pageNo";
        pageNo.TabIndex = 22;
        Controls.Add(pageNo);
        // next
        next.FlatStyle = FlatStyle.Flat;
        next.UseVisualStyleBackColor = false;
        next.BackColor = Color.White;
        next.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        next.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        next.Text = "Next";
        next.Location = new Point(920, 682);
        next.Size = new Size(80, 32);
        next.Name = "next";
        next.TabIndex = 23;
        Controls.Add(next);
        // zoom
        zoom.FlatStyle = FlatStyle.Flat;
        zoom.UseVisualStyleBackColor = false;
        zoom.BackColor = Color.White;
        zoom.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        zoom.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        zoom.Text = "Fit page";
        zoom.Location = new Point(1008, 682);
        zoom.Size = new Size(96, 32);
        zoom.Name = "zoom";
        zoom.TabIndex = 24;
        Controls.Add(zoom);
        CancelButton = close;
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        viewer.ResumeLayout(false);
        viewer.PerformLayout();

        ResumeLayout(false);
        PerformLayout();
    }
    #endregion
}
