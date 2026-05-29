namespace MzansiPayrollSystem;

public partial class Form1 : Form
{
    private readonly PayrollCalculator _calculator = new PayrollCalculator();

    public Form1()
    {
        InitializeComponent();
    }

    private void btnCalculate_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtContractorName.Text))
        {
            MessageBox.Show("Please enter a contractor name.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(txtHoursWorked.Text, out double hoursWorked))
        {
            MessageBox.Show("Hours worked must be a valid number.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (hoursWorked < 0)
        {
            MessageBox.Show("Hours worked cannot be negative.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtDependents.Text, out int dependents))
        {
            MessageBox.Show("Number of dependents must be a valid whole number.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (dependents < 0)
        {
            MessageBox.Show("Number of dependents cannot be negative.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (dependents > 10)
        {
            MessageBox.Show("Number of dependents cannot exceed 10.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        double grossPay = _calculator.CalculateGrossPay(hoursWorked);
        double uif = _calculator.CalculateUIF(grossPay);
        double paye = _calculator.CalculatePAYE(grossPay, dependents);
        double membershipFee = _calculator.CalculateMembershipFee(grossPay);

        double totalDeductions = uif + paye + membershipFee;
        double netPay = _calculator.CalculateNetPay(grossPay, uif, paye, membershipFee);

        txtGrossPay.Text = $"R{grossPay:N2}";
        txtPAYEDeduction.Text = $"R{paye:N2}";
        txtUIFDeduction.Text = $"R{uif:N2}";
        txtMembershipFee.Text = $"R{membershipFee:N2}";
        txtTotalDeductions.Text = $"R{totalDeductions:N2}";
        txtNetPay.Text = $"R{netPay:N2}";
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        txtContractorName.Clear();
        txtHoursWorked.Clear();
        txtDependents.Clear();
        txtGrossPay.Clear();
        txtPAYEDeduction.Clear();
        txtUIFDeduction.Clear();
        txtMembershipFee.Clear();
        txtTotalDeductions.Clear();
        txtNetPay.Clear();
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }
}
