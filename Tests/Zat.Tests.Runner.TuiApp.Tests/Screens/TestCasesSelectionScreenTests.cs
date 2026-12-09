namespace Zat.Tests.Runner.TuiApp.Tests.Screens;

using Moq;

using NUnit.Framework;

using Spectre.Console;
using Spectre.Console.Testing;

using Zat.Tests.Runner.Common.Model;
using Zat.Tests.Runner.Common.Net.Services;
using Zat.Tests.Runner.TuiApp.Screens;
using Zat.Tests.Runner.TuiApp.Stores;

using static Zat.Tests.Runner.TuiApp.Common.InternalTypes;

[TestFixture]
public class TestCasesSelectionScreenTests
{
    private readonly TestCaseEntity testCase1 = new(TestType.Application, "C1", "TestCase1", "Suite.Fixture1.TestCase1");
    private readonly TestCaseEntity testCase2 = new(TestType.Application, "C2", "TestCase2", "Suite.Fixture1.TestCase2");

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
    public async Task Render__WhenAllTestCasesOfTestFixtureStaySelected__ThenShouldKeepTestFixture()
    {
        // Given:
        var testFixture = new TestFixtureEntity([this.testCase1, this.testCase2], TestType.Application, "Fixture1", "Suite.Fixture1");
        var store = this.CreateStore(new TestSuiteEntity([testFixture], TestType.Application, "Suite", "Suite"));
        store.SelectedTestEntities = [testFixture];

        // Confirms the preselected test fixture, then its preselected test cases.
        this.console.Input.PushKey(ConsoleKey.Enter);
        this.console.Input.PushKey(ConsoleKey.Enter);

        // When:
        await this.RenderTestCasesSelectionAsync(store);

        // Then:
        Assert.That(
            store.SelectedTestEntities.Select(entity => entity.ExecutionPath),
            Is.EquivalentTo([testFixture.ExecutionPath]));
    }

    [Test]
    public async Task Render__WhenTestCaseOfSelectedTestFixtureIsDeselected__ThenShouldKeepRemainingTestCases()
    {
        // Given:
        var testFixture = new TestFixtureEntity([this.testCase1, this.testCase2], TestType.Application, "Fixture1", "Suite.Fixture1");
        var store = this.CreateStore(new TestSuiteEntity([testFixture], TestType.Application, "Suite", "Suite"));
        store.SelectedTestEntities = [testFixture];

        // Confirms the preselected test fixture, then deselects its first test case, the choice after the test fixture.
        this.console.Input.PushKey(ConsoleKey.Enter);
        this.console.Input.PushKey(ConsoleKey.DownArrow);
        this.console.Input.PushKey(ConsoleKey.Spacebar);
        this.console.Input.PushKey(ConsoleKey.Enter);

        // When:
        await this.RenderTestCasesSelectionAsync(store);

        // Then:
        Assert.That(
            store.SelectedTestEntities.Select(entity => entity.ExecutionPath),
            Is.EquivalentTo([this.testCase2.ExecutionPath]));
    }

    private async Task RenderTestCasesSelectionAsync(TestRunConfigStore store)
    {
        var testFixturesSelection = await new TestCasesSelectionScreenProbe(store).RenderMainAsync();
        var testCasesSelection = ((CompletedShowPrompt)testFixturesSelection).RenderOutput.NextScreen;
        await testCasesSelection!.RenderAsync();
    }

    private TestRunConfigStore CreateStore(params TestSuiteEntity[] testSuites)
    {
        var exploredTestAssemblyStore = new Mock<IExploredTestAssemblyStore>();
        exploredTestAssemblyStore.Setup(x => x.TestSuites).Returns(testSuites);
        return new TestRunConfigStore(new AppStateStore(this.appStatePath), exploredTestAssemblyStore.Object);
    }

    private class TestCasesSelectionScreenProbe(TestRunConfigStore store)
        : TestCasesSelectionScreen(
            store,
            new Lazy<HomeScreen>(() => null!),
            new Lazy<ExitScreen>(() => null!),
            new Lazy<SettingsScreen>(() => null!))
    {
        public Task<ShowPromptResult> RenderMainAsync()
            => this.CreateRenderer().Main(CancellationToken.None);
    }
}