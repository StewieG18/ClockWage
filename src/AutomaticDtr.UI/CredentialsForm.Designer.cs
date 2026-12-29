namespace AutomaticDtr.UI;

partial class CredentialsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label brand;
    private Label heading;
    private Label usernameLabel;
    private TextBox username;
    private Label roleLabel;
    private ComboBox role;
    private Label currentLabel;
    private TextBox current;
    private Label passwordLabel;
    private TextBox password;
    private Label confirmLabel;
    private TextBox confirm;
    private CheckBox showPasswords;
    private Label hint;
    private Label error;
    private Button submit;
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
        brand = new Label();
        heading = new Label();
        usernameLabel = new Label();
        username = new TextBox();
        roleLabel = new Label();
        role = new ComboBox();
        currentLabel = new Label();
        current = new TextBox();
        passwordLabel = new Label();
        password = new TextBox();
        confirmLabel = new Label();
        confirm = new TextBox();
        showPasswords = new CheckBox();
        hint = new Label();
        error = new Label();
        submit = new Button();
        cancel = new Button();

        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(424, 392);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "CredentialsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(440, 431);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        // brand
        brand.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        brand.TextAlign = ContentAlignment.MiddleLeft;
        brand.AutoEllipsis = true;
        brand.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        brand.ForeColor = Color.White;
        brand.BackColor = Color.FromArgb(31, 58, 95);
        brand.Padding = new Padding(12, 0, 0, 0);
        brand.Location = new Point(0, 0);
        brand.Name = "brand";
        brand.Size = new Size(424, 44);
        brand.TabIndex = 0;
        brand.Text = "Automatic DTR";
        Controls.Add(brand);
        // heading
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.AutoEllipsis = true;
        heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        heading.Location = new Point(24, 56);
        heading.Name = "heading";
        heading.Size = new Size(376, 32);
        heading.TabIndex = 1;
        heading.Text = "Sign in";
        Controls.Add(heading);
        // usernameLabel
        usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
        usernameLabel.AutoEllipsis = true;
        usernameLabel.Location = new Point(24, 102);
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Size = new Size(122, 24);
        usernameLabel.TabIndex = 2;
        usernameLabel.Text = "&Username";
        Controls.Add(usernameLabel);
        // username
        username.Location = new Point(152, 103);
        username.Name = "username";
        username.Size = new Size(248, 23);
        username.TabIndex = 3;
        username.MaxLength = 64;
        Controls.Add(username);
        // roleLabel
        roleLabel.TextAlign = ContentAlignment.MiddleLeft;
        roleLabel.AutoEllipsis = true;
        roleLabel.Location = new Point(24, 138);
        roleLabel.Name = "roleLabel";
        roleLabel.Size = new Size(120, 24);
        roleLabel.TabIndex = 4;
        roleLabel.Text = "&Role";
        Controls.Add(roleLabel);
        // role
        role.DropDownStyle = ComboBoxStyle.DropDownList;
        role.Location = new Point(152, 139);
        role.Name = "role";
        role.Size = new Size(248, 23);
        role.TabIndex = 5;
        Controls.Add(role);
        // currentLabel
        currentLabel.TextAlign = ContentAlignment.MiddleLeft;
        currentLabel.AutoEllipsis = true;
        currentLabel.Location = new Point(24, 138);
        currentLabel.Name = "currentLabel";
        currentLabel.Size = new Size(128, 24);
        currentLabel.TabIndex = 6;
        currentLabel.Text = "&Current password";
        Controls.Add(currentLabel);
        // current
        current.UseSystemPasswordChar = true;
        current.Location = new Point(152, 139);
        current.Name = "current";
        current.Size = new Size(248, 23);
        current.TabIndex = 7;
        Controls.Add(current);
        // passwordLabel
        passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
        passwordLabel.AutoEllipsis = true;
        passwordLabel.Location = new Point(24, 174);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(128, 24);
        passwordLabel.TabIndex = 8;
        passwordLabel.Text = "&Password";
        Controls.Add(passwordLabel);
        // password
        password.UseSystemPasswordChar = true;
        password.Location = new Point(152, 175);
        password.Name = "password";
        password.Size = new Size(248, 23);
        password.TabIndex = 9;
        Controls.Add(password);
        // confirmLabel
        confirmLabel.TextAlign = ContentAlignment.MiddleLeft;
        confirmLabel.AutoEllipsis = true;
        confirmLabel.Location = new Point(24, 210);
        confirmLabel.Name = "confirmLabel";
        confirmLabel.Size = new Size(128, 24);
        confirmLabel.TabIndex = 10;
        confirmLabel.Text = "C&onfirm password";
        Controls.Add(confirmLabel);
        // confirm
        confirm.UseSystemPasswordChar = true;
        confirm.Location = new Point(152, 211);
        confirm.Name = "confirm";
        confirm.Size = new Size(248, 23);
        confirm.TabIndex = 11;
        Controls.Add(confirm);
        // showPasswords
        showPasswords.Location = new Point(152, 240);
        showPasswords.Name = "showPasswords";
        showPasswords.Size = new Size(224, 24);
        showPasswords.TabIndex = 12;
        showPasswords.Text = "Show pass&word";
        Controls.Add(showPasswords);
        // hint
        hint.TextAlign = ContentAlignment.MiddleLeft;
        hint.AutoEllipsis = true;
        hint.ForeColor = Color.FromArgb(95, 107, 122);
        hint.Location = new Point(24, 266);
        hint.Name = "hint";
        hint.Size = new Size(376, 24);
        hint.TabIndex = 13;
        hint.Text = "Use uppercase, lowercase, a number and a symbol (!, #, $).";
        Controls.Add(hint);
        // error
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.AutoEllipsis = true;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.Location = new Point(24, 292);
        error.Name = "error";
        error.Size = new Size(376, 40);
        error.TabIndex = 14;
        Controls.Add(error);
        // submit
        submit.FlatStyle = FlatStyle.Flat;
        submit.BackColor = Color.FromArgb(47, 102, 144);
        submit.UseVisualStyleBackColor = false;
        submit.ForeColor = Color.White;
        submit.FlatAppearance.BorderSize = 0;
        submit.Location = new Point(152, 342);
        submit.Name = "submit";
        submit.Size = new Size(146, 32);
        submit.TabIndex = 15;
        submit.Text = "&Sign in";
        Controls.Add(submit);
        // cancel
        cancel.FlatStyle = FlatStyle.Flat;
        cancel.BackColor = Color.White;
        cancel.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        cancel.UseVisualStyleBackColor = false;
        cancel.Location = new Point(306, 342);
        cancel.Name = "cancel";
        cancel.Size = new Size(94, 32);
        cancel.TabIndex = 16;
        cancel.Text = "Cancel";
        cancel.DialogResult = DialogResult.Cancel;
        Controls.Add(cancel);
        AcceptButton = submit;
        CancelButton = cancel;

        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
