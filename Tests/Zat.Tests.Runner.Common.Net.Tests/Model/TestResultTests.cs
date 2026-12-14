namespace Zat.Tests.Runner.Common.Net.Tests.Model;

using NUnit.Framework;

using Zat.Tests.Runner.Common.Model;
using Zat.Tests.Runner.Common.Net.Model;

[TestFixture]
public class TestResultTests
{
    [Test]
    public void OverallStatus__WhenSomeTestsPassedAndOthersWereIgnored__ThenShouldBePassed()
    {
        // Given:
        var unit = SubRun(Suite(TestStatus.Passed, TestStatus.Passed), Suite(TestStatus.Ignored, TestStatus.Ignored));

        // When & Then:
        Assert.That(unit.OverallStatus, Is.EqualTo(TestStatus.Passed));
    }

    [Test]
    public void OverallStatus__WhenNoTestRan__ThenShouldBeTheNotRunStatus()
    {
        // Given:
        var unit = SubRun(Suite(TestStatus.Passed, TestStatus.Skipped), Suite(TestStatus.Ignored, TestStatus.Ignored));

        // When & Then:
        Assert.That(unit.OverallStatus, Is.EqualTo(TestStatus.Skipped));
    }

    [TestCase(TestStatus.Failure)]
    [TestCase(TestStatus.Warning)]
    [TestCase(TestStatus.Unknown)]
    public void OverallStatus__WhenTestWithProblemRanBesideIgnoredOnes__ThenShouldBeTheProblemStatus(TestStatus status)
    {
        // Given:
        var unit = SubRun(Suite(TestStatus.Passed, TestStatus.Passed, status), Suite(TestStatus.Ignored, TestStatus.Ignored));

        // When & Then:
        Assert.That(unit.OverallStatus, Is.EqualTo(status));
    }

    [Test]
    public void OverallStatus__WhenUnknownAndWarningTestsRan__ThenShouldBeUnknown()
    {
        // Given:
        var unit = SubRun(Suite(TestStatus.Passed, TestStatus.Warning, TestStatus.Unknown));

        // When & Then:
        Assert.That(unit.OverallStatus, Is.EqualTo(TestStatus.Unknown));
    }

    private static TestSuiteResult Suite(TestStatus suiteStatus, params TestStatus[] testCaseStatuses)
        => new(
            [
                new TestFixtureResult(
                    [.. testCaseStatuses.Select((status, i) => new TestCaseResult($"TC-{i}", $"Case{i}", status))],
                    "Fixture",
                    TestStatus.Passed),
            ],
            "Suite",
            suiteStatus);

    private static TestResult SubRun(params TestSuiteResult[] testSuiteResults)
        => new(
            new ProxyTestResult(testSuiteResults),
            TestType.Runtime,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow);
}
