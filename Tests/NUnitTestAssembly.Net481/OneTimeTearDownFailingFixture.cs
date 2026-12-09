namespace NUnitTestAssembly.Net481;

using NUnit.Framework;

using NUnitTestAssembly.Common;

/// <summary>
/// A fixture whose one-time teardown fails after its test cases run.
/// </summary>
[TestFixture]
[Category(TestCaseFixtureBase.RunnerTestFixtureCategory)]
public class OneTimeTearDownFailingFixture
{
    public const string ErrorReason = "ONE TIME TEARDOWN REASON";
    public const string AttachmentDescription = "ONE TIME TEARDOWN ATTACHMENT";
    public const string AttachmentFileName = "one-time-teardown.txt";

    /// <summary>
    /// A failing one-time tear-down that attaches a file first.
    /// </summary>
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        var filePath = Path.Combine(TestContext.CurrentContext.WorkDirectory, AttachmentFileName);
        File.WriteAllText(filePath, AttachmentDescription);
        TestContext.AddTestAttachment(filePath, AttachmentDescription);
        throw new Exception(ErrorReason);
    }

    /// <summary>
    /// A test case that should pass.
    /// </summary>
    [Test]
    public void FirstTest()
    {
    }

    /// <summary>
    /// A test case that should pass.
    /// </summary>
    [Test]
    public void SecondTest()
    {
    }
}