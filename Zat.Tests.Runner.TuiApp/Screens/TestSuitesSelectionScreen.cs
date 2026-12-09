namespace Zat.Tests.Runner.TuiApp.Screens;

using System.Linq;

using Zat.Tests.Runner.Common.Model;
using Zat.Tests.Runner.TuiApp.Extensions;
using Zat.Tests.Runner.TuiApp.Stores;

internal class TestSuitesSelectionScreen(
    TestRunConfigStore testRunConfigStore,
    Lazy<HomeScreen> homeScreen,
    Lazy<ExitScreen> exitScreen,
    Lazy<SettingsScreen> settingsScreen)
    : ScreenBase(homeScreen, exitScreen, settingsScreen)
{
    private static readonly EqualityComparer<TestEntity> TestEntityEqualityComparer = TestEntity.CreateEqualityComparerByName();

    /// <inheritdoc/>
    protected override ScreenRenderer CreateRenderer()
        => new()
        {
            Main = ct =>
            {
                var testSuites = testRunConfigStore.LoadedTestSuites.ToArray();

                var prompt = new MultiSelectionPrompt<TestEntity>(TestEntityEqualityComparer)
                    .ApplyDefaultStyle()
                    .Title(Resources.SelectTestSuites_PromptText.AsPromptTitle())
                    .MoreChoicesText(SharedTexts.MoreChoicesHelpText)
                    .InstructionsText(SharedTexts.InstructionsHelpText)
                    .PageSize(10)
                    .NotRequired()
                    .UseConverter(x => x.Name);

                foreach (var testsuite in testSuites)
                {
                    prompt.AddChoiceGroup(testsuite, testsuite.TestFixtures);
                }

                var selectedTestEntities = testRunConfigStore.SelectedTestEntities.ToArray();
                selectedTestEntities.ForEach(entity => prompt.Select(entity));

                return ShowPromptAsync(
                    prompt,
                    selectedEntities =>
                    {
                        // Test cases are not offered here, so those selected are kept unless their test fixture is selected as a whole.
                        var coveredTestCases = testSuites
                            .SelectMany(testSuite => testSuite.TestFixtures)
                            .Where(testFixture => selectedEntities.Contains(testFixture, TestEntityEqualityComparer))
                            .SelectMany(testFixture => testFixture.TestCases)
                            .ToArray();

                        testRunConfigStore.SelectedTestEntities =
                        [
                            .. selectedEntities,
                            .. selectedTestEntities
                                .OfType<TestCaseEntity>()
                                .Where(testCase => !coveredTestCases.Contains(testCase, TestEntityEqualityComparer)),
                        ];

                        return new RenderOutput();
                    },
                    ct);
            },
        };
}