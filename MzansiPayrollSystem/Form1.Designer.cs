namespace MzansiPayrollSystem;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        grpInput = new GroupBox();
        lblContractorName = new Label();
        txtContractorName = new TextBox();
        lblHoursWorked = new Label();
        txtHoursWorked = new TextBox();
        lblDependents = new Label();
        txtDependents = new TextBox();
        btnCalculate = new Button();
        btnReset = new Button();
        btnExit = new Button();
        grpOutput = new GroupBox();
        lblGrossPay = new Label();
        txtGrossPay = new TextBox();
        lblPAYE = new Label();
        txtPAYEDeduction = new TextBox();
        lblUIF = new Label();
        txtUIFDeduction = new TextBox();
        lblMembership = new Label();
        txtMembershipFee = new TextBox();
        lblTotal = new Label();
        txtTotalDeductions = new TextBox();
        lblNetPay = new Label();
        txtNetPay = new TextBox();
        grpInput.SuspendLayout();
        grpOutput.SuspendLayout();
        SuspendLayout();

        // lblTitle
        lblTitle.AutoSize = false;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(684, 44);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Mzansi Tech Contractors";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // grpInput
        grpInput.ForeColor = Color.White;
        grpInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpInput.Location = new Point(15, 70);
        grpInput.Name = "grpInput";
        grpInput.Size = new Size(320, 185);
        grpInput.TabIndex = 1;
        grpInput.TabStop = false;
        grpInput.Text = "Contractor Details";

        // lblContractorName
        lblContractorName.AutoSize = true;
        lblContractorName.Font = new Font("Segoe UI", 9F);
        lblContractorName.ForeColor = Color.White;
        lblContractorName.Location = new Point(10, 32);
        lblContractorName.Name = "lblContractorName";
        lblContractorName.Text = "Contractor Name";

        // txtContractorName
        txtContractorName.Location = new Point(165, 29);
        txtContractorName.Name = "txtContractorName";
        txtContractorName.Size = new Size(140, 23);
        txtContractorName.TabIndex = 0;

        // lblHoursWorked
        lblHoursWorked.AutoSize = true;
        lblHoursWorked.Font = new Font("Segoe UI", 9F);
        lblHoursWorked.ForeColor = Color.White;
        lblHoursWorked.Location = new Point(10, 72);
        lblHoursWorked.Name = "lblHoursWorked";
        lblHoursWorked.Text = "Hours Worked";

        // txtHoursWorked
        txtHoursWorked.Location = new Point(165, 69);
        txtHoursWorked.Name = "txtHoursWorked";
        txtHoursWorked.Size = new Size(140, 23);
        txtHoursWorked.TabIndex = 1;

        // lblDependents
        lblDependents.AutoSize = true;
        lblDependents.Font = new Font("Segoe UI", 9F);
        lblDependents.ForeColor = Color.White;
        lblDependents.Location = new Point(10, 112);
        lblDependents.Name = "lblDependents";
        lblDependents.Text = "Number of Dependents";

        // txtDependents
        txtDependents.Location = new Point(165, 109);
        txtDependents.Name = "txtDependents";
        txtDependents.Size = new Size(140, 23);
        txtDependents.TabIndex = 2;

        grpInput.Controls.AddRange(new Control[] {
            lblContractorName, txtContractorName,
            lblHoursWorked, txtHoursWorked,
            lblDependents, txtDependents
        });

        // btnCalculate
        btnCalculate.BackColor = Color.FromArgb(0, 139, 139);
        btnCalculate.FlatStyle = FlatStyle.Flat;
        btnCalculate.ForeColor = Color.White;
        btnCalculate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCalculate.Location = new Point(15, 270);
        btnCalculate.Name = "btnCalculate";
        btnCalculate.Size = new Size(135, 32);
        btnCalculate.TabIndex = 3;
        btnCalculate.Text = "Calculate Net Pay";
        btnCalculate.UseVisualStyleBackColor = false;
        btnCalculate.Click += btnCalculate_Click;

        // btnReset
        btnReset.BackColor = Color.FromArgb(70, 90, 120);
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.ForeColor = Color.White;
        btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnReset.Location = new Point(160, 270);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(80, 32);
        btnReset.TabIndex = 4;
        btnReset.Text = "Reset";
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += btnReset_Click;

        // btnExit
        btnExit.BackColor = Color.FromArgb(139, 0, 0);
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.ForeColor = Color.White;
        btnExit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExit.Location = new Point(250, 270);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(80, 32);
        btnExit.TabIndex = 5;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;

        // grpOutput
        grpOutput.ForeColor = Color.White;
        grpOutput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpOutput.Location = new Point(350, 70);
        grpOutput.Name = "grpOutput";
        grpOutput.Size = new Size(320, 232);
        grpOutput.TabIndex = 6;
        grpOutput.TabStop = false;
        grpOutput.Text = "Payroll Summary";

        // Gross Pay row
        lblGrossPay.AutoSize = true;
        lblGrossPay.Font = new Font("Segoe UI", 9F);
        lblGrossPay.ForeColor = Color.White;
        lblGrossPay.Location = new Point(10, 32);
        lblGrossPay.Name = "lblGrossPay";
        lblGrossPay.Text = "Gross Pay:";

        txtGrossPay.BackColor = Color.FromArgb(240, 248, 255);
        txtGrossPay.Location = new Point(155, 29);
        txtGrossPay.Name = "txtGrossPay";
        txtGrossPay.ReadOnly = true;
        txtGrossPay.Size = new Size(150, 23);
        txtGrossPay.TabIndex = 0;
        txtGrossPay.TabStop = false;

        // PAYE row
        lblPAYE.AutoSize = true;
        lblPAYE.Font = new Font("Segoe UI", 9F);
        lblPAYE.ForeColor = Color.White;
        lblPAYE.Location = new Point(10, 65);
        lblPAYE.Name = "lblPAYE";
        lblPAYE.Text = "PAYE Deduction:";

        txtPAYEDeduction.BackColor = Color.FromArgb(240, 248, 255);
        txtPAYEDeduction.Location = new Point(155, 62);
        txtPAYEDeduction.Name = "txtPAYEDeduction";
        txtPAYEDeduction.ReadOnly = true;
        txtPAYEDeduction.Size = new Size(150, 23);
        txtPAYEDeduction.TabIndex = 1;
        txtPAYEDeduction.TabStop = false;

        // UIF row
        lblUIF.AutoSize = true;
        lblUIF.Font = new Font("Segoe UI", 9F);
        lblUIF.ForeColor = Color.White;
        lblUIF.Location = new Point(10, 98);
        lblUIF.Name = "lblUIF";
        lblUIF.Text = "UIF Deduction:";

        txtUIFDeduction.BackColor = Color.FromArgb(240, 248, 255);
        txtUIFDeduction.Location = new Point(155, 95);
        txtUIFDeduction.Name = "txtUIFDeduction";
        txtUIFDeduction.ReadOnly = true;
        txtUIFDeduction.Size = new Size(150, 23);
        txtUIFDeduction.TabIndex = 2;
        txtUIFDeduction.TabStop = false;

        // Membership row
        lblMembership.AutoSize = true;
        lblMembership.Font = new Font("Segoe UI", 9F);
        lblMembership.ForeColor = Color.White;
        lblMembership.Location = new Point(10, 131);
        lblMembership.Name = "lblMembership";
        lblMembership.Text = "Membership Fee:";

        txtMembershipFee.BackColor = Color.FromArgb(240, 248, 255);
        txtMembershipFee.Location = new Point(155, 128);
        txtMembershipFee.Name = "txtMembershipFee";
        txtMembershipFee.ReadOnly = true;
        txtMembershipFee.Size = new Size(150, 23);
        txtMembershipFee.TabIndex = 3;
        txtMembershipFee.TabStop = false;

        // Total Deductions row
        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 9F);
        lblTotal.ForeColor = Color.White;
        lblTotal.Location = new Point(10, 164);
        lblTotal.Name = "lblTotal";
        lblTotal.Text = "Total Deductions:";

        txtTotalDeductions.BackColor = Color.FromArgb(240, 248, 255);
        txtTotalDeductions.Location = new Point(155, 161);
        txtTotalDeductions.Name = "txtTotalDeductions";
        txtTotalDeductions.ReadOnly = true;
        txtTotalDeductions.Size = new Size(150, 23);
        txtTotalDeductions.TabIndex = 4;
        txtTotalDeductions.TabStop = false;

        // Net Pay row
        lblNetPay.AutoSize = true;
        lblNetPay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNetPay.ForeColor = Color.FromArgb(0, 200, 180);
        lblNetPay.Location = new Point(10, 197);
        lblNetPay.Name = "lblNetPay";
        lblNetPay.Text = "Net Pay:";

        txtNetPay.BackColor = Color.FromArgb(220, 255, 245);
        txtNetPay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        txtNetPay.Location = new Point(155, 194);
        txtNetPay.Name = "txtNetPay";
        txtNetPay.ReadOnly = true;
        txtNetPay.Size = new Size(150, 26);
        txtNetPay.TabIndex = 5;
        txtNetPay.TabStop = false;

        grpOutput.Controls.AddRange(new Control[] {
            lblGrossPay, txtGrossPay,
            lblPAYE, txtPAYEDeduction,
            lblUIF, txtUIFDeduction,
            lblMembership, txtMembershipFee,
            lblTotal, txtTotalDeductions,
            lblNetPay, txtNetPay
        });

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(27, 42, 74);
        ClientSize = new Size(684, 320);
        Controls.AddRange(new Control[] {
            lblTitle, grpInput, btnCalculate, btnReset, btnExit, grpOutput
        });
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Mzansi Tech Contractors Payroll System";

        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        grpOutput.ResumeLayout(false);
        grpOutput.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private GroupBox grpInput;
    private Label lblContractorName;
    private TextBox txtContractorName;
    private Label lblHoursWorked;
    private TextBox txtHoursWorked;
    private Label lblDependents;
    private TextBox txtDependents;
    private Button btnCalculate;
    private Button btnReset;
    private Button btnExit;
    private GroupBox grpOutput;
    private Label lblGrossPay;
    private TextBox txtGrossPay;
    private Label lblPAYE;
    private TextBox txtPAYEDeduction;
    private Label lblUIF;
    private TextBox txtUIFDeduction;
    private Label lblMembership;
    private TextBox txtMembershipFee;
    private Label lblTotal;
    private TextBox txtTotalDeductions;
    private Label lblNetPay;
    private TextBox txtNetPay;
}
