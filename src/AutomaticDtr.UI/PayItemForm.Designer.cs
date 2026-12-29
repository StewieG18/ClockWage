namespace AutomaticDtr.UI;

partial class PayItemForm
{
    private System.ComponentModel.IContainer components = null;
    private Label title;
    private Label who;
    private Panel fields;
    private Label kindLabel;
    private ComboBox kind;
    private Label refLabel;
    private ComboBox reference;
    private DateTimePicker issued;
    private Label descriptionLabel;
    private TextBox description;
    private Label amountLabel;
    private TextBox amount;
    private Label hint;
    private CheckBox exemptTax;
    private CheckBox exemptSss;
    private CheckBox supplementary;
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
        title = new Label();
        who = new Label();
        fields = new Panel();
        kindLabel = new Label();
        kind = new ComboBox();
        refLabel = new Label();
        reference = new ComboBox();
        issued = new DateTimePicker();
        descriptionLabel = new Label();
        description = new TextBox();
        amountLabel = new Label();
        amount = new TextBox();
        hint = new Label();
        exemptTax = new CheckBox();
        exemptSss = new CheckBox();
        supplementary = new CheckBox();
        error = new Label();
        save = new Button();
        close = new Button();
        fields.SuspendLayout();

        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 245, 247);
        ClientSize = new Size(546, 434);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(31, 41, 51);
        Name = "PayItemForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Automatic DTR";
        MinimumSize = new Size(564, 476);
        // title
        title.AutoEllipsis = true;
        title.TextAlign = ContentAlignment.MiddleLeft;
        title.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        title.Text = "Add adjustment";
        title.Location = new Point(16, 6);
        title.Size = new Size(510, 38);
        title.Name = "title";
        title.TabIndex = 0;
        Controls.Add(title);
        // who
        who.AutoEllipsis = true;
        who.TextAlign = ContentAlignment.MiddleLeft;
        who.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        who.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        who.UseMnemonic = false;
        who.Location = new Point(16, 46);
        who.Size = new Size(514, 26);
        who.Name = "who";
        who.TabIndex = 1;
        Controls.Add(who);
        // fields
        fields.BackColor = Color.White;
        fields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fields.Location = new Point(16, 80);
        fields.Size = new Size(514, 226);
        fields.Name = "fields";
        fields.TabIndex = 2;
        Controls.Add(fields);
        // kindLabel
        kindLabel.AutoEllipsis = true;
        kindLabel.TextAlign = ContentAlignment.MiddleLeft;
        kindLabel.Text = "&Type";
        kindLabel.Location = new Point(12, 10);
        kindLabel.Size = new Size(140, 24);
        kindLabel.Name = "kindLabel";
        kindLabel.TabIndex = 3;
        fields.Controls.Add(kindLabel);
        // kind
        kind.DropDownStyle = ComboBoxStyle.DropDownList;
        kind.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        kind.Location = new Point(166, 10);
        kind.Size = new Size(332, 23);
        kind.Name = "kind";
        kind.TabIndex = 4;
        fields.Controls.Add(kind);
        // refLabel
        refLabel.AutoEllipsis = true;
        refLabel.TextAlign = ContentAlignment.MiddleLeft;
        refLabel.Text = "&Advance";
        refLabel.Location = new Point(12, 46);
        refLabel.Size = new Size(140, 24);
        refLabel.Name = "refLabel";
        refLabel.TabIndex = 5;
        fields.Controls.Add(refLabel);
        // reference
        reference.DropDownStyle = ComboBoxStyle.DropDownList;
        reference.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        reference.Location = new Point(166, 46);
        reference.Size = new Size(332, 23);
        reference.Name = "reference";
        reference.TabIndex = 6;
        fields.Controls.Add(reference);
        // issued
        issued.Format = DateTimePickerFormat.Custom;
        issued.CustomFormat = "dd MMM yyyy";
        issued.Location = new Point(166, 46);
        issued.Size = new Size(222, 23);
        issued.Name = "issued";
        issued.TabIndex = 7;
        fields.Controls.Add(issued);
        // descriptionLabel
        descriptionLabel.AutoEllipsis = true;
        descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
        descriptionLabel.Text = "&Description";
        descriptionLabel.Location = new Point(12, 82);
        descriptionLabel.Size = new Size(140, 24);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.TabIndex = 8;
        fields.Controls.Add(descriptionLabel);
        // description
        description.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        description.MaxLength = 150;
        description.Location = new Point(166, 82);
        description.Size = new Size(332, 23);
        description.Name = "description";
        description.TabIndex = 9;
        fields.Controls.Add(description);
        // amountLabel
        amountLabel.AutoEllipsis = true;
        amountLabel.TextAlign = ContentAlignment.MiddleLeft;
        amountLabel.Text = "A&mount (PHP)";
        amountLabel.Location = new Point(12, 118);
        amountLabel.Size = new Size(140, 24);
        amountLabel.Name = "amountLabel";
        amountLabel.TabIndex = 10;
        fields.Controls.Add(amountLabel);
        // amount
        amount.PlaceholderText = "0.00";
        amount.Location = new Point(166, 118);
        amount.Size = new Size(172, 23);
        amount.Name = "amount";
        amount.TabIndex = 11;
        fields.Controls.Add(amount);
        // hint
        hint.AutoEllipsis = true;
        hint.TextAlign = ContentAlignment.MiddleLeft;
        hint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        hint.ForeColor = Color.FromArgb(95, 107, 122);
        hint.Location = new Point(12, 152);
        hint.Size = new Size(486, 32);
        hint.Name = "hint";
        hint.TabIndex = 12;
        fields.Controls.Add(hint);
        // allowance treatment
        exemptTax.Name = "exemptTax";
        exemptTax.Text = "Tax exempt";
        exemptTax.Location = new Point(12, 188);
        exemptTax.Size = new Size(128, 26);
        exemptTax.TabIndex = 13;
        fields.Controls.Add(exemptTax);
        exemptSss.Name = "exemptSss";
        exemptSss.Text = "Exclude from SSS";
        exemptSss.Location = new Point(148, 188);
        exemptSss.Size = new Size(162, 26);
        exemptSss.TabIndex = 14;
        fields.Controls.Add(exemptSss);
        supplementary.Name = "supplementary";
        supplementary.Text = "Supplementary pay";
        supplementary.Location = new Point(318, 188);
        supplementary.Size = new Size(180, 26);
        supplementary.TabIndex = 15;
        fields.Controls.Add(supplementary);
        // error
        error.AutoEllipsis = true;
        error.TextAlign = ContentAlignment.MiddleLeft;
        error.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        error.ForeColor = Color.FromArgb(179, 38, 30);
        error.UseMnemonic = false;
        error.Location = new Point(16, 310);
        error.Size = new Size(514, 64);
        error.Name = "error";
        error.TabIndex = 13;
        Controls.Add(error);
        // save
        save.FlatStyle = FlatStyle.Flat;
        save.UseVisualStyleBackColor = false;
        save.BackColor = Color.FromArgb(47, 102, 144);
        save.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        save.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        save.ForeColor = Color.White;
        save.FlatAppearance.BorderSize = 0;
        save.Text = "&Save";
        save.Location = new Point(256, 382);
        save.Size = new Size(156, 34);
        save.Name = "save";
        save.TabIndex = 14;
        Controls.Add(save);
        // close
        close.FlatStyle = FlatStyle.Flat;
        close.UseVisualStyleBackColor = false;
        close.BackColor = Color.White;
        close.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
        close.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        close.DialogResult = DialogResult.Cancel;
        close.Text = "Cancel";
        close.Location = new Point(420, 382);
        close.Size = new Size(110, 34);
        close.Name = "close";
        close.TabIndex = 15;
        Controls.Add(close);
        CancelButton = close;
        fields.ResumeLayout(false);
        fields.PerformLayout();

        ResumeLayout(false);
        PerformLayout();
    }
    #endregion
}
