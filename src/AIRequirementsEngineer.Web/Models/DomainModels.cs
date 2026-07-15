namespace AIRequirementsEngineer.Web.Models;

public class Requirement
{
    public int Id { get; set; }
    public string RequirementId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Functional, Non-Functional, Business Rule, etc.
    public string Priority { get; set; } = "Medium"; // Critical, High, Medium, Low
    public string BusinessValue { get; set; } = "Medium"; // High, Medium, Low
    public List<string> UserRoles { get; set; } = new();
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Epic
{
    public int Id { get; set; }
    public string EpicId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BusinessValue { get; set; } = "Medium"; // High, Medium, Low
    public int EstimatedStoryPoints { get; set; }
    public List<string> UserRoles { get; set; } = new();
    public List<string> RelatedRequirementIds { get; set; } = new();
}

public class UserStory
{
    public int Id { get; set; }
    public string StoryId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AsA { get; set; } = string.Empty; // Role
    public string IWant { get; set; } = string.Empty; // Capability
    public string SoThat { get; set; } = string.Empty; // Business Value
    public string StoryPoints { get; set; } = "Medium"; // XS, S, M, L, XL
    public string Priority { get; set; } = "Medium"; // Critical, High, Medium, Low
    public List<string> Dependencies { get; set; } = new();
    public string? TechnicalNotes { get; set; }
    public List<AcceptanceCriteria> AcceptanceCriteria { get; set; } = new();
}

public class AcceptanceCriteria
{
    public int Id { get; set; }
    public string AcId { get; set; } = string.Empty;
    public string Given { get; set; } = string.Empty;
    public string When { get; set; } = string.Empty;
    public string Then { get; set; } = string.Empty;
    public int UserStoryId { get; set; }
    public string? PerformanceSla { get; set; }
}

public class TestCase
{
    public int Id { get; set; }
    public string TestId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = "Functional"; // Functional, Performance, Security, Negative, Boundary
    public string Priority { get; set; } = "Medium"; // Critical, High, Medium, Low
    public string LinkedAcId { get; set; } = string.Empty;
    public List<TestStep> Steps { get; set; } = new();
    public string ExpectedResult { get; set; } = string.Empty;
    public string TestData { get; set; } = string.Empty;
    public string? ComplianceNotes { get; set; }
}

public class TestStep
{
    public int StepNumber { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ExpectedResult { get; set; } = string.Empty;
}

public class GenerationResult
{
    public int Id { get; set; }
    public string ExecutionId { get; set; } = Guid.NewGuid().ToString();
    public string DocumentName { get; set; } = string.Empty;
    public string DocumentContent { get; set; } = string.Empty;

    public string? Prd { get; set; }
    public List<Epic> Epics { get; set; } = new();
    public List<UserStory> UserStories { get; set; } = new();
    public List<TestCase> TestCases { get; set; } = new();
    public List<Requirement> ExtractedRequirements { get; set; } = new();

    public TraceabilityMatrix? TraceabilityMatrix { get; set; }
    public int RequirementCount { get; set; }
    public int TestCaseCount { get; set; }
    public decimal CoveragePercentage { get; set; }

    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Generating"; // Generating, Completed, Failed
}

public class TraceabilityMatrix
{
    public int Id { get; set; }
    public List<TraceabilityLink> Links { get; set; } = new();
    public decimal AverageCoveragePercentage { get; set; }
    public List<string> UncoveredRequirements { get; set; } = new();
}

public class TraceabilityLink
{
    public string RequirementId { get; set; } = string.Empty;
    public List<string> LinkedEpicIds { get; set; } = new();
    public List<string> LinkedUserStoryIds { get; set; } = new();
    public List<string> LinkedAcIds { get; set; } = new();
    public List<string> LinkedTestCaseIds { get; set; } = new();
    public decimal CoveragePercentage { get; set; }
}
