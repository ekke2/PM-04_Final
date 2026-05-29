using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiPayrollSystem;

namespace MzansiPayrollSystem.Tests;

[TestClass]
public class PayrollCalculatorTests
{
    public TestContext TestContext { get; set; } = null!;

    private PayrollCalculator _calculator = null!;

    [TestInitialize]
    public void Setup()
    {
        _calculator = new PayrollCalculator();
    }

    // Unit Tests

    [TestMethod]
    [TestCategory("Unit")]
    public void GrossPay_ShouldReturn19000_WhenHoursWorkedIs20()
    {
        double result = _calculator.CalculateGrossPay(20);

        TestContext.WriteLine($"Hours: 20 | Hourly Rate: R{PayrollCalculator.HourlyRate:N2}");
        TestContext.WriteLine($"Expected: R19,000.00 | Actual: R{result:N2}");

        Assert.AreEqual(19000.00, result, 0.01);
    }

    [TestMethod]
    [TestCategory("Unit")]
    public void UIF_ShouldReturn190_WhenGrossPayIs19000()
    {
        double result = _calculator.CalculateUIF(19000);

        TestContext.WriteLine($"Gross Pay: R19,000.00");
        TestContext.WriteLine($"Expected UIF (1%): R190.00 | Actual: R{result:N2}");

        Assert.AreEqual(190.00, result, 0.01);
    }

    [TestMethod]
    [TestCategory("Unit")]
    public void MembershipFee_ShouldReturn2470_WhenGrossPayIs19000()
    {
        double result = _calculator.CalculateMembershipFee(19000);

        TestContext.WriteLine($"Gross Pay: R19,000.00");
        TestContext.WriteLine($"Expected Membership (13%): R2,470.00 | Actual: R{result:N2}");

        Assert.AreEqual(2470.00, result, 0.01);
    }

    [TestMethod]
    [TestCategory("Unit")]
    public void PAYE_ShouldReturn4476_88_WhenGrossPayIs19000AndDependentsIs1()
    {
        double result = _calculator.CalculatePAYE(19000, 1);

        // PAYE = (19000 - (19000 × 0.0575 × 1)) × 0.25 = 17907.50 × 0.25 = 4476.875
        TestContext.WriteLine($"Gross Pay: R19,000.00 | Dependents: 1");
        TestContext.WriteLine($"Expected PAYE: R4,476.88 | Actual: R{result:N2}");

        Assert.AreEqual(4476.875, result, 0.01);
    }

    [TestMethod]
    [TestCategory("Unit")]
    public void NetPay_ShouldReturn11863_13_WhenCalculatedWithCorrectDeductions()
    {
        // CalculateNetPay is tested in isolation
        double result = _calculator.CalculateNetPay(19000, 190, 4476.875, 2470);

        // Net Pay = 19000 - 190 - 4476.875 - 2470 = 11863.125
        TestContext.WriteLine($"Gross: R19,000 | UIF: R190 | PAYE: R4,476.875 | Membership: R2,470");
        TestContext.WriteLine($"Expected Net Pay: R11,863.13 | Actual: R{result:N2}");

        Assert.AreEqual(11863.125, result, 0.01);
    }

    // Integration Tests

    [TestMethod]
    [TestCategory("Integration")]
    public void Integration_FullPayrollPipeline_ShouldProduceCorrectNetPay()
    {
        // Tests that all calculator methods chain correctly end-to-end
        double grossPay = _calculator.CalculateGrossPay(20);
        double uif = _calculator.CalculateUIF(grossPay);
        double paye = _calculator.CalculatePAYE(grossPay, 1);
        double membershipFee = _calculator.CalculateMembershipFee(grossPay);
        double netPay = _calculator.CalculateNetPay(grossPay, uif, paye, membershipFee);

        TestContext.WriteLine("Testing full payroll pipeline for 20 hours, 1 dependent:");
        TestContext.WriteLine($"Gross Pay:      R{grossPay:N2}");
        TestContext.WriteLine($"UIF:            R{uif:N2}");
        TestContext.WriteLine($"PAYE:           R{paye:N2}");
        TestContext.WriteLine($"Membership Fee: R{membershipFee:N2}");
        TestContext.WriteLine($"Net Pay:        R{netPay:N2}");

        // Expected net pay
        Assert.AreEqual(11863.125, netPay, 0.01,
            "Net pay does not match expected value — verify UIF rate is 1%, not 2%.");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public void Integration_ZeroDependents_PAYEShouldHaveNoAllowanceReduction()
    {
        double grossPay = _calculator.CalculateGrossPay(10);
        double paye = _calculator.CalculatePAYE(grossPay, 0);

        // PAYE = (9500 - 0) × 0.25 = 2375.00
        TestContext.WriteLine($"Gross Pay: R{grossPay:N2} | Dependents: 0");
        TestContext.WriteLine($"Expected PAYE: R2,375.00 | Actual: R{paye:N2}");

        Assert.AreEqual(2375.00, paye, 0.01);
    }
}
