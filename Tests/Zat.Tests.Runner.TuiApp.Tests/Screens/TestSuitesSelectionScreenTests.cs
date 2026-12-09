namespace Zat.Tests.Runner.TuiApp.Tests.Screens;

using Moq;

using NUnit.Framework;

using Spectre.Console;
using Spectre.Console.Testing;

using Zat.Tests.Runner.Common.Model;
using Zat.Tests.Runner.Common.Net.Services;
using Zat.Tests.Runner.TuiApp.Screens;
using Zat.Tests.Runner.TuiApp.Stores;

[TestFixture]
public class TestSuitesSelectionScreenTests
{
    private readonly TestCaseEntity testCase1 = new(TestType.Application, "C1", "TestCase1", "Suite.Fixture1.TestCase1");
    private readonly TestCaseEntity testCase2 = new(TestType.Application, "C2", "TestCase2", "Suite.Fixture1.TestCase2");
    private readonly TestCaseEntity testCase3 = new(TestType.Application, "C3", "TestCase3", "Suite.Fixture2.TestCase3");

    private IAnsiConsole originalConsole = null!;
    private TestConsole console = null!;
    private string appStatePath = null!;

    [SetUp]
    public void SetUp()
    {
        this.originalConsole = AnsiConsole.Console;
        this.console = new TestConsole().Interactive();
        AnsiConsole.Console = this.console;
        this.appStatePath = Path.GetTempFileName();
    }

    [TearDown]
    public void TearDown()
    {
        AnsiConsole.Console = this.originalConsole;
        this.console.Dispose();
        File.Delete(this.appStatePath);
    }

    [Test]
    public async Task Main__WhenTestFixtureIsDeselected__ThenShouldKeepSelectedTestCases()
    {
        // Given:
        var testFixture1 = new TestFixtureEntity([this.testCase1, this.testCase2], TestType.Application, "Fixture1", "Suite.Fixture1");
        var testFixture2 = new TestFixtureEntity([this.testCase3], TestType.Application, "Fixture2", "Suite.Fixture2");
        var testSuite = new TestSuiteEntity([testFixture1, testFixture2], TestType.Application, "Suite", "Suite");
        var store = this.CreateStore(testSuite);
        store.SelectedTestEntities = [this.testCase1, testFixture2];
        var unit = new TestSuitesSelectionScreenProbe(store);

        // Deselects the second test fixture, the third choice after the test suite and the first test fixture.
        this.console.Input.PushKey(ConsoleKey.DownArrow);
        this.console.Input.PushKey(ConsoleKey.DownArrow);
        this.console.Input.PushKey(ConsoleKey.Spacebar);
        this.console.Input.PushKey(ConsoleKey.Enter);

        // When:
        await unit.RenderMainAsync();

        // Then:
        Assert.That(
            store.SelectedTestEntities.Select(entity => entity.ExecutionPath),
            Is.EquivalentTo([this.testCase1.ExecutionPath]));
    }

    [Test]
    public async Task Main__WhenTestFixtureOfSelectedTestCaseIsSelected__ThenShouldKeepOnlyTestFixture()
    {
        // Given:
        var testFixture1 = new TestFixtureEntity([this.testCase1, this.testCase2], TestType.Application, "Fixture1", "Suite.Fixture1");
        var testFixture2 = new TestFixtureEntity([this.testCase3], TestType.Application, "Fixture2", "Suite.Fixture2");
        var testSuite = new TestSuiteEntity([testFixture1, testFixture2], TestType.Application, "Suite", "Suite");
        var store = this.CreateStore(testSuite);
        store.SelectedTestEntities = [this.testCase1];
        var unit = new TestSuitesSelectionScreenProbe(store);

        // Selects the first test fixture, the second choice after the test suite.
        this.console.Input.PushKey(ConsoleKey.DownArrow);
        this.console.Input.PushKey(ConsoleKey.Spacebar);
        this.console.Input.PushKey(ConsoleKey.Enter);

        // When:
        await unit.RenderMainAsync();

        // Then:
        Assert.That(
            store.SelectedTestEntities.Select(entity => entity.ExecutionPath),
            Is.EquivalentTo([testFixture1.ExecutionPath]));
    }

    private TestRunConfigStore CreateStore(params TestSuiteEntity[] testSuites)
    {
        var exploredTestAssemblyStore = new Mock<IExploredTestAssemblyStore>();
        exploredTestAssemblyStore.Setup(x => x.TestSuites).Returns(testSuites);
        return new TestRunConfigStore(new AppStateStore(this.appStatePath), exploredTestAssemblyStore.Object);
    }

    private class TestSuitesSelectionScreenProbe(TestRunConfigStore store)
        : TestSuitesSelectionScreen(
            store,
            new Lazy<HomeScreen>(() => null!),
            new Lazy<ExitScreen>(() => null!),
            new Lazy<SettingsScreen>(() => null!))
    {
        public Task RenderMainAsync()
            => this.CreateRenderer().Main(CancellationToken.None);
    }
}