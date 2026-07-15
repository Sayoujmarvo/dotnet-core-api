namespace AIRequirementsEngineer.Web.Services;

public interface ITraceabilityService
{
    TraceabilityMatrix BuildTraceabilityMatrix(
        List<Requirement> requirements,
        List<Epic> epics,
        List<UserStory> userStories,
        List<TestCase> testCases);
}

public class TraceabilityService : ITraceabilityService
{
    private readonly ILogger<TraceabilityService> _logger;

    public TraceabilityService(ILogger<TraceabilityService> logger)
    {
        _logger = logger;
    }

    public TraceabilityMatrix BuildTraceabilityMatrix(
        List<Requirement> requirements,
        List<Epic> epics,
        List<UserStory> userStories,
        List<TestCase> testCases)
    {
        _logger.LogInformation("Building traceability matrix");

        var matrix = new TraceabilityMatrix();
        var coveragePercentages = new List<decimal>();

        foreach (var requirement in requirements)
        {
            var link = new TraceabilityLink
            {
                RequirementId = requirement.RequirementId,
                LinkedEpicIds = FindLinkedEpics(requirement, epics),
                LinkedUserStoryIds = FindLinkedUserStories(requirement, epics, userStories),
                LinkedTestCaseIds = FindLinkedTestCases(requirement, userStories, testCases)
            };

            // Calculate coverage: test cases / acceptance criteria
            var testCaseCount = link.LinkedTestCaseIds.Count;
            var acCount = userStories
                .Where(us => link.LinkedUserStoryIds.Contains(us.StoryId))
                .SelectMany(us => us.AcceptanceCriteria)
                .Count();

            link.CoveragePercentage = acCount > 0 ? (testCaseCount / (decimal)acCount) * 100 : 0;
            coveragePercentages.Add(link.CoveragePercentage);

            if (link.CoveragePercentage < 100)
            {
                matrix.UncoveredRequirements.Add(requirement.RequirementId);
            }

            matrix.Links.Add(link);
        }

        matrix.AverageCoveragePercentage = coveragePercentages.Any() ? coveragePercentages.Average() : 0;

        _logger.LogInformation(
            "Traceability matrix built. Average coverage: {coverage}%",
            matrix.AverageCoveragePercentage);

        return matrix;
    }

    private List<string> FindLinkedEpics(Requirement requirement, List<Epic> epics)
    {
        return epics
            .Where(e => e.RelatedRequirementIds.Contains(requirement.RequirementId))
            .Select(e => e.EpicId)
            .ToList();
    }

    private List<string> FindLinkedUserStories(Requirement requirement, List<Epic> epics, List<UserStory> userStories)
    {
        var linkedEpics = FindLinkedEpics(requirement, epics);
        var result = new List<string>();

        // Simple heuristic: link stories to requirements by category match
        foreach (var story in userStories)
        {
            // Link based on related epics
            if (linkedEpics.Any())
            {
                result.Add(story.StoryId);
                break; // Simplified for demo
            }

            // Link functional requirements to user stories
            if (requirement.Category == "Functional")
            {
                result.Add(story.StoryId);
                break;
            }
        }

        return result;
    }

    private List<string> FindLinkedTestCases(Requirement requirement, List<UserStory> userStories, List<TestCase> testCases)
    {
        var linkedStories = FindLinkedUserStories(requirement, new(), userStories);

        return testCases
            .Where(tc => linkedStories.Any())
            .Select(tc => tc.TestId)
            .ToList();
    }
}
