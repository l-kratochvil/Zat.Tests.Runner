namespace NUnitTestAssembly.Net481;

using NUnit.Framework;

using NUnitTestAssembly.Common;

/// <summary>
/// A fixture whose one-time setup fails before its test cases run.
/// </summary>
[TestFixture]
[Category(TestCaseFixtureBase.RunnerTestFixtureCategory)]
public class OneTimeSetUpFailingFixture
{
    public const string ErrorReason = "ONE TIME SETUP REASON";
    public const string AttachmentDescription = "ONE TIME SETUP ATTACHMENT";
    public const string AttachmentFileName = "one-time-setup.txt";

    /// <summary>
    /// A failing one-time set-up that attaches a file first.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        var filePath = Path.Combine(TestContext.CurrentContext.WorkDirectory, AttachmentFileName);
        File.WriteAllText(filePath, AttachmentDescription);
        TestContext.AddTestAttachment(filePath, AttachmentDescription);
        throw new Exception(ErrorReason);
    }

    /// <summary>
    /// A test case that should not run.
    /// </summary>
    [Test]
    public void FirstTest()
    {
    }

    /// <summary>
    /// A test case that should not run.
    /// </summary>
    [Test]
    public void SecondTest()
    {
    }
}