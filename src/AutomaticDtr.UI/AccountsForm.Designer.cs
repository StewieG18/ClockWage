namespace AutomaticDtr.UI;

partial class AccountsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label heading;
    private Panel toolbar;
    private Button create;
    private Button reset;
    private Button toggle;
    private TextBox search;
    private DataGridView grid;
    private Label status;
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
        toolbar = new Panel();
        create = new Button();
        reset = new Button();
        toggle = new Button();
        search = new TextBox();
        grid = new DataGridView();
        status = new Label();
        close = new Button();
        toolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(704, 466);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "AccountsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(720, 505);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(16, 8);
        heading.Name = "heading";
        heading.Size = new Size(440, 36);
        heading.TabIndex = 0;
        heading.Text = "User accounts";
        Controls.Add(heading);
        // toolbar
        toolbar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        toolbar.BackColor = Color.White;
        toolbar.Location = new Point(16, 56);
        toolbar.Name = "toolbar";
        toolbar.Size = new Size(672, 48);
        toolbar.TabIndex = 1;
        // create
        create.FlatStyle = FlatStyle.Flat;
        create.BackColor = Color.FromArgb(47, 102, 144);
        create.UseVisualStyleBackColor = false;
        create.ForeColor = Color.White;
        create.FlatAppearance.BorderSize = 0;
        create.Location = new Point(8, 8);
        create.Name = "create";
        create.Size = new Size(136, 32);
        create.TabIndex = 2;
        create.Text = "&New account";
        toolbar.Controls.Add(create);
        // reset
        reset.FlatStyle = FlatStyle.Flat;
        reset.BackColor = Color.White;
        reset.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        reset.UseVisualStyleBackColor = false;
        reset.Location = new Point(152, 8);
        reset.Name = "reset";
        reset.Size = new Size(148, 32);
        reset.TabIndex = 3;
        reset.Text = "&Reset password";
        toolbar.Controls.Add(reset);
        // toggle
        toggle.FlatStyle = FlatStyle.Flat;
        toggle.BackColor = Color.White;
        toggle.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        toggle.UseVisualStyleBackColor = false;
        toggle.Location = new Point(308, 8);
        toggle.Name = "toggle";
        toggle.Size = new Size(132, 32);
        toggle.TabIndex = 4;
        toggle.Text = "&Disable";
        toolbar.Controls.Add(toggle);
        // search
        search.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        search.Location = new Point(456, 12);
        search.Name = "search";
        search.Size = new Size(208, 23);
        search.TabIndex = 5;
        search.PlaceholderText = "Search users or roles";
        search.AccessibleName = "Search users or roles";
        toolbar.Controls.Add(search);
        Controls.Add(toolbar);
        // grid
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoGenerateColumns = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersHeight = 30;
        grid.GridColor = Color.FromArgb(208, 213, 221);
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 26;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Location = new Point(16, 112);
        grid.Name = "grid";
        grid.Size = new Size(672, 276);
        grid.TabIndex = 6;
        grid.AccessibleName = "User accounts";
        Controls.Add(grid);
        // status
        status.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        status.TextAlign = ContentAlignment.MiddleLeft;
        status.AutoEllipsis = true;
        status.ForeColor = Color.FromArgb(95, 107, 122);
        status.Location = new Point(16, 396);
        status.Name = "status";
        status.Size = new Size(536, 60);
        status.TabIndex = 7;
        Controls.Add(status);
        // close
        close.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        close.FlatStyle = FlatStyle.Flat;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.UseVisualStyleBackColor = false;
        close.Location = new Point(576, 414);
        close.Name = "close";
        close.Size = new Size(112, 32);
        close.TabIndex = 8;
        close.Text = "Close";
        close.DialogResult = DialogResult.Cancel;
        Controls.Add(close);
        CancelButton = close;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
