namespace AutomaticDtr.UI;

partial class PayrollForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Label summary;
    private Button settings;
    private Button close;
    private Panel bar;
    private Label cutoffLabel;
    private ComboBox cutoff;
    private Button create;
    private Button delete;
    private Button refresh;
    private Button finalize;
    private TextBox search;
    private ComboBox filter;
    private ComboBox available;
    private Button include;
    private Button exclude;
    private DataGridView staff;
    private Label identity;
    private Label net;
    private DataGridView lines;
    private Label advanceTitle;
    private DataGridView advances;
    private Button add;
    private Button remove;
    private Button statutory;
    private Button issue;
    private Button voidAdvance;
    private Label message;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        heading = new Label();
        summary = new Label();
        settings = new Button();
        close = new Button();
        bar = new Panel();
        cutoffLabel = new Label();
        cutoff = new ComboBox();
        create = new Button();
        delete = new Button();
        refresh = new Button();
        finalize = new Button();
        search = new TextBox();
        filter = new ComboBox();
        available = new ComboBox();
        include = new Button();
        exclude = new Button();
        staff = new DataGridView();
        identity = new Label();
        net = new Label();
        lines = new DataGridView();
        advanceTitle = new Label();
        advances = new DataGridView();
        add = new Button();
        remove = new Button();
        statutory = new Button();
        issue = new Button();
        voidAdvance = new Button();
        message = new Label();
        bar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)staff).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lines).BeginInit();
        ((System.ComponentModel.ISupportInitialize)advances).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(1216, 704);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "PayrollForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(1070, 676);
        // heading
        heading.AutoEllipsis = true;
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Text = "Payroll and payslips";
        heading.Location = new Point(16, 8);
        heading.Size = new Size(360, 36);
        heading.Name = "heading";
        heading.TabIndex = 0;
        Controls.Add(heading);
        // summary
        summary.AutoEllipsis = true;
        summary.TextAlign = ContentAlignment.MiddleRight;
        summary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        summary.ForeColor = Color.FromArgb(95, 107, 122);
        summary.Location = new Point(380, 8);
        summary.Size = new Size(540, 36);
        summary.Name = "summary";
        summary.TabIndex = 1;
        Controls.Add(summary);
        // settings
        settings.FlatStyle = FlatStyle.Flat;
        settings.UseVisualStyleBackColor = false;
        settings.BackColor = Color.White;
        settings.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        settings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        settings.Text = "Pay r&ules…";
        settings.Location = new Point(938, 10);
        settings.Size = new Size(152, 32);
        settings.Name = "settings";
        settings.TabIndex = 2;
        Controls.Add(settings);
        // close
        close.FlatStyle = FlatStyle.Flat;
        close.UseVisualStyleBackColor = false;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        close.DialogResult = DialogResult.Cancel;
        close.Text = "Close";
        close.Location = new Point(1100, 10);
        close.Size = new Size(100, 32);
        close.Name = "close";
        close.TabIndex = 3;
        Controls.Add(close);
        // bar
        bar.BackColor = Color.White;
        bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        bar.Location = new Point(16, 52);
        bar.Size = new Size(1184, 52);
        bar.Name = "bar";
        bar.TabIndex = 4;
        Controls.Add(bar);
        // cutoffLabel
        cutoffLabel.AutoEllipsis = true;
        cutoffLabel.TextAlign = ContentAlignment.MiddleLeft;
        cutoffLabel.Text = "&Cutoff";
        cutoffLabel.Location = new Point(12, 12);
        cutoffLabel.Size = new Size(48, 26);
        cutoffLabel.Name = "cutoffLabel";
        cutoffLabel.TabIndex = 5;
        bar.Controls.Add(cutoffLabel);
        // cutoff
        cutoff.DropDownStyle = ComboBoxStyle.DropDownList;
        cutoff.AccessibleName = "Payroll cutoff";
        cutoff.Location = new Point(68, 14);
        cutoff.Size = new Size(300, 23);
        cutoff.Name = "cutoff";
        cutoff.TabIndex = 6;
        bar.Controls.Add(cutoff);
        // create
        create.FlatStyle = FlatStyle.Flat;
        create.UseVisualStyleBackColor = false;
        create.BackColor = Color.White;
        create.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        create.Text = "&New cutoff…";
        create.Location = new Point(380, 10);
        create.Size = new Size(110, 32);
        create.Name = "create";
        create.TabIndex = 7;
        bar.Controls.Add(create);
        // delete
        delete.FlatStyle = FlatStyle.Flat;
        delete.UseVisualStyleBackColor = false;
        delete.BackColor = Color.White;
        delete.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        delete.Text = "Delete draft";
        delete.Location = new Point(498, 10);
        delete.Size = new Size(112, 32);
        delete.Name = "delete";
        delete.TabIndex = 8;
        bar.Controls.Add(delete);
        // refresh
        refresh.FlatStyle = FlatStyle.Flat;
        refresh.UseVisualStyleBackColor = false;
        refresh.BackColor = Color.White;
        refresh.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refresh.Text = "Refresh   F5";
        refresh.Location = new Point(916, 10);
        refresh.Size = new Size(108, 32);
        refresh.Name = "refresh";
        refresh.TabIndex = 9;
        bar.Controls.Add(refresh);
        // finalize
        finalize.FlatStyle = FlatStyle.Flat;
        finalize.UseVisualStyleBackColor = false;
        finalize.BackColor = Color.FromArgb(47, 102, 144);
        finalize.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        finalize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        finalize.ForeColor = Color.White;
        finalize.FlatAppearance.BorderSize = 0;
        finalize.Text = "&Finalize cutoff…";
        finalize.Location = new Point(1032, 10);
        finalize.Size = new Size(140, 32);
        finalize.Name = "finalize";
        finalize.TabIndex = 10;
        bar.Controls.Add(finalize);
        // search
        search.PlaceholderText = "Search staff    Ctrl+F";
        search.Location = new Point(16, 118);
        search.Size = new Size(230, 23);
        search.Name = "search";
        search.TabIndex = 11;
        Controls.Add(search);
        // filter
        filter.DropDownStyle = ComboBoxStyle.DropDownList;
        filter.AccessibleName = "Payroll status";
        filter.Location = new Point(256, 118);
        filter.Size = new Size(152, 23);
        filter.Name = "filter";
        filter.TabIndex = 12;
        Controls.Add(filter);
        // available
        available.DropDownStyle = ComboBoxStyle.DropDownList;
        available.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        available.AccessibleName = "Add an employee";
        available.Location = new Point(594, 118);
        available.Size = new Size(346, 23);
        available.Name = "available";
        available.TabIndex = 13;
        Controls.Add(available);
        // include
        include.FlatStyle = FlatStyle.Flat;
        include.UseVisualStyleBackColor = false;
        include.BackColor = Color.White;
        include.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        include.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        include.Text = "&Include";
        include.Location = new Point(948, 114);
        include.Size = new Size(104, 32);
        include.Name = "include";
        include.TabIndex = 14;
        Controls.Add(include);
        // exclude
        exclude.FlatStyle = FlatStyle.Flat;
        exclude.UseVisualStyleBackColor = false;
        exclude.BackColor = Color.White;
        exclude.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        exclude.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        exclude.Text = "Remove employee";
        exclude.Location = new Point(1060, 114);
        exclude.Size = new Size(140, 32);
        exclude.Name = "exclude";
        exclude.TabIndex = 15;
        Controls.Add(exclude);
        // staff
        staff.AllowUserToAddRows = false;
        staff.AllowUserToDeleteRows = false;
        staff.AllowUserToResizeRows = false;
        staff.ReadOnly = true;
        staff.RowHeadersVisible = false;
        staff.MultiSelect = false;
        staff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        staff.BackgroundColor = Color.White;
        staff.BorderStyle = BorderStyle.None;
        staff.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        staff.GridColor = Color.FromArgb(208, 213, 221);
        staff.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        staff.AccessibleName = "Payroll register";
        staff.Location = new Point(16, 154);
        staff.Size = new Size(1184, 196);
        staff.Name = "staff";
        staff.TabIndex = 16;
        Controls.Add(staff);
        // identity
        identity.AutoEllipsis = true;
        identity.TextAlign = ContentAlignment.MiddleLeft;
        identity.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        identity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        identity.UseMnemonic = false;
        identity.Location = new Point(16, 360);
        identity.Size = new Size(720, 32);
        identity.Name = "identity";
        identity.TabIndex = 17;
        Controls.Add(identity);
        // net
        net.AutoEllipsis = true;
        net.TextAlign = ContentAlignment.MiddleRight;
        net.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        net.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        net.Location = new Point(742, 360);
        net.Size = new Size(458, 32);
        net.Name = "net";
        net.TabIndex = 18;
        Controls.Add(net);
        // lines
        lines.AllowUserToAddRows = false;
        lines.AllowUserToDeleteRows = false;
        lines.AllowUserToResizeRows = false;
        lines.ReadOnly = true;
        lines.RowHeadersVisible = false;
        lines.MultiSelect = false;
        lines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        lines.BackgroundColor = Color.White;
        lines.BorderStyle = BorderStyle.None;
        lines.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        lines.GridColor = Color.FromArgb(208, 213, 221);
        lines.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        lines.AccessibleName = "Payslip items";
        lines.Location = new Point(16, 396);
        lines.Size = new Size(752, 206);
        lines.Name = "lines";
        lines.TabIndex = 19;
        Controls.Add(lines);
        // advanceTitle
        advanceTitle.AutoEllipsis = true;
        advanceTitle.TextAlign = ContentAlignment.MiddleLeft;
        advanceTitle.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        advanceTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        advanceTitle.Text = "Cash advances   ·   Available after draft repayments";
        advanceTitle.Location = new Point(780, 394);
        advanceTitle.Size = new Size(420, 26);
        advanceTitle.Name = "advanceTitle";
        advanceTitle.TabIndex = 20;
        Controls.Add(advanceTitle);
        // advances
        advances.AllowUserToAddRows = false;
        advances.AllowUserToDeleteRows = false;
        advances.AllowUserToResizeRows = false;
        advances.ReadOnly = true;
        advances.RowHeadersVisible = false;
        advances.MultiSelect = false;
        advances.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        advances.BackgroundColor = Color.White;
        advances.BorderStyle = BorderStyle.None;
        advances.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        advances.GridColor = Color.FromArgb(208, 213, 221);
        advances.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        advances.AccessibleName = "Cash advance balances";
        advances.Location = new Point(780, 424);
        advances.Size = new Size(420, 178);
        advances.Name = "advances";
        advances.TabIndex = 21;
        Controls.Add(advances);
        // add
        add.FlatStyle = FlatStyle.Flat;
        add.UseVisualStyleBackColor = false;
        add.BackColor = Color.FromArgb(47, 102, 144);
        add.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        add.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        add.ForeColor = Color.White;
        add.FlatAppearance.BorderSize = 0;
        add.Text = "&Add adjustment…";
        add.Location = new Point(16, 612);
        add.Size = new Size(156, 32);
        add.Name = "add";
        add.TabIndex = 22;
        Controls.Add(add);
        // remove
        remove.FlatStyle = FlatStyle.Flat;
        remove.UseVisualStyleBackColor = false;
        remove.BackColor = Color.White;
        remove.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        remove.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        remove.Text = "Remove item";
        remove.Location = new Point(180, 612);
        remove.Size = new Size(140, 32);
        remove.Name = "remove";
        remove.TabIndex = 23;
        Controls.Add(remove);
        // statutory
        statutory.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        statutory.FlatStyle = FlatStyle.Flat;
        statutory.BackColor = Color.White;
        statutory.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        statutory.Location = new Point(328, 612);
        statutory.Size = new Size(200, 32);
        statutory.Text = "Statutory &deductions…";
        statutory.Name = "statutory";
        statutory.TabIndex = 24;
        Controls.Add(statutory);
        // issue
        issue.FlatStyle = FlatStyle.Flat;
        issue.UseVisualStyleBackColor = false;
        issue.BackColor = Color.White;
        issue.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        issue.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        issue.Text = "Issue advance…";
        issue.Location = new Point(780, 612);
        issue.Size = new Size(138, 32);
        issue.Name = "issue";
        issue.TabIndex = 24;
        Controls.Add(issue);
        // voidAdvance
        voidAdvance.FlatStyle = FlatStyle.Flat;
        voidAdvance.UseVisualStyleBackColor = false;
        voidAdvance.BackColor = Color.White;
        voidAdvance.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        voidAdvance.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        voidAdvance.Text = "Void unused";
        voidAdvance.Location = new Point(926, 612);
        voidAdvance.Size = new Size(116, 32);
        voidAdvance.Name = "voidAdvance";
        voidAdvance.TabIndex = 25;
        Controls.Add(voidAdvance);
        // message
        message.AutoEllipsis = true;
        message.TextAlign = ContentAlignment.MiddleLeft;
        message.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        message.ForeColor = Color.FromArgb(95, 107, 122);
        message.UseMnemonic = false;
        message.Location = new Point(16, 652);
        message.Size = new Size(1184, 40);
        message.Name = "message";
        message.TabIndex = 26;
        Controls.Add(message);
        CancelButton = close;
        bar.ResumeLayout(false);
        bar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)staff).EndInit();
        ((System.ComponentModel.ISupportInitialize)lines).EndInit();
        ((System.ComponentModel.ISupportInitialize)advances).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion
}
